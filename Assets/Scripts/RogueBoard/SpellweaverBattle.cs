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
            if (target.hp > 0) Telekinesis(target, mainRaw);

            if (Alive && Proc(Skill(Skills.Fireball))) Fireball(target.hp > 0 ? target : FirstAlive());
            if (Alive && Proc(Skill(Skills.ChainLightning))) ChainLightning();

            GainStacks(Has(Skills.ArcaneMastery) ? 2 : 1);
        }

        Enemy FirstAlive() => enemies.FirstOrDefault(e => e.hp > 0);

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

        // Chain Lightning: the bolt hits the first enemy at full power, then jumps to the nearest
        // other enemy. Each jump deals chainPct of the hit before it (Prismatic Surge boosts jumps).
        // Jumps avoid the enemy the bolt has just come from, if another is available.
        // A miss ends the chain. True if the first enemy was hit.
        bool ChainBolt(float power, int jumps)
        {
            if (!enemies.Any(e => e.hp > 0)) return false;   // Elemental Surge can run after the last kill
            Enemy current = FirstAlive();
            bool crit = SpellCrit(current);
            float bolt = power * Area * (crit ? CritPower(current) : 1f);
            int firstHit = ChainLink(current, SpellAmount(current, bolt * SpellweaverSpellMultiplier(current)), crit);
            if (firstHit < 0) return false;

            float jumpMultiplier = 1f + Skill(Skills.Prismatic) / 100f;
            int chainPct = Skill(Skills.ChainLightning, 1);
            Enemy previous = null;
            int lastDamage = firstHit;
            for (int jump = 0; jump < jumps && current != null; jump++)
            {
                Enemy next = ChainTarget(current, previous);
                if (next == null) break;
                int amount = (int)Math.Round(lastDamage * chainPct / 100f * jumpMultiplier);
                int dealt = ChainLink(next, Math.Max(1, amount), false);
                if (dealt < 0) break;
                previous = current;
                current = next;
                lastDamage = dealt;
            }
            return true;
        }

        // One hit of the chain. Returns the damage dealt, or -1 if it missed.
        int ChainLink(Enemy target, int amount, bool crit)
        {
            if (Chance(BaseMiss))
            {
                Missed(target);
                return -1;
            }
            int dealt = SpellDamage(target, amount, crit, n => $"Chain Lightning hits {target.name} for {n}.");
            swLightningTargets.Add(target);
            if (swAttuneLightning) ApplyShock(target, 2);
            return dealt;
        }

        // The nearest living enemy to from (by slot). Skips from, and previous when another
        // enemy is available.
        Enemy ChainTarget(Enemy from, Enemy previous)
        {
            int origin = enemies.IndexOf(from);
            var living = enemies.Where(e => e.hp > 0 && e != from).ToList();
            var fresh = living.Where(e => e != previous).ToList();
            var pool = fresh.Count > 0 ? fresh : living;
            return pool.OrderBy(e => Math.Abs(enemies.IndexOf(e) - origin)).ThenBy(e => enemies.IndexOf(e)).FirstOrDefault();
        }

        // Telekinesis: when an attack lands, 20% to throw a rock at the target for 150% attack
        // as damage, battering it (less damage) for 2 rounds. Gravity Well and Force Field hang off the throw.
        void Telekinesis(Enemy target, int raw)
        {
            if (!Has(Skills.Telekinesis) || target.hp <= 0 || !Proc(Skill(Skills.Telekinesis))) return;

            int rock = SpellAmount(target, Skill(Skills.Telekinesis, 1) / 100f);
            Damage(target, rock, n => $"A rock hits {target.name} for {n}.", StrikeKind.Hit);
            if (target.hp > 0)
            {
                target.batteredPercent = Skill(Skills.Telekinesis, 2);
                target.batteredTurns = Math.Max(target.batteredTurns, Skill(Skills.Telekinesis, 3));
                log.Add($"{target.name} is battered: {target.batteredPercent}% less damage for {target.batteredTurns} rounds.");
            }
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

        // Each Frost Nova is a 20-point miss bonus for the enemy's attacks while Frostbite lasts.
        const int FrostbiteMissBonus = 20;

        // Frost Nova on a kill: every living enemy gets Frostbite (damage each round, more misses).
        void FrostNova()
        {
            if (!Alive || !Has(Skills.FrostNova) || !Proc(Skill(Skills.FrostNova))) return;
            SwOnFrostNovaCast();
            int turns = Skill(Skills.FrostNova, 1);
            foreach (var e in enemies.Where(e => e.hp > 0)) e.frostbiteTurns = Math.Max(e.frostbiteTurns, turns);
            SwAfterFrostNova();
            log.Add("Frost Nova! Enemies are frostbitten.");
        }
    }
}
