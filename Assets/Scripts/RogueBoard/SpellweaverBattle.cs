using System;
using System.Linq;

namespace RogueBoard
{
    // The Spellweaver half of a fight. Without these skills, none of it does anything.
    // Arcane stacks, shields and freezes all start fresh in every battle.
    partial class Battle
    {
        int stacks, resonanceHp, consumeTimer;
        bool shieldUsed;

        // A proc roll. Elemental Mastery helps every one, and Mana Siphon heals on success.
        bool Proc(int percent, bool spellEcho = true)
        {
            if (percent <= 0) return false;
            if (rng.Next(100) >= percent + HeroPower.SkillProc(run)) return false;
            if (Has(Skills.ManaSiphon)) Restore(Skill(Skills.ManaSiphon));
            if (spellEcho) SpellweaverOnSkillTrigger();
            return true;
        }

        void SpellweaverOnSkillTrigger()
        {
            if (!IsSpellweaver || !Has(Skills.SpellEcho) || swSkillTriggers >= 3) return;
            swSkillTriggers++;
            swEchoBonus += Skill(Skills.SpellEcho, 1);
            GainStacks(1);
        }

        void Restore(int percentOfMax)
        {
            if (hero.hp <= 0) return;
            Heal(hero.maxHp * percentOfMax / 100);
        }

        void GainStacks(int amount)
        {
            if (!Has(Skills.Buildup)) return;
            int cap = Skill(Skills.Buildup, 1) + (Has(Skills.ManaFont) ? Skill(Skills.ManaFont) : 0);
            int now = Math.Min(cap, stacks + amount);
            if (now == stacks) return;
            stacks = now;

            UpdateResonance();
            SpellweaverOnStacksChanged();
            log.Add($"Arcane stacks: {stacks}.");

            if (!shieldUsed && Has(Skills.ArcaneShield) && stacks >= Skill(Skills.ArcaneShield))
            {
                shieldUsed = true;
                AddShield(Skill(Skills.ArcaneShield, 1) + Skill(Skills.ReinforcedShield));
            }
        }

        // Arcane Resonance raises max HP with stacks, only for this battle.
        void UpdateResonance()
        {
            if (!Has(Skills.Resonance)) return;
            int percent = Math.Min(15, Skill(Skills.Resonance) * stacks);
            int target = (hero.maxHp - resonanceHp) * percent / 100;
            int change = target - resonanceHp;
            resonanceHp = target;
            hero.maxHp += change;
            if (hero.hp > 0) hero.hp = Math.Max(1, Math.Min(hero.maxHp, hero.hp + change));
        }

        void EndBattle()
        {
            poisoned = bleeding = false;
            stacks = 0;
            UpdateResonance();
            shield = 0;
            PaladinReset();
        }

        void TurnStart()
        {
            // Mana Surge rank 2 keeps spent stacks around for one more turn.
            if (consumeTimer > 0 && --consumeTimer == 0) SpendStacks();
            if (Has(Skills.ArcaneMastery)) GainStacks(1);
        }

        void SpendStacks()
        {
            int retained = Has(Skills.ManaFont) ? Skill(Skills.ManaFont, 1) : 0;
            stacks = Math.Min(Skill(Skills.Buildup, 1) + (Has(Skills.ManaFont) ? Skill(Skills.ManaFont) : 0), retained);
            UpdateResonance();
            log.Add("Arcane stacks are spent.");
        }

        int OverchargeChance()
        {
            if (!Has(Skills.Overcharge)) return 0;
            int chance = Skill(Skills.Overcharge);
            if (Has(Skills.Intelligence))
                chance += Math.Min(Skill(Skills.Intelligence, 1), 10 * (stacks / Skill(Skills.Intelligence)));
            return chance;
        }

        // The spells that can follow the main attack, then the stacks it earns.
        void CastSpells(Enemy target, int mainHit, int mainRaw)
        {
            if (target.hp > 0) Telekinesis(target, mainHit, mainRaw);

            if (Alive && Proc(Skill(Skills.Fireball))) Fireball(target.hp > 0 ? target : FirstAlive());
            if (Alive && Proc(Skill(Skills.ChainLightning))) ChainLightning();

            GainStacks(Has(Skills.ArcaneMastery) ? 2 : 1);
        }

        Enemy FirstAlive() => enemies.First(e => e.hp > 0);

        bool SpellCrit(Enemy target) =>
            (HeroPower.SpellsCritWithoutGear || HeroPower.SkillCrit(run)) && Chance(CritChance(target));

        // A spell can miss, and can crit with the right gear. True if it landed.
        bool SpellHit(Enemy target, float power, Func<int, string> line, out int hitAmount, bool frost = false)
        {
            hitAmount = 0;
            power *= SpellweaverSpellMultiplier(target, frost);
            if (Chance(BaseMiss))
            {
                Missed(target);
                return false;
            }

            bool crit = SpellCrit(target);
            if (crit) power *= CritPower(target);
            hitAmount = SpellDamage(target, SpellAmount(target, power), crit, line);
            return true;
        }

        int SpellAmount(Enemy target, float power)
        {
            int defense = target.defense;
            if (IsSpellweaver && swMimicTrait == "pierce")
                defense = defense * (100 - Skill(Skills.Mimicry, 4)) / 100;
            return Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - defense) * power));
        }

        int SpellDamage(Enemy target, int amount, bool crit, Func<int, string> line)
        {
            int dealt = Damage(target, amount, n => line(n) + (crit ? " (Crit)" : ""), StrikeKind.Hit, crit: crit);
            if (crit) PalOnSkillCrit();
            return dealt;
        }

        void Fireball(Enemy target)
        {
            SwCastFireball(target, 1f, "Fireball", true);
        }

        void ChainLightning()
        {
            SwCastChainLightning(1f, "Chain Lightning", true);
        }

        // One bolt through every enemy. The first is the primary target: the whole bolt crits or
        // not together, and no one else takes more than the primary would (before weaknesses).
        // True if the bolt landed on the primary.
        bool LightningHitsAll(float power)
        {
            var living = enemies.Where(e => e.hp > 0).ToList();
            if (living.Count == 0) return false;

            var primary = living[0];
            bool crit = SpellCrit(primary);
            power *= Area * (crit ? CritPower(primary) : 1f);
            int most = SpellAmount(primary, power * SpellweaverSpellMultiplier(primary));

            bool struck = false;
            foreach (var e in living)
            {
                if (e.hp <= 0) continue;
                bool landed = Lightning(e, power, crit, most);
                if (e == primary) struck = landed;
            }
            return struck;
        }

        bool Lightning(Enemy target, float power, bool crit, int most)
        {
            if (Chance(BaseMiss))
            {
                Missed(target);
                return false;
            }

            power *= SpellweaverSpellMultiplier(target);
            SpellDamage(target, Math.Min(most, SpellAmount(target, power)), crit,
                n => $"Lightning hits {target.name} for {n}.");
            swLightningTargets.Add(target);
            if (swAttuneLightning) ApplyShock(target, 2);
            return true;
        }

        void Telekinesis(Enemy target, int hit, int raw)
        {
            if (!Has(Skills.Telekinesis) || target.braced || !CanStop(target) || hit * 100 < target.maxHp * Skill(Skills.Telekinesis)) return;
            if (!Proc(Skill(Skills.Telekinesis, 1))) return;

            target.silenced = true;   // skips its next attack
            target.braced = true;
            SpellweaverRegisterPush(target);
            log.Add($"{target.name} is stunned.");
            if (Has(Skills.ForceField)) AddShield(Skill(Skills.ForceField));

            if (!Has(Skills.GravityWell)) return;
            int slam = Math.Max(1, Math.Min(raw, (int)(hero.attack * Skill(Skills.GravityWell) / 100f * Area)));
            foreach (var other in enemies.Where(e => e != target && e.hp > 0).ToList())
            {
                bool crit = HeroPower.SkillCrit(run) && Chance(CritChance(other));
                int amount = crit ? (int)Math.Round(slam * CritPower(other)) : slam;
                SpellDamage(other, amount, crit, n => $"{other.name} is pulled in for {n}.");
            }
        }

        void FrostNova()
        {
            if (!Alive || !Has(Skills.FrostNova) || !Proc(Skill(Skills.FrostNova))) return;
            SwOnFrostNovaCast();
            foreach (var e in enemies.Where(e => e.hp > 0 && CanStop(e))) ApplyControl(e, Skill(Skills.FrostNova, 1), "Frost Nova");
            SwAfterFrostNova();
            log.Add("Frost Nova! Enemies are frozen.");
        }
    }
}
