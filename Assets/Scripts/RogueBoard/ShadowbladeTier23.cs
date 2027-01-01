using System;
using System.Collections.Generic;
using System.Linq;

namespace RogueBoard
{
    // Tier 2/3 Shadowblade state is deliberately scoped to one Battle.
    partial class Battle
    {
        bool sbReaperArmed, sbReaperConsumed, sbResolvingRupture;
        bool sbContractCompleted, sbContractBossTriggered, sbNightfallLastRoundDodged;
        bool sbVanishingCrit;
        bool sbBackstabReset;
        int sbMarkedEnemy = -1, sbReaperEnemy = -1, sbContractEnemy = -1;
        int sbEchoes, sbDodges, sbCourtDodgeCounter, sbShadows, sbMomentum, sbMomentumTurns;
        int sbBossAttackCount, sbDeathIncarnateStacks, sbContractCritTurns;
        int sbFanCounter, sbShadowTwinCounter, sbPlaguefatherRound = -1;
        readonly Dictionary<Enemy, int> sbDefenseShred = new Dictionary<Enemy, int>();
        readonly HashSet<Enemy> sbCaltropsTriggered = new HashSet<Enemy>();

        bool IsShadowblade => run != null && run.hero != null &&
            (run.classId == "shadowblade" || run.classId == "rogue");

        int SB(string id, int rank = 0) => Skill(id, rank);
        bool SBHas(string id) => Has(id);

        void ShadowStartBattle()
        {
            if (!IsShadowblade) return;
            sbMarkedEnemy = -1;
            sbReaperEnemy = -1;
            sbContractEnemy = -1;
            sbEchoes = sbDodges = sbCourtDodgeCounter = sbShadows = sbMomentum = 0;
            sbBossAttackCount = sbFanCounter = sbShadowTwinCounter = 0;
            sbReaperArmed = sbReaperConsumed = sbContractCompleted = false;
            sbContractBossTriggered = sbVanishingCrit = false;
            sbNightfallLastRoundDodged = sbBackstabReset = sbResolvingRupture = false;
            sbPlaguefatherRound = -1;
            sbDeathIncarnateStacks = sbContractCritTurns = 0;
            sbDefenseShred.Clear();
            sbCaltropsTriggered.Clear();

            if (SBHas("blood_oath"))
            {
                int cost = hero.maxHp * SB("blood_oath") / 100;
                hero.hp = Math.Max(1, hero.hp - cost);
                log.Add($"Blood Oath costs {cost} HP; your attacks quicken and feed on their victims.");
            }

            if (SBHas("marked_for_death"))
            {
                Enemy target = enemies.Where(e => e.hp > 0).OrderByDescending(e => e.hp).FirstOrDefault();
                if (target != null)
                {
                    sbMarkedEnemy = enemies.IndexOf(target);
                    target.shadowMarked = true;
                    log.Add($"{target.name} is Marked for Death.");
                }
            }
            if (SBHas("assassins_contract"))
            {
                Enemy target = enemies.Where(e => e.hp > 0).OrderByDescending(e => e.maxHp).FirstOrDefault();
                if (target != null)
                {
                    sbContractEnemy = enemies.IndexOf(target);
                    target.contractMarked = true;
                    log.Add($"Assassin's Contract is placed on {target.name}.");
                }
            }
            CheckVanish();
        }

        void ShadowRoundStart()
        {
            if (!IsShadowblade) return;
            if (SBHas("nightfall") && sbNightfallLastRoundDodged)
            {
                foreach (var e in enemies.Where(e => e.hp > 0)) e.blinded = true;
                log.Add("Nightfall blinds every enemy.");
            }
            sbNightfallLastRoundDodged = false;
            if (sbMomentumTurns > 0 && !SBHas("perfect_form"))
            {
                sbMomentumTurns--;
                if (sbMomentumTurns == 0) sbMomentum = 0;
            }
            if (sbContractCritTurns > 0) sbContractCritTurns--;
        }

        void ShadowEndRound()
        {
            if (!IsShadowblade) return;
            if (SBHas("court_of_shadows") && sbShadows > 0)
            {
                for (int i = 0; i < sbShadows; i++)
                {
                    Enemy target = enemies.Where(e => e.hp > 0).OrderBy(e => e.hp).FirstOrDefault();
                    if (target == null) break;
                    int amount = Math.Max(1, hero.attack * SB("court_of_shadows", 1) / 100);
                    ShadowWeaponHit(target, amount, "Shadow strikes", true);
                }
            }
            if (SBHas("plaguefather") && sbPlaguefatherRound != round)
            {
                sbPlaguefatherRound = round;
                foreach (var e in enemies.Where(e => e.hp > 0 && e.bleeds.Count > 0 && e.poisonTurns > 0).ToList())
                {
                    ShadowDotTick(e, true, SB("plaguefather") / 100f);
                    if (e.hp > 0) ShadowPoisonTick(e, SB("plaguefather") / 100f);
                }
            }
            sbNightfallLastRoundDodged = sbDodges > 0;
            sbDodges = 0;
        }

        void ShadowBeforeAttack(Enemy target, ref float power, ref bool canMiss, bool firstAttack, bool swing)
        {
            if (!IsShadowblade || target == null) return;
            if (SBHas("momentum")) power *= 1f + sbMomentum * SB("momentum", 1) / 100f;
            if (SBHas("reapers_due") && sbReaperArmed && !sbReaperConsumed &&
                enemies.IndexOf(target) == sbReaperEnemy)
            {
                if (target.boss) power *= 1f + SB("reapers_due", 1) / 100f;
                canMiss = false;
            }
        }

        // Bled enemies take less defense: 10% per Bleed stack.
        const int BleedDefenseShredPerStack = 10;

        int ShadowDefense(Enemy target)
        {
            int defense = target.defense;
            if (target.bleeds.Count > 0) defense = defense * (100 - BleedDefenseShredPerStack * target.bleeds.Count) / 100;
            if (SBHas("lacerating_strikes") && target.bleeds.Count > 0)
                defense = defense * (100 - Math.Min(SB("lacerating_strikes") * target.bleeds.Count, SB("lacerating_strikes", 1))) / 100;
            if (sbDefenseShred.TryGetValue(target, out int shred))
                defense = defense * (100 - Math.Min(45, shred)) / 100;
            return Math.Max(0, defense);
        }

        void ShadowAfterLandedAttack(Enemy target, bool crit, bool backstab, bool counter, int dealt)
        {
            if (!IsShadowblade || target == null) return;
            if (SBHas("shatterpoint") && (counter || backstab))
            {
                sbDefenseShred[target] = Math.Min(SB("shatterpoint", 1),
                    (sbDefenseShred.TryGetValue(target, out int old) ? old : 0) + SB("shatterpoint"));
                log.Add($"Shatterpoint shreds {target.name}'s defense by {sbDefenseShred[target]}%.");
            }
            if (SBHas("fan_of_knives") && !counter)
            {
                sbFanCounter++;
                int every = Math.Max(1, SB("fan_of_knives"));
                if (sbFanCounter % every == 0) ShadowFan(target);
            }
            if (SBHas("shadow_twin") && !counter)
            {
                sbShadowTwinCounter++;
                if (sbShadowTwinCounter % Math.Max(1, SB("shadow_twin")) == 0) ShadowTwin(target);
            }
            if (SBHas("reapers_due") && sbReaperArmed && !sbReaperConsumed &&
                enemies.IndexOf(target) == sbReaperEnemy)
            {
                sbReaperConsumed = true;
                sbReaperArmed = false;
                target.shadowMarked = false;
                if (target.boss)
                {
                    // Bosses are protected from execution; bonus damage was applied before resolution.
                }
                else ShadowExecute(target, "Reaper's Due");
            }
            if (SBHas("deaths_encore") && crit && target.hp <= 0)
            {
                sbBackstabReset = true;
                if (Alive) Attack(FirstAlive(), 1f, false, true, "Death's Encore");
            }
            if (backstab) sbBackstabReset = false;
            if (target.boss && SBHas("death_incarnate"))
            {
                sbBossAttackCount++;
                if (sbBossAttackCount % Math.Max(1, SB("death_incarnate", 2)) == 0)
                {
                    sbDeathIncarnateStacks = Math.Min(SB("death_incarnate", 1), sbDeathIncarnateStacks + 1);
                    if (Alive) Attack(FirstAlive(), 1f, false, true, "Death Incarnate");
                }
            }
            if (SBHas("assassins_contract") && !sbContractCompleted && enemies.IndexOf(target) == sbContractEnemy)
            {
                if (target.boss && target.hp * 100 < target.maxHp * SB("assassins_contract"))
                    sbContractBossTriggered = true;
                if (!target.boss && target.hp <= 0) ShadowCompleteContract();
                else if (target.boss && sbContractBossTriggered) ShadowCompleteContract();
            }
        }

        void ShadowWeaponHit(Enemy target, int amount, string label, bool applyEffects)
        {
            if (target == null || target.hp <= 0) return;
            Damage(target, amount, n => $"{label} {target.name} for {n}.", StrikeKind.Hit);
            if (applyEffects && target.hp > 0) ShadowWeaponEffects(target);
        }

        void ShadowWeaponEffects(Enemy target)
        {
            if (target == null || target.hp <= 0) return;
            if (SkillRoll(Skill(Skills.Opportunity))) Bleed(target);
            if (SkillRoll(Skill(Skills.Poison)))
            {
                bool stacking = Has(Skills.ToxicMastery) && target.poisonTurns > 0;
                target.poisonStacks = stacking ? target.poisonStacks + 1 : 1;
                target.poisonTurns = Skill(Skills.Poison, 2);
                log.Add($"{target.name} is poisoned by a summoned strike.");
            }
            if (SkillRoll(Skill(Skills.Smoke)))
            {
                foreach (var e in enemies.Where(e => e.hp > 0)) e.blinded = true;
                log.Add("A summoned strike releases Smoke Bomb.");
                ShadowSmokeEffects();
            }
        }

        void ShadowSmokeEffects()
        {
            if (!SBHas("miasmic_veil")) return;
            foreach (var e in enemies.Where(e => e.hp > 0).ToList())
            {
                for (int i = 0; i < SB("miasmic_veil"); i++) Bleed(e);
                ApplyShadowPoison(e, SB("miasmic_veil", 1), Skill(Skills.Poison, 2));
                log.Add($"Miasmic Veil afflicts {e.name} with Bleed and Poison.");
            }
        }

        void ApplyShadowPoison(Enemy target, int stacksToAdd, int turns)
        {
            if (target == null || target.hp <= 0 || stacksToAdd <= 0) return;
            bool toxicMastery = Has(Skills.ToxicMastery);
            target.poisonStacks = toxicMastery && target.poisonTurns > 0
                ? target.poisonStacks + stacksToAdd : 1;
            int duration = turns > 0 ? turns : Skills.Find(Skills.Poison).third[0];
            target.poisonTurns = Math.Max(target.poisonTurns, duration);
        }

        void ShadowFan(Enemy target)
        {
            foreach (var e in enemies.Where(e => e != target && e.hp > 0).ToList())
            {
                int amount = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - ShadowDefense(e)) * SB("fan_of_knives", 1) / 100f * Area));
                ShadowWeaponHit(e, amount, "Fan of Knives hits", true);
                if (e.hp > 0)
                {
                    Bleed(e);
                    ApplyShadowPoison(e, 1, Skill(Skills.Poison, 2));
                    log.Add($"Fan of Knives leaves {e.name} bleeding and poisoned.");
                }
            }
        }

        void ShadowTwin(Enemy target)
        {
            if (target.hp <= 0) return;
            ShadowWeaponHit(target, Math.Max(1, hero.attack * SB("shadow_twin", 1) / 100), "Shadow Twin hits", true);
            if (target.bleeds.Count > 0)
                foreach (var e in enemies.Where(e => e != target && e.hp > 0).ToList())
                {
                    for (int i = 0; i < SB("shadow_twin", 2); i++) Bleed(e);
                    log.Add($"Shadow Twin spreads Bleed to {e.name}.");
                }
        }

        void ShadowOnDodge(Enemy enemy)
        {
            if (!IsShadowblade) return;
            sbDodges++;
            sbCourtDodgeCounter++;
            if (SBHas("umbral_echo")) sbEchoes = Math.Min(SB("umbral_echo"), sbEchoes + 1);
            if (SBHas("court_of_shadows") && sbCourtDodgeCounter % 2 == 0)
                sbShadows = Math.Min(SB("court_of_shadows"), sbShadows + 1);
            if (SBHas("momentum"))
            {
                sbMomentum = Math.Min(SBHas("perfect_form") ? SB("perfect_form") : SB("momentum"), sbMomentum + 1);
                sbMomentumTurns = SBHas("perfect_form") ? int.MaxValue : SB("momentum", 3);
                log.Add($"Momentum rises to {sbMomentum} stack(s).");
            }
            if (SBHas("umbral_echo")) log.Add($"You store an Umbral Echo ({sbEchoes}).");
            if (SBHas("court_of_shadows") && sbCourtDodgeCounter % 2 == 0)
                log.Add($"A shadow joins the Court ({sbShadows}).");
            if (SBHas("toxic_reflex"))
            {
                ApplyShadowPoison(enemy, SB("toxic_reflex"), SB("toxic_reflex", 1));
                log.Add($"Toxic Reflex poisons {enemy.name}.");
            }
            if (SBHas("caltrops") && sbCaltropsTriggered.Add(enemy))
            {
                ShadowWeaponHit(enemy, Math.Max(1, hero.attack * SB("caltrops") / 100), "Caltrops hit", false);
                if (enemy.hp > 0)
                {
                    enemy.blinded = true;
                    log.Add($"Caltrops blinds {enemy.name}.");
                }
            }
        }

        void ShadowEnemyTurnStart(Enemy enemy)
        {
            if (IsShadowblade && enemy != null) sbCaltropsTriggered.Remove(enemy);
        }

        void ShadowEnemyMiss(Enemy enemy, bool blindedMiss)
        {
            if (!IsShadowblade || enemy == null) return;
            if (SBHas("caltrops") && sbCaltropsTriggered.Add(enemy))
            {
                ShadowWeaponHit(enemy, Math.Max(1, hero.attack * SB("caltrops") / 100), "Caltrops hit", false);
                if (enemy.hp > 0)
                {
                    enemy.blinded = true;
                    log.Add($"Caltrops blinds {enemy.name}.");
                }
            }
            if (blindedMiss && SBHas("nightfall"))
                ShadowWeaponHit(enemy, Math.Max(1, hero.attack * SB("nightfall") / 100), "Nightfall strikes", false);
        }

        void ShadowOnVanish()
        {
            if (!IsShadowblade || !SBHas("vanishing_act")) return;
            sbVanishingCrit = true;
            foreach (var e in enemies.Where(e => e.hp > 0)) e.blinded = true;
            log.Add("Vanishing Act blinds all enemies.");
        }

        void ShadowReleaseEchoes()
        {
            if (!IsShadowblade || sbEchoes <= 0) return;
            int count = sbEchoes;
            sbEchoes = 0;
            foreach (int _ in Enumerable.Range(0, count))
            {
                Enemy target = FirstAlive();
                if (target == null) break;
                ShadowWeaponHit(target, Math.Max(1, hero.attack * SB("umbral_echo", 1) / 100), "Umbral Echo hits", true);
            }
        }

        void ShadowOnDotDamage(Enemy target, int dealt, bool bleedOrPoison)
        {
            if (!IsShadowblade || !bleedOrPoison || dealt <= 0) return;
            if (SBHas("sanguine_tonic")) Heal(dealt * SB("sanguine_tonic") / 100);
        }

        void ShadowDotTick(Enemy target, bool bleed, float scale = 1f)
        {
            if (target == null || target.hp <= 0 || target.bleeds.Count == 0) return;
            int percent = Has(Skills.Opportunity) ? Skill(Skills.Opportunity, 1) : Skills.Find(Skills.Opportunity).second[0];
            float bonus = target.poisonTurns > 0 ? Skill(Skills.Hemorrhage) : 0;
            if (target.hp * 2 < target.maxHp && SBHas("cruel_intent")) bonus += SB("cruel_intent");
            bonus += HeroPower.DotDamage(run);
            float amount = target.maxHp * percent / 100f * target.bleeds.Count * scale;
            amount *= 1f + bonus / 100f;
            bool crit = HeroPower.DotCrit(run) && Chance(CritChance(target));
            if (crit) amount *= CritPower(target);
            int dealt = Damage(target, Math.Max(1, (int)Math.Round(amount)),
                n => $"{target.name} bleeds for {n}." + (crit ? " (Crit)" : ""),
                StrikeKind.Tick, crit: crit, tag: "bleed");
            if (SBHas("crimson_tide") && dealt > 0)
                foreach (var other in enemies.Where(e => e != target && e.hp > 0).ToList())
                    Damage(other, Math.Max(1, dealt * SB("crimson_tide") / 100), n => $"Crimson Tide splashes {n} to {other.name}.", StrikeKind.Tick, true, tag: "bleed");
        }

        void ShadowPoisonTick(Enemy target, float scale = 1f)
        {
            if (target == null || target.hp <= 0 || target.poisonTurns <= 0) return;
            int poisonPercent = Has(Skills.Poison) ? Skill(Skills.Poison, 1) : Skills.Find(Skills.Poison).second[0];
            int attackPercent = Has(Skills.Poison) ? Skill(Skills.Poison, 3) : Skills.Find(Skills.Poison).fourth[0];
            float bonus = HeroPower.DotDamage(run);
            if (target.hp * 2 < target.maxHp && SBHas("cruel_intent")) bonus += SB("cruel_intent");
            float amount = (target.maxHp * poisonPercent / 100f + hero.attack * attackPercent / 100f) * target.poisonStacks * scale;
            amount *= 1f + bonus / 100f;
            bool crit = HeroPower.DotCrit(run) && Chance(CritChance(target));
            if (crit) amount *= CritPower(target);
            Damage(target, Math.Max(1, (int)Math.Round(amount)),
                n => $"Poison deals {n} to {target.name}." + (crit ? " (Crit)" : ""),
                StrikeKind.Tick, crit: crit, tag: "poison");
            target.poisonTurns--;
        }

        void ShadowOnEnemyDeath(Enemy target, bool poisonedAtDeath, int bleedStacksAtDeath)
        {
            if (!IsShadowblade || target == null) return;
            if (SBHas("reapers_due") && sbReaperArmed && !sbReaperConsumed && enemies.IndexOf(target) == sbReaperEnemy)
            {
                sbReaperArmed = false;
                sbReaperConsumed = true;
                target.shadowMarked = false;
                log.Add("The Reaper's Due mark is lost.");
            }
            if (SBHas("marked_for_death") && enemies.IndexOf(target) == sbMarkedEnemy)
            {
                Enemy next = enemies.Where(e => e.hp > 0).OrderByDescending(e => e.hp).FirstOrDefault();
                target.shadowMarked = false;
                sbMarkedEnemy = next == null ? -1 : enemies.IndexOf(next);
                if (next != null)
                {
                    next.shadowMarked = true;
                    log.Add($"Marked for Death passes to {next.name}.");
                }
            }
            if (SBHas("toxic_bloom") && poisonedAtDeath)
                foreach (var e in enemies.Where(e => e.hp > 0).ToList())
                {
                    ApplyShadowPoison(e, Math.Min(SB("toxic_bloom"), target.poisonStacks), Skill(Skills.Poison, 2));
                    e.poisonStacks = Math.Min(SB("toxic_bloom"), e.poisonStacks);
                    log.Add($"Toxic Bloom spreads Poison to {e.name}.");
                }
            if (SBHas("plaguefather") && poisonedAtDeath)
                foreach (var e in enemies.Where(e => e.hp > 0).ToList())
                {
                    ApplyShadowPoison(e, SB("plaguefather", 1), Skill(Skills.Poison, 2));
                    for (int i = 0; i < SB("plaguefather", 2); i++) Bleed(e);
                    log.Add($"Plaguefather spreads both afflictions to {e.name}.");
                }
            if (SBHas("crimson_tide") && bleedStacksAtDeath > 0)
            {
                Enemy next = enemies.Where(e => e.hp > 0).OrderBy(e => Math.Abs(enemies.IndexOf(e) - enemies.IndexOf(target))).FirstOrDefault();
                if (next != null) for (int i = 0; i < bleedStacksAtDeath; i++) Bleed(next);
            }
            if (SBHas("assassins_contract") && !sbContractCompleted && enemies.IndexOf(target) == sbContractEnemy)
                ShadowCompleteContract();
        }

        void ShadowCompleteContract()
        {
            if (sbContractCompleted) return;
            sbContractCompleted = true;
            if (sbContractEnemy >= 0 && sbContractEnemy < enemies.Count)
                enemies[sbContractEnemy].contractMarked = false;
            vanishUsed = false;
            perfectUsed = false;
            if (SBHas("perfect_dodge")) { evasionBonus = Skill(Skills.Evasion, 1); perfectReady = false; }
            sbContractCritTurns = SB("assassins_contract") >= 40 ? 3 : 0;
            log.Add("Assassin's Contract is fulfilled. Vanish is ready again.");
            CheckVanish();
            if (Alive) Attack(FirstAlive(), 1f, false, true, "Contract strike");
        }

        void ShadowExecutionReward()
        {
            if (!SBHas("death_incarnate")) return;
            sbDeathIncarnateStacks = Math.Min(SB("death_incarnate", 1), sbDeathIncarnateStacks + 1);
            if (Alive) Attack(FirstAlive(), 1f, false, true, "Death Incarnate");
        }

        void ShadowExecute(Enemy target, string source)
        {
            if (target == null || target.hp <= 0 || target.boss) return;
            int dealt = target.hp;
            bool poisonedAtDeath = target.poisonTurns > 0;
            int bleedStacksAtDeath = target.bleeds.Count;
            target.hp = 0;
            target.shadowMarked = false;
            log.Add($"{source} executes {target.name} for {dealt}.", new Strike
            {
                heroAttacks = true,
                enemy = enemies.IndexOf(target),
                defeated = true,
                kind = StrikeKind.Hit,
                popup = "execute"
            });
            ShadowOnEnemyDeath(target, poisonedAtDeath, bleedStacksAtDeath);
            FrostNova();
            if (Has(Skills.DeathMark)) DeathMark(hero.attack);
            ShadowExecutionReward();
        }
    }
}
