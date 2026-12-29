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
        bool Proc(int percent)
        {
            if (percent <= 0) return false;
            if (rng.Next(100) >= percent + HeroPower.SkillProc(run)) return false;
            if (Has(Skills.ManaSiphon)) Restore(Skill(Skills.ManaSiphon));
            return true;
        }

        void Restore(int percentOfMax)
        {
            if (hero.hp <= 0) return;
            Heal(hero.maxHp * percentOfMax / 100);
        }

        void GainStacks(int amount)
        {
            if (!Has(Skills.Buildup)) return;
            int now = Math.Min(Skill(Skills.Buildup, 1), stacks + amount);
            if (now == stacks) return;
            stacks = now;

            UpdateResonance();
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
            stacks = 0;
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
        bool SpellHit(Enemy target, float power, Func<int, string> line)
        {
            if (Chance(BaseMiss))
            {
                Missed(target);
                return false;
            }

            bool crit = SpellCrit(target);
            if (crit) power *= CritPower(target);
            SpellDamage(target, SpellAmount(target, power), crit, line);
            return true;
        }

        int SpellAmount(Enemy target, float power) =>
            Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - target.defense) * power));

        void SpellDamage(Enemy target, int amount, bool crit, Func<int, string> line) =>
            Damage(target, amount, n => line(n) + (crit ? " (Crit)" : ""), StrikeKind.Hit, crit: crit);

        void Fireball(Enemy target)
        {
            int percent = Has(Skills.FlameMastery) ? Skill(Skills.FlameMastery) : Skill(Skills.Fireball, 1);
            bool landed = SpellHit(target, percent / 100f, n => $"Fireball burns {target.name} for {n}.");
            if (landed && target.hp > 0 && Has(Skills.Inferno)) target.burnTurns = 2;
        }

        void ChainLightning()
        {
            bool surge = Has(Skills.ElementalSurge) && stacks >= Skill(Skills.ElementalSurge);
            float power = Skill(Skills.ChainLightning, 1) / 100f;
            if (surge) power *= 1f + Skill(Skills.ElementalSurge, 1) / 100f;
            float bounce = power * (1f + Skill(Skills.Prismatic) / 100f);

            var first = FirstAlive();
            bool struck = LightningHitsAll(power);
            if (struck && first.hp > 0 && CanStop(first) && Proc(Skill(Skills.Electrocute)))
            {
                first.silenced = true;
                log.Add($"{first.name} is stunned.");
            }

            if (surge) LightningHitsAll(bounce);   // the second pass
            if (Has(Skills.LightningStorm) && Alive)
            {
                var living = enemies.Where(e => e.hp > 0).ToList();
                var lead = living[0];
                bool crit = SpellCrit(lead);
                float boosted = bounce * Area * (crit ? CritPower(lead) : 1f);
                Lightning(living[rng.Next(living.Count)], boosted, crit, SpellAmount(lead, boosted));
            }

            if (!surge) return;
            if (Skills.Level(run, Skills.ManaSurge) < 2) SpendStacks();
            else if (consumeTimer == 0) consumeTimer = 2;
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
            int most = SpellAmount(primary, power);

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

            SpellDamage(target, Math.Min(most, SpellAmount(target, power)), crit,
                n => $"Lightning hits {target.name} for {n}.");
            return true;
        }

        void Telekinesis(Enemy target, int hit, int raw)
        {
            if (!Has(Skills.Telekinesis) || target.braced || !CanStop(target) || hit * 100 < target.maxHp * Skill(Skills.Telekinesis)) return;
            if (!Proc(Skill(Skills.Telekinesis, 1))) return;

            target.silenced = true;   // skips its next attack
            target.braced = true;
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
            foreach (var e in enemies.Where(e => e.hp > 0 && CanStop(e))) e.frozen = Skill(Skills.FrostNova, 1);
            log.Add("Frost Nova! Enemies are frozen.");
        }
    }
}
