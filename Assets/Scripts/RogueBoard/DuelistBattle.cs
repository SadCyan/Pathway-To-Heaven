using System;
using System.Collections.Generic;
using System.Linq;

namespace RogueBoard
{
    partial class Battle
    {
        bool IsDuelist => Classes.OrDefault(run.classId).id == "duelist";

        int duFocus, duFlowStacks, duFlurryThisTurn, duExtraHitsThisTurn, duTotalExtraHitsThisTurn;
        int duCritDamageStacks, duGrandmasterCritStacks, duFocusSpendCritStacks;
        int duNextCritChancePct, duNextCritDamagePct, duNextAttackDamageBonusPct;
        int duLastStandDrTurns, duLastStandHealTurns, duLastStandHealPct;
        int duCritFocusTurnsUsed, duRiposteDepth;
        int duVitalFlowTurnUsed, duHeartseekerDrTurns;
        int duAdvanceFocusActionId, duActionCounter;
        bool duPerfectStrikeArmed, duPerfectStrikePendingConsume, duLastStandArmed;
        bool duLastStandUsed, duLastArgumentUsed;
        bool duNextGuaranteedCrit, duVerdictUsed, duResolvingCyclone;
        bool duFirstBattleAttackDone;
        Enemy duLastHitTarget;
        readonly Dictionary<Enemy, int> duStaggeredHitsByEnemy = new Dictionary<Enemy, int>();
        readonly Dictionary<Enemy, int> duStaggerExpiryCritChance = new Dictionary<Enemy, int>();
        readonly HashSet<Enemy> duBlindingDanceTurnGuard = new HashSet<Enemy>();

        int DuelistMaxFocus() => 6 + Skill(Skills.Concentration);

        void DuelistStartBattle()
        {
            duFocus = 0;
            duFlowStacks = 0;
            duFlurryThisTurn = 0;
            duExtraHitsThisTurn = 0;
            duTotalExtraHitsThisTurn = 0;
            duCritDamageStacks = 0;
            duGrandmasterCritStacks = 0;
            duFocusSpendCritStacks = 0;
            duNextCritChancePct = 0;
            duNextCritDamagePct = 0;
            duNextAttackDamageBonusPct = 0;
            duLastStandDrTurns = 0;
            duLastStandHealTurns = 0;
            duLastStandHealPct = 0;
            duCritFocusTurnsUsed = 0;
            duRiposteDepth = 0;
            duVitalFlowTurnUsed = 0;
            duHeartseekerDrTurns = 0;
            duAdvanceFocusActionId = -1;
            duActionCounter = 0;
            duPerfectStrikeArmed = false;
            duPerfectStrikePendingConsume = false;
            duLastStandArmed = false;
            duLastStandUsed = false;
            duLastArgumentUsed = false;
            duNextGuaranteedCrit = false;
            duVerdictUsed = false;
            duResolvingCyclone = false;
            duFirstBattleAttackDone = false;
            duLastHitTarget = null;
            duStaggeredHitsByEnemy.Clear();
            duStaggerExpiryCritChance.Clear();
            duBlindingDanceTurnGuard.Clear();

            foreach (var e in enemies)
            {
                e.duelistDefenseShredPct = 0;
                e.duelistBlindStacks = 0;
                e.duelistBlindTurnsThisRound = 0;
            }

            if (!IsDuelist) return;
            if (Has(Skills.DuelistsCrown)) GainDuelistFocus(Skill(Skills.DuelistsCrown), allowHeal: false);
        }

        void DuelistEndBattle() => DuelistStartBattle();

        void DuelistRoundStart()
        {
            if (!IsDuelist) return;
            duFlurryThisTurn = 0;
            duExtraHitsThisTurn = 0;
            duTotalExtraHitsThisTurn = 0;
            duCritFocusTurnsUsed = 0;
            duVitalFlowTurnUsed = 0;
            duBlindingDanceTurnGuard.Clear();
            foreach (var e in enemies) e.duelistBlindTurnsThisRound = 0;

            if (duHeartseekerDrTurns > 0) duHeartseekerDrTurns--;

            if (duLastStandHealTurns > 0)
            {
                duLastStandHealTurns--;
                Heal(Math.Max(1, hero.maxHp * duLastStandHealPct / 100));
            }

            if (Has(Skills.DuelistsPledge) && duFocus >= Skill(Skills.DuelistsPledge))
            {
                duPerfectStrikeArmed = true;
                log.Add("Duelist's Pledge arms a Perfect Strike!");
            }
        }

        void DuelistRoundEnd()
        {
            if (!IsDuelist) return;
            if (duLastStandDrTurns > 0) duLastStandDrTurns--;
        }

        int DuelistCritBonus(Enemy target)
        {
            if (!IsDuelist) return 0;
            int bonus = Skill(Skills.DuelistPrecision);
            if (Has(Skills.FocusedStrike)) bonus += duFocus * Skill(Skills.FocusedStrike);
            if (Has(Skills.LethalPrecision)) bonus += Skill(Skills.LethalPrecision);
            if (target != null && target.blinded) bonus += Skill(Skills.Feint, 1);

            if (target != null && Has(Skills.VitalPoint))
            {
                int pct = Has(Skills.Executioner) ? 75 : 60;
                if (target.hp * 100 < target.maxHp * pct)
                    bonus += Skill(Skills.VitalPoint) + Skill(Skills.VitalMastery);
            }

            if (Has(Skills.FlowingSteel)) bonus += duFlowStacks * Skill(Skills.FlowingSteel, 1);
            if (target != null && (target.staggerTurns > 0 || target.blinded)) bonus += Skill(Skills.RelentlessAdvance);
            if (target != null && target.duelistBlindStacks > 0) bonus += target.duelistBlindStacks * Skill(Skills.BlindingDance);
            if (duNextCritChancePct > 0) bonus += duNextCritChancePct;
            if (target != null && duStaggerExpiryCritChance.TryGetValue(target, out int sBonus)) bonus += sBonus;

            if (Has(Skills.OpeningGambit) && round % Math.Max(1, Skill(Skills.OpeningGambit, 2)) == 0)
                bonus += Skill(Skills.OpeningGambit, 3);

            return bonus;
        }

        void DuelistBeforeAttack(Enemy target, bool firstAttack, bool swing, ref float power, ref bool canMiss, ref float bonus)
        {
            if (!IsDuelist) return;
            duActionCounter++;
            duPerfectStrikePendingConsume = false;

            if (Has(Skills.Concentration) && duFocus > 0)
                bonus += duFocus * Skill(Skills.Concentration, 1) / 100f;

            if (firstAttack && Has(Skills.GrandmastersPoise))
            {
                canMiss = false;
                bonus += Skill(Skills.GrandmastersPoise) / 100f;
            }

            if (target != null && target.blinded && Has(Skills.Misdirection))
            {
                canMiss = false;
                bonus += Skill(Skills.Misdirection) / 100f;
            }

            if (Has(Skills.FocusedDuelist))
            {
                int req = Skills.Level(run, Skills.FocusedDuelist) >= 2 ? 3 : 4;
                if (duFocus >= req) bonus += Skill(Skills.FocusedDuelist, 2) / 100f;
                int noMissReq = DuelistMaxFocus();
                if (duFocus >= noMissReq) canMiss = false;
            }

            if (swing && Has(Skills.PerfectDuelist) && duFocus >= 4)
                bonus += Skill(Skills.PerfectDuelist) / 100f;

            if (swing && duNextAttackDamageBonusPct > 0)
            {
                bonus += duNextAttackDamageBonusPct / 100f;
                duNextAttackDamageBonusPct = 0;
            }

            if (swing && duPerfectStrikeArmed)
            {
                int spent = Has(Skills.PledgeMastery) ? duFocus / 2 : duFocus;
                int perFocus = Has(Skills.PledgeMastery) ? Skill(Skills.PledgeMastery) : Skill(Skills.DuelistsPledge, 1);
                bonus += spent * perFocus / 100f;
                duPerfectStrikePendingConsume = true;
            }

            if (swing && !duFirstBattleAttackDone)
            {
                duFirstBattleAttackDone = true;
                if (Has(Skills.OpeningGambit))
                {
                    duNextGuaranteedCrit = true;
                    bonus += Skill(Skills.OpeningGambit) / 100f;
                }
                if (Has(Skills.DuelistsCrown))
                {
                    duNextGuaranteedCrit = true;
                    bonus += Skill(Skills.DuelistsCrown, 1) / 100f;
                }
            }

            int aliveCount = enemies.Count(e => e.hp > 0);
            if (aliveCount == 1 && Has(Skills.PiercingThrust))
                bonus += Skill(Skills.PiercingThrust, 1) / 100f;
            if (Has(Skills.CorneredBeast) && hero.hp * 100 < hero.maxHp * Skill(Skills.CorneredBeast))
                bonus += Skill(Skills.CorneredBeast, 2) / 100f;
        }

        int DuelistAdjustDefense(Enemy target, int defense, bool isCrit)
        {
            if (!IsDuelist) return defense;
            if (target.duelistDefenseShredPct > 0)
                defense = defense * (100 - target.duelistDefenseShredPct) / 100;

            if (Has(Skills.Heartseeker))
                defense = defense * (100 - Skill(Skills.Heartseeker)) / 100;
            else if (Has(Skills.PiercingThrust))
            {
                int ignore = Skill(Skills.PiercingThrust);
                if (isCrit && enemies.Count(e => e.hp > 0) == 1) ignore = Math.Min(100, ignore + 10);
                defense = defense * (100 - ignore) / 100;
            }

            if (isCrit && Has(Skills.LethalPrecision))
                defense = defense * (100 - Skill(Skills.LethalPrecision, 1)) / 100;
            if (Has(Skills.RelentlessAdvance) && (target.staggerTurns > 0 || target.blinded))
                defense = defense * (100 - Skill(Skills.RelentlessAdvance, 1)) / 100;

            if (Has(Skills.PiercingCrescendo) && target == duLastHitTarget &&
                duStaggeredHitsByEnemy.TryGetValue(target, out int h) && h > 0 && h % Skill(Skills.PiercingCrescendo) == 0)
                return 0;

            return defense;
        }

        bool DuelistForcedCrit(Enemy target, bool swing, ref float power)
        {
            if (!IsDuelist) return false;
            if (duNextGuaranteedCrit)
            {
                duNextGuaranteedCrit = false;
                if (duLastStandArmed)
                {
                    duLastStandArmed = false;
                    power *= 1f + Skill(Skills.LastStand, 2) / 100f;
                }
                return true;
            }
            if (log.countering && Has(Skills.PerfectRiposte) && target != null && (target.blinded || target.staggerTurns > 0))
                return true;
            return false;
        }

        float DuelistAttackMultiplier(Enemy target, bool swing, bool isCrit)
        {
            if (!IsDuelist) return 1f;
            float mult = 1f;
            if (isCrit)
            {
                mult += Math.Min(30, duCritDamageStacks * Skill(Skills.CriticalMastery)) / 100f;
                mult += duGrandmasterCritStacks * Skill(Skills.GrandmastersPoise, 1) / 100f;
                mult += duFocusSpendCritStacks * Skill(Skills.DuelistsCrown, 2) / 100f;
                mult += Skill(Skills.DuelistPrecision, 1) / 100f;
                if (Has(Skills.FlowingSteel)) mult += duFlowStacks * Skill(Skills.FlowingSteel, 2) / 100f;
                if (Has(Skills.PiercingCrescendo)) mult += Skill(Skills.PiercingCrescendo, 1) / 100f;
                if (duNextCritDamagePct > 0) { mult += duNextCritDamagePct / 100f; duNextCritDamagePct = 0; }
                if (target != null && target.blinded) mult += Skill(Skills.FeintMastery, 1) / 100f;
                if (enemies.Count(e => e.hp > 0) == 1)
                {
                    mult += Skill(Skills.LoneDuel, 1) / 100f;
                    mult += Skill(Skills.Heartseeker, 2) / 100f;
                }
                if (target != null && Has(Skills.CoupDeGrace) && target.hp * 100 < target.maxHp * Skill(Skills.CoupDeGrace))
                    mult += Skill(Skills.CoupDeGrace, 1) / 100f;
            }
            return mult;
        }

        void DuelistAfterLandedAttack(Enemy target, bool swing, bool isCrit, int hit, int hpBefore)
        {
            if (!IsDuelist) return;

            if (swing && duPerfectStrikePendingConsume)
            {
                int spent = Has(Skills.PledgeMastery) ? duFocus / 2 : duFocus;
                ConsumeDuelistFocus(spent);
                duPerfectStrikeArmed = false;
                duPerfectStrikePendingConsume = false;
            }

            if (target.duelistBlindStacks > 0) target.duelistBlindStacks = 0;
            if (duStaggerExpiryCritChance.ContainsKey(target)) duStaggerExpiryCritChance.Remove(target);
            duNextCritChancePct = 0;

            int count = (duStaggeredHitsByEnemy.TryGetValue(target, out int prev) ? prev : 0) + 1;
            duStaggeredHitsByEnemy[target] = count;
            duLastHitTarget = target;

            if (Has(Skills.PiercingCrescendo) && count % Skill(Skills.PiercingCrescendo) == 0)
                GainDuelistFocus(1, allowHeal: false);

            if (isCrit)
            {
                GainDuelistFocus(1, allowHeal: true);
                if (Has(Skills.PerfectDuelist) && duCritFocusTurnsUsed == 0)
                {
                    duCritFocusTurnsUsed = 1;
                    GainDuelistFocus(1, allowHeal: false);
                }
                if (Has(Skills.CriticalMastery)) duCritDamageStacks++;
                if (Has(Skills.GrandmastersPoise))
                    duGrandmasterCritStacks = Math.Min(Skill(Skills.GrandmastersPoise, 2), duGrandmasterCritStacks + 1);

                if (Has(Skills.VitalFlow) && duVitalFlowTurnUsed == 0)
                {
                    duVitalFlowTurnUsed = 1;
                    Heal(Math.Max(1, hero.maxHp * Skill(Skills.VitalFlow) / 100));
                }

                if (target.hp * 100 < target.maxHp * (Has(Skills.Executioner) ? 75 : 60) && Has(Skills.VitalPoint))
                    Heal(Math.Max(1, hero.maxHp * (Skill(Skills.VitalPoint, 1) + Skill(Skills.VitalMastery, 1)) / 100));
                if (target.hp * 100 < target.maxHp * Skill(Skills.CoupDeGrace) && Has(Skills.CoupDeGrace))
                    Heal(Math.Max(1, hero.maxHp * Skill(Skills.CoupDeGrace, 2) / 100));
                if (Has(Skills.LastArgument) && hero.hp * 100 <= hero.maxHp * Skill(Skills.LastArgument))
                    Heal(Math.Max(1, hero.maxHp * Skill(Skills.LastArgument, 1) / 100));

                if (Has(Skills.DuelistsVerdict) && !duVerdictUsed && hpBefore * 100 < target.maxHp * Skill(Skills.DuelistsVerdict))
                {
                    duVerdictUsed = true;
                    if (!target.boss)
                    {
                        Damage(target, target.hp + 999999, n => $"Duelist's Verdict executes {target.name} for {n}.", StrikeKind.Hit, crit: true);
                        GainDuelistFocus(1, allowHeal: false);
                    }
                    else
                    {
                        Damage(target, Math.Max(1, (int)Math.Round(hero.attack * Skill(Skills.DuelistsVerdict, 1) / 100f)),
                            n => $"Duelist's Verdict strikes {target.name} for {n}.", StrikeKind.Hit, crit: true);
                    }
                }

                if (target.hp <= 0 && log.countering && Has(Skills.PerfectRiposte))
                    duNextGuaranteedCrit = true;
            }

            bool advanceGrantedThisAction = false;
            if (target.hp > 0 && SkillRoll(Skill(Skills.Disarm) + Skill(Skills.RuthlessDisarm)))
            {
                target.staggerTurns = Math.Max(target.staggerTurns, 1);
                if (Has(Skills.SilencingFlourish))
                {
                    GainDuelistFocus(1, allowHeal: false);
                    duNextCritChancePct = Math.Max(duNextCritChancePct, Skill(Skills.SilencingFlourish));
                }
                if (Has(Skills.RelentlessAdvance) && !advanceGrantedThisAction)
                {
                    advanceGrantedThisAction = true;
                    GainDuelistFocus(1, allowHeal: false);
                }
            }

            if (target.hp > 0 && SkillRoll(Skill(Skills.Feint) + Skill(Skills.FeintMastery)))
            {
                target.blinded = true;
                if (Has(Skills.RelentlessAdvance) && !advanceGrantedThisAction)
                {
                    advanceGrantedThisAction = true;
                    GainDuelistFocus(1, allowHeal: false);
                }
            }

            if (swing && target.staggerTurns > 0 && Has(Skills.StaggeringBlow) &&
                count % Skill(Skills.StaggeringBlow) == 0 && duRiposteDepth < 2)
            {
                duRiposteDepth++;
                Counter(target, Skill(Skills.StaggeringBlow, 1) / 100f);
                duRiposteDepth--;
            }

            if (Alive && Chance(Skill(Skills.BladeDance) + Skill(Skills.BladeDanceMastery)))
            {
                int maxExtra = Has(Skills.BladeDanceMastery) ? 3 : 1;
                if (duExtraHitsThisTurn < maxExtra)
                {
                    duExtraHitsThisTurn++;
                    duTotalExtraHitsThisTurn++;
                    float pct = Skill(Skills.BladeDance, 1) * (1f + Skill(Skills.WhirlingBlade) / 100f) / 100f;
                    Attack(target, pct, false, false, "Blade Dance strikes", preserveCadence: true);
                    if (Has(Skills.WhirlingBlade)) GainDuelistFocus(1, allowHeal: false);
                    OnDuelistExtraHit(target);
                }
            }

            if (isCrit && Alive)
            {
                int cap = Has(Skills.EndlessBlades) ? 5 : 3;
                if (duFlurryThisTurn < cap && Chance(Skill(Skills.Flurry)))
                {
                    duFlurryThisTurn++;
                    duTotalExtraHitsThisTurn++;
                    float pct = Skill(Skills.Flurry, 1) * (1f + Skill(Skills.BladeStorm) / 100f) / 100f;
                    Attack(target, pct, false, false, "Flurry strikes", preserveCadence: true);
                    if (Has(Skills.EndlessBlades)) GainDuelistFocus(1, allowHeal: false);
                    OnDuelistExtraHit(target);
                }
            }
        }

        void OnDuelistExtraHit(Enemy target)
        {
            if (Has(Skills.FlowingSteel))
                duFlowStacks = Math.Min(Has(Skills.EndlessTempest) ? Skill(Skills.EndlessTempest) : Skill(Skills.FlowingSteel), duFlowStacks + 1);

            if (Has(Skills.SunderingBlades))
            {
                int shred = Skill(Skills.SunderingBlades) * (target.staggerTurns > 0 ? 2 : 1);
                target.duelistDefenseShredPct = Math.Min(Skill(Skills.SunderingBlades, 1), target.duelistDefenseShredPct + shred);
            }

            if (Has(Skills.GatheringSteel) && duTotalExtraHitsThisTurn % Skill(Skills.GatheringSteel) == 0)
            {
                GainDuelistFocus(1, allowHeal: false);
                int maxStacks = Math.Max(1, Skill(Skills.GatheringSteel, 2));
                duNextAttackDamageBonusPct = Math.Min(maxStacks * Skill(Skills.GatheringSteel, 1),
                    duNextAttackDamageBonusPct + Skill(Skills.GatheringSteel, 1));
            }

            if (!duResolvingCyclone && Has(Skills.BladeCyclone))
            {
                int freq = Has(Skills.ThousandBladeHurricane) ? Math.Max(2, Skill(Skills.BladeCyclone)) : Skill(Skills.BladeCyclone);
                if (duTotalExtraHitsThisTurn % freq == 0)
                {
                    duResolvingCyclone = true;
                    var others = enemies.Where(e => e != target && e.hp > 0).ToList();
                    if (others.Count > 0)
                    {
                        float pct = (Has(Skills.ThousandBladeHurricane) ? Skill(Skills.ThousandBladeHurricane) : Skill(Skills.BladeCyclone, 1)) / 100f;
                        foreach (var o in others)
                            Attack(o, pct * Area, false, false, "Blade Cyclone hits", preserveCadence: true);
                    }
                    else
                    {
                        float pct = (Has(Skills.ThousandBladeHurricane) ? Skill(Skills.ThousandBladeHurricane, 1) : Skill(Skills.BladeCyclone, 2)) / 100f;
                        Attack(target, pct, false, false, "Blade Cyclone hits", preserveCadence: true);
                    }
                    duResolvingCyclone = false;
                }
            }
        }

        bool DuelistTryParry(Enemy enemy, Strike miss)
        {
            if (!IsDuelist || duRiposteDepth > 2) return false;
            int chance = Skill(Skills.Parry) + Skill(Skills.FlawlessGuard);
            int poiseReq = Skills.Level(run, Skills.DuelistsPoise) >= 2 ? 2 : 3;
            if (duFocus >= poiseReq && Has(Skills.DuelistsPoise)) chance += Skill(Skills.DuelistsPoise);
            if (enemies.Count(e => e.hp > 0) == 1 && Has(Skills.LoneDuel)) chance += Skill(Skills.LoneDuel);
            if (Has(Skills.CorneredBeast) && hero.hp * 100 < hero.maxHp * Skill(Skills.CorneredBeast))
                chance += Skill(Skills.CorneredBeast, 1);
            if (!Chance(chance)) return false;

            miss.popup = "parry";
            log.Add($"You parry {enemy.name}!", miss);
            duRiposteDepth++;

            if (Has(Skills.LastArgument) && hero.hp * 100 < hero.maxHp * Skill(Skills.LastArgument))
                GainDuelistFocus(2, allowHeal: false);
            else if (Has(Skills.DefensiveRiposte))
                GainDuelistFocus(1, allowHeal: false);
            else if (Has(Skills.FocusedStrike))
                GainDuelistFocus(1, allowHeal: false);

            if (Has(Skills.DefensiveRiposte)) AddShieldPct(Skill(Skills.DefensiveRiposte));
            if (Has(Skills.FlawlessGuard)) { AddShieldPct(Skill(Skills.FlawlessGuard, 1)); duNextAttackDamageBonusPct += Skill(Skills.FlawlessGuard, 2); }
            if (Has(Skills.MirrorOfSteel)) Heal(Math.Max(1, hero.maxHp * Skill(Skills.MirrorOfSteel, 2) / 100));
            if (Has(Skills.CorneredBeast) && hero.hp * 100 < hero.maxHp * Skill(Skills.CorneredBeast))
                Heal(Math.Max(1, hero.maxHp * Skill(Skills.CorneredBeast, 3) / 100));

            int hpBefore = enemy.hp;
            float pct = Skill(Skills.Parry, 1) * (1f + Skill(Skills.RiposteMastery) / 100f) / 100f;
            Counter(enemy, pct);
            bool firstCrit = enemy.hp < hpBefore && Chance(CritChance(enemy) + Skill(Skills.RiposteMastery, 1));

            if (Has(Skills.ReflexiveControl) && enemy.hp > 0)
            {
                int rChance = Skill(Skills.ReflexiveControl);
                if (Chance(rChance)) { enemy.staggerTurns = Math.Max(enemy.staggerTurns, 1); GainDuelistFocus(1, allowHeal: false); }
                if (Chance(rChance)) { enemy.blinded = true; GainDuelistFocus(1, allowHeal: false); }
            }

            bool anyRiposteCrit = firstCrit;
            if (Has(Skills.RiposteCascade) && enemy.hp > 0)
            {
                float secondPct = Has(Skills.MirrorOfSteel) ? Skill(Skills.MirrorOfSteel) / 100f : Skill(Skills.RiposteCascade) / 100f;
                int before2 = enemy.hp;
                Counter(enemy, secondPct);
                bool secondCrit = enemy.hp < before2 && Chance(CritChance(enemy));
                anyRiposteCrit |= secondCrit;

                if (anyRiposteCrit)
                {
                    GainDuelistFocus(1, allowHeal: false);
                    duNextCritChancePct = Math.Max(duNextCritChancePct, Skill(Skills.RiposteCascade, 1));
                }
                if (Has(Skills.MirrorOfSteel) && secondCrit && enemy.hp > 0)
                    Counter(enemy, Skill(Skills.MirrorOfSteel, 1) / 100f);
            }
            else if (firstCrit && Has(Skills.RiposteCascade))
            {
                GainDuelistFocus(1, allowHeal: false);
                duNextCritChancePct = Math.Max(duNextCritChancePct, Skill(Skills.RiposteCascade, 1));
            }

            duRiposteDepth--;
            return true;
        }

        int DuelistIncomingDamage(int taken)
        {
            if (!IsDuelist) return taken;
            int poiseReq = Skills.Level(run, Skills.DuelistsPoise) >= 2 ? 2 : 3;
            if (Has(Skills.DuelistsPoise) && duFocus >= poiseReq)
            {
                poisoned = false;
                bleeding = false;
            }
            if (duLastStandDrTurns > 0 && Has(Skills.UndyingEdge))
                taken = Math.Max(1, taken * (100 - Skill(Skills.UndyingEdge)) / 100);
            if (Has(Skills.FocusedDuelist))
                taken = Math.Max(1, taken * (100 - Math.Min(6 * Skill(Skills.FocusedDuelist), duFocus * Skill(Skills.FocusedDuelist))) / 100);
            return taken;
        }

        void DuelistAfterEnemyHit(Enemy enemy, int healthDamage)
        {
            if (!IsDuelist) return;
            int poiseReq = Skills.Level(run, Skills.DuelistsPoise) >= 2 ? 2 : 3;
            if (Has(Skills.DuelistsPoise) && duFocus >= poiseReq)
                enemy.staggerTurns = 0;
        }

        void DuelistOnEnemyMiss(Enemy enemy, bool blind)
        {
            if (!IsDuelist || !blind || !Has(Skills.BlindingDance)) return;
            if (!duBlindingDanceTurnGuard.Add(enemy)) return;
            GainDuelistFocus(1, allowHeal: false);
            enemy.duelistBlindStacks = Math.Min(Skill(Skills.BlindingDance, 1), enemy.duelistBlindStacks + 1);
        }

        void DuelistOnStaggerExpired(Enemy enemy)
        {
            if (!IsDuelist || !Has(Skills.RelentlessPursuit)) return;
            duStaggerExpiryCritChance[enemy] = Math.Max(
                duStaggerExpiryCritChance.TryGetValue(enemy, out int cur) ? cur : 0,
                Skill(Skills.RelentlessPursuit, 1));
        }

        void DuelistOnEnemyDeath(Enemy dead)
        {
            if (!IsDuelist) return;
            dead.duelistBlindStacks = 0;
            dead.duelistDefenseShredPct = 0;
            duStaggeredHitsByEnemy.Remove(dead);
            duStaggerExpiryCritChance.Remove(dead);
        }

        void GainDuelistFocus(int amount, bool allowHeal)
        {
            if (amount <= 0) return;
            int cap = DuelistMaxFocus();
            if (duFocus >= cap)
            {
                if (Has(Skills.PerfectClarity))
                    duNextCritDamagePct = Math.Min(Skill(Skills.PerfectClarity) * Skill(Skills.PerfectClarity, 1),
                        duNextCritDamagePct + Skill(Skills.PerfectClarity));
                return;
            }
            int added = Math.Min(cap - duFocus, amount);
            duFocus += added;
            if (allowHeal && Has(Skills.FocusedMind))
                Heal(Math.Max(1, hero.maxHp * Skill(Skills.FocusedMind) / 100));
        }

        void ConsumeDuelistFocus(int amount)
        {
            if (amount <= 0) return;
            int spent = Math.Min(duFocus, amount);
            duFocus -= spent;
            if (spent > 0)
            {
                if (Has(Skills.FocusedDuelist))
                {
                    int shieldPct = Skill(Skills.FocusedDuelist, 1) * spent;
                    if (Has(Skills.PerfectDuelist)) shieldPct = shieldPct * (100 + Skill(Skills.PerfectDuelist, 1)) / 100;
                    AddShieldPct(shieldPct);
                }
                if (Has(Skills.DuelistsCrown))
                    duFocusSpendCritStacks = Math.Min(Skill(Skills.DuelistsCrown, 3), duFocusSpendCritStacks + 1);
            }
        }

        bool DuelistCheckLethal()
        {
            if (!IsDuelist || hero.hp > 0) return false;

            if (Has(Skills.LastStand) && !duLastStandUsed)
            {
                duLastStandUsed = true;
                duLastStandArmed = true;
                hero.hp = Math.Max(1, hero.maxHp * Skill(Skills.LastStand) / 100);
                GainDuelistFocus(Skill(Skills.LastStand, 1), allowHeal: false);
                duNextGuaranteedCrit = true;
                if (Has(Skills.UndyingEdge))
                {
                    duLastStandDrTurns = 2;
                    duLastStandHealTurns = 2;
                    duLastStandHealPct = Skill(Skills.UndyingEdge, 1);
                }
                if (Has(Skills.LastBreath))
                {
                    GainDuelistFocus(1, allowHeal: false);
                    foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                        Damage(e, Math.Max(1, hero.attack * Skill(Skills.LastBreath) / 100),
                            n => $"Last Breath hits {e.name} for {n}.", StrikeKind.Hit, true);
                }
                log.Add("Last Stand keeps you fighting!");
                return true;
            }

            if (Has(Skills.LastArgument) && !duLastArgumentUsed && duFocus >= 4 &&
                hero.hp * 100 <= hero.maxHp * Skill(Skills.LastArgument))
            {
                duLastArgumentUsed = true;
                ConsumeDuelistFocus(4);
                hero.hp = 1;
                AddShieldPct(Skill(Skills.LastArgument, 2));
                log.Add("Last Argument saves you at 1 HP!");
                return true;
            }

            return false;
        }
    }
}