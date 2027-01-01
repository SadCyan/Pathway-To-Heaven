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
        int duFirstAttackTurn, duHitSerial, duFocusMindSerial;
        bool duPerfectStrikeArmed, duPerfectStrikePendingConsume, duLastStandArmed;
        bool duLastStandUsed, duLastArgumentUsed;
        bool duNextGuaranteedCrit, duVerdictUsed, duResolvingCyclone, duResolvingTempest;
        bool duFirstBattleAttackDone, duLastLandedCrit;
        bool duPendingFlurry, duAttackIsFlurry, duAttackIsTurnFirst, duPerfectStrikeCrit;
        Enemy duLastHitTarget;
        int duHeroHpBeforeHit, duLandCount, duNextAttackDepth, duFlawlessNextPct;
        bool duHeartseekerDrArmed;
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
            duFirstAttackTurn = -1;
            duHitSerial = 0;
            duFocusMindSerial = -1;
            duPerfectStrikeArmed = false;
            duPerfectStrikePendingConsume = false;
            duLastStandArmed = false;
            duLastStandUsed = false;
            duLastArgumentUsed = false;
            duNextGuaranteedCrit = false;
            duVerdictUsed = false;
            duResolvingCyclone = false;
            duResolvingTempest = false;
            duFirstBattleAttackDone = false;
            duLastLandedCrit = false;
            duPendingFlurry = false;
            duAttackIsFlurry = false;
            duAttackIsTurnFirst = false;
            duPerfectStrikeCrit = false;
            duHeroHpBeforeHit = 0;
            duLandCount = 0;
            duNextAttackDepth = 0;
            duFlawlessNextPct = 0;
            duHeartseekerDrArmed = false;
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
            duCritFocusTurnsUsed = 0;
            duVitalFlowTurnUsed = 0;
            duBlindingDanceTurnGuard.Clear();
            foreach (var e in enemies) e.duelistBlindTurnsThisRound = 0;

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

            // First attack of each turn (not counting ripostes).
            if (duAttackIsTurnFirst && Has(Skills.GrandmastersPoise)) bonus += Skill(Skills.GrandmastersPoise);
            // Opening Gambit: every N turns (value 1 = N), the first attack gains a crit bonus (value 2).
            if (duAttackIsTurnFirst && Has(Skills.OpeningGambit) && round % Math.Max(1, Skill(Skills.OpeningGambit, 1)) == 0)
                bonus += Skill(Skills.OpeningGambit, 2);

            if (duAttackIsFlurry && Has(Skills.BladeStorm)) bonus += Skill(Skills.BladeStorm, 1);
            if (log.countering && Has(Skills.RiposteMastery)) bonus += Skill(Skills.RiposteMastery, 1);

            return bonus;
        }

        void DuelistBeforeAttack(Enemy target, bool firstAttack, bool swing, ref float power, ref bool canMiss, ref float bonus)
        {
            if (!IsDuelist) return;
            duActionCounter++;
            duHitSerial++;
            duPerfectStrikePendingConsume = false;
            duPerfectStrikeCrit = false;
            duAttackIsFlurry = duPendingFlurry;
            duPendingFlurry = false;
            duAttackIsTurnFirst = !log.countering && duFirstAttackTurn != round;
            if (duAttackIsTurnFirst) duFirstAttackTurn = round;

            if (Has(Skills.Concentration) && duFocus > 0)
                bonus += duFocus * Skill(Skills.Concentration, 1) / 100f;
            if (Has(Skills.CriticalMastery)) bonus += Math.Min(30, duCritDamageStacks * Skill(Skills.CriticalMastery)) / 100f;
            if (swing && duFlawlessNextPct > 0) { bonus += duFlawlessNextPct / 100f; duFlawlessNextPct = 0; }

            if (duAttackIsTurnFirst && Has(Skills.GrandmastersPoise))
                canMiss = false;

            if (target != null && target.blinded && Has(Skills.Misdirection))
            {
                canMiss = false;
                bonus += Skill(Skills.Misdirection) / 100f;
            }

            if (Has(Skills.FocusedDuelist))
            {
                int req = Skills.Level(run, Skills.FocusedDuelist) >= 2 ? 3 : 4;
                if (duFocus >= req)
                {
                    bonus += Skill(Skills.FocusedDuelist, 2) / 100f;
                    canMiss = false;
                }
            }

            if (Has(Skills.PerfectDuelist))
            {
                int level = Skills.Level(run, Skills.PerfectDuelist);
                if (duFocus >= (level >= 2 ? 3 : 4)) bonus += Skill(Skills.PerfectDuelist) / 100f;
                if (swing && duFocus >= (level >= 2 ? 5 : 6)) canMiss = false;
            }

            // Endless Tempest: at high Flow, extra attacks and extra hits cannot miss and deal more damage.
            if (!swing && !log.countering && Has(Skills.EndlessTempest) &&
                duFlowStacks >= (Skills.Level(run, Skills.EndlessTempest) >= 2 ? 8 : 6))
            {
                canMiss = false;
                bonus += Skill(Skills.EndlessTempest, 1) / 100f;
            }

            if (target != null && Has(Skills.Executioner) && target.hp * 100 < target.maxHp * 75)
                bonus += Skill(Skills.Executioner) / 100f;

            if (swing && duNextAttackDamageBonusPct > 0)
            {
                bonus += duNextAttackDamageBonusPct / 100f;
                duNextAttackDamageBonusPct = 0;
            }

            // Duelist's Pledge: a Perfect Strike is a guaranteed crit that spends Focus for bonus damage.
            if (swing && duPerfectStrikeArmed)
            {
                int spent = Has(Skills.PledgeMastery) ? duFocus / 2 : duFocus;
                int perFocus = Has(Skills.PledgeMastery) ? Skill(Skills.PledgeMastery) : Skill(Skills.DuelistsPledge, 1);
                bonus += spent * perFocus / 100f;
                duPerfectStrikePendingConsume = true;
                duPerfectStrikeCrit = true;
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

            // Piercing Crescendo: the attack that completes each group of N consecutive landed attacks ignores all defense.
            if (Has(Skills.PiercingCrescendo) && target == duLastHitTarget &&
                duStaggeredHitsByEnemy.TryGetValue(target, out int h) && (h + 1) % Skill(Skills.PiercingCrescendo) == 0)
                return 0;

            return defense;
        }

        bool DuelistForcedCrit(Enemy target, bool swing, ref float power)
        {
            if (!IsDuelist) return false;
            bool psCrit = duPerfectStrikeCrit;
            duPerfectStrikeCrit = false;
            if (psCrit || duNextGuaranteedCrit)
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
            if (log.countering && Has(Skills.RiposteMastery)) mult += Skill(Skills.RiposteMastery) / 100f;
            if (isCrit)
            {
                mult += duGrandmasterCritStacks * Skill(Skills.GrandmastersPoise, 1) / 100f;
                mult += duFocusSpendCritStacks * Skill(Skills.DuelistsCrown, 2) / 100f;
                mult += Skill(Skills.DuelistPrecision, 1) / 100f;
                if (Has(Skills.FocusedStrike)) mult += duFocus * Skill(Skills.FocusedStrike) / 100f;
                if (Has(Skills.FlowingSteel)) mult += duFlowStacks * Skill(Skills.FlowingSteel, 2) / 100f;
                if (Has(Skills.PiercingCrescendo) && target != null && target == duLastHitTarget)
                    mult += Skill(Skills.PiercingCrescendo, 1) / 100f;
                if (duNextCritDamagePct > 0) { mult += duNextCritDamagePct / 100f; duNextCritDamagePct = 0; }
                if (target != null && target.blinded) mult += Skill(Skills.FeintMastery, 1) / 100f;
                if (enemies.Count(e => e.hp > 0) == 1)
                {
                    mult += Skill(Skills.LoneDuel, 1) / 100f;
                    mult += Skill(Skills.Heartseeker, 2) / 100f;
                }
                if (target != null && Has(Skills.CoupDeGrace) && target.hp * 100 < target.maxHp * Skill(Skills.CoupDeGrace))
                    mult += Skill(Skills.CoupDeGrace, 1) / 100f;
                if (log.countering && target != null && (target.blinded || target.staggerTurns > 0) && Has(Skills.PerfectRiposte))
                    mult += Skill(Skills.PerfectRiposte) / 100f;
            }
            return mult;
        }

        void DuelistAfterLandedAttack(Enemy target, bool swing, bool isCrit, int hit, int hpBefore)
        {
            if (!IsDuelist) return;
            duLandCount++;
            int myDepth = duNextAttackDepth;
            duNextAttackDepth = 0;
            bool psHonor = swing && duPerfectStrikePendingConsume && Has(Skills.DuelistsHonor);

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
            duNextCritDamagePct = 0;

            // Duelist's Honor: the Perfect Strike also strikes an extra time (after one-shot buffs are cleared) and grants a shield.
            if (psHonor && Alive && target.hp > 0)
            {
                AddShieldPct(Skill(Skills.DuelistsHonor, 1));
                duTotalExtraHitsThisTurn++;
                int honorIdx = duTotalExtraHitsThisTurn;
                int honorBefore = duLandCount;
                Attack(target, Skill(Skills.DuelistsHonor) / 100f, false, false, "Duelist's Honor strikes", preserveCadence: true);
                if (duLandCount > honorBefore) OnDuelistExtraHit(target, honorIdx);
            }

            int count = (duStaggeredHitsByEnemy.TryGetValue(target, out int prev) ? prev : 0) + 1;
            duStaggeredHitsByEnemy[target] = count;
            duLastHitTarget = target;

            if (Has(Skills.PiercingCrescendo) && count % Skill(Skills.PiercingCrescendo) == 0)
                GainDuelistFocus(1, allowHeal: true);

            if (isCrit)
            {
                GainDuelistFocus(1, allowHeal: true);
                if (Has(Skills.PerfectDuelist) && duCritFocusTurnsUsed == 0)
                {
                    duCritFocusTurnsUsed = 1;
                    GainDuelistFocus(1, allowHeal: true);
                }
                if (Has(Skills.CriticalMastery)) duCritDamageStacks = Math.Min(10, duCritDamageStacks + 1);
                if (Has(Skills.GrandmastersPoise))
                    duGrandmasterCritStacks = Math.Min(Skill(Skills.GrandmastersPoise, 2), duGrandmasterCritStacks + 1);

                if (Has(Skills.VitalFlow) && duVitalFlowTurnUsed == 0)
                {
                    duVitalFlowTurnUsed = 1;
                    Heal(Math.Max(1, hero.maxHp * Skill(Skills.VitalFlow) / 100));
                }

                if (Has(Skills.VitalPoint) && target.hp * 100 < target.maxHp * (Has(Skills.Executioner) ? 75 : 60))
                    Heal(Math.Max(1, hero.maxHp * (Skill(Skills.VitalPoint, 1) + Skill(Skills.VitalMastery, 1)) / 100));
                if (target.hp * 100 < target.maxHp * Skill(Skills.CoupDeGrace) && Has(Skills.CoupDeGrace))
                    Heal(Math.Max(1, hero.maxHp * Skill(Skills.CoupDeGrace, 2) / 100));
                if (Has(Skills.LastArgument) && hero.hp * 100 <= hero.maxHp * Skill(Skills.LastArgument))
                    Heal(Math.Max(1, hero.maxHp * Skill(Skills.LastArgument, 1) / 100));

                // Duelist's Verdict: a crit that leaves the target alive but below the threshold executes it (non-boss)
                // or deals bonus damage (boss). Executions grant one extra attack this turn and 1 Focus.
                if (Has(Skills.DuelistsVerdict) && !duVerdictUsed && target.hp > 0 &&
                    target.hp * 100 < target.maxHp * Skill(Skills.DuelistsVerdict))
                {
                    duVerdictUsed = true;
                    if (!target.boss)
                    {
                        Damage(target, target.hp + 999999, n => $"Duelist's Verdict executes {target.name} for {n}.", StrikeKind.Hit, crit: true);
                        GainDuelistFocus(1, allowHeal: true);
                        duTotalExtraHitsThisTurn++;
                        int vIdx = duTotalExtraHitsThisTurn;
                        var next = FirstAlive();
                        if (next != null)
                        {
                            int vBefore = duLandCount;
                            Attack(next, 1f, false, false, "Duelist's Verdict follow-up hits", preserveCadence: true);
                            if (duLandCount > vBefore) OnDuelistExtraHit(next, vIdx);
                        }
                    }
                    else
                    {
                        Damage(target, Math.Max(1, (int)Math.Round(hit * Skill(Skills.DuelistsVerdict, 1) / 100f)),
                            n => $"Duelist's Verdict strikes {target.name} for {n}.", StrikeKind.Hit, crit: true);
                    }
                }

                if (target.hp <= 0 && log.countering && Has(Skills.PerfectRiposte))
                    duNextGuaranteedCrit = true;

                if (Has(Skills.Heartseeker) && enemies.Count(e => e.hp > 0) == 1)
                    duHeartseekerDrArmed = true;
            }

            bool advanceGrantedThisAction = false;
            bool reflex = log.countering && Has(Skills.ReflexiveControl);
            int reflexScale = reflex ? Skill(Skills.ReflexiveControl) : 100;
            if (target.hp > 0 && SkillRoll((Skill(Skills.Disarm) + Skill(Skills.RuthlessDisarm)) * reflexScale / 100))
            {
                target.staggerTurns = Math.Max(target.staggerTurns, 1);
                if (reflex) GainDuelistFocus(1, allowHeal: true);
                if (Has(Skills.SilencingFlourish))
                {
                    GainDuelistFocus(1, allowHeal: true);
                    duNextCritChancePct = Math.Max(duNextCritChancePct, Skill(Skills.SilencingFlourish));
                }
                if (Has(Skills.RelentlessAdvance) && !advanceGrantedThisAction)
                {
                    advanceGrantedThisAction = true;
                    GainDuelistFocus(1, allowHeal: true);
                }
            }

            if (target.hp > 0 && SkillRoll((Skill(Skills.Feint) + Skill(Skills.FeintMastery)) * reflexScale / 100))
            {
                target.blinded = true;
                if (reflex) GainDuelistFocus(1, allowHeal: true);
                if (Has(Skills.RelentlessAdvance) && !advanceGrantedThisAction)
                {
                    advanceGrantedThisAction = true;
                    GainDuelistFocus(1, allowHeal: true);
                }
            }

            if (swing && target.staggerTurns > 0 && Has(Skills.StaggeringBlow) &&
                count % Skill(Skills.StaggeringBlow) == 0 && duRiposteDepth < 2)
            {
                duRiposteDepth++;
                Counter(target, Skill(Skills.StaggeringBlow, 1) / 100f);
                duRiposteDepth--;
            }

            // Blade Dance: every attack can trigger it. Extra hits only chain at rank 3 (one level) or with Mastery (unlimited, max 3 per turn).
            int maxChain = Has(Skills.BladeDanceMastery) ? 99 : (Skills.Level(run, Skills.BladeDance) >= 3 ? 1 : 0);
            bool bdCapOk = !Has(Skills.BladeDanceMastery) || duExtraHitsThisTurn < 3;
            if (myDepth <= maxChain && bdCapOk && Alive && SkillRoll(Skill(Skills.BladeDance) + Skill(Skills.BladeDanceMastery)))
            {
                duExtraHitsThisTurn++;
                duTotalExtraHitsThisTurn++;
                int idx = duTotalExtraHitsThisTurn;
                float pct = Skill(Skills.BladeDance, 1) * (1f + Skill(Skills.WhirlingBlade) / 100f) / 100f;
                int before = duLandCount;
                duNextAttackDepth = myDepth + 1;
                Attack(target, pct, false, false, "Blade Dance strikes", preserveCadence: true);
                duNextAttackDepth = 0;
                if (duLandCount > before)
                {
                    if (Has(Skills.WhirlingBlade)) GainDuelistFocus(1, allowHeal: true);
                    OnDuelistExtraHit(target, idx);
                }
            }

            if (isCrit && Alive)
            {
                int cap = Has(Skills.EndlessBlades) ? 5 : 3;
                if (duFlurryThisTurn < cap && SkillRoll(Skill(Skills.Flurry)))
                {
                    duFlurryThisTurn++;
                    duTotalExtraHitsThisTurn++;
                    int idx = duTotalExtraHitsThisTurn;
                    float pct = Skill(Skills.Flurry, 1) * (1f + Skill(Skills.BladeStorm) / 100f) / 100f;
                    int before = duLandCount;
                    duPendingFlurry = true;
                    Attack(target, pct, false, false, "Flurry strikes", preserveCadence: true);
                    duPendingFlurry = false;
                    if (duLandCount > before)
                    {
                        if (Has(Skills.EndlessBlades)) GainDuelistFocus(1, allowHeal: true);
                        OnDuelistExtraHit(target, idx);
                    }
                }
            }

            duLastLandedCrit = isCrit;
        }

        void OnDuelistExtraHit(Enemy target, int index)
        {
            if (target == null || target.hp <= 0) target = FirstAlive();
            if (target == null) return;
            if (Has(Skills.FlowingSteel))
                duFlowStacks = Math.Min(Has(Skills.EndlessTempest) ? Skill(Skills.EndlessTempest) : Skill(Skills.FlowingSteel), duFlowStacks + 1);

            if (Has(Skills.SunderingBlades))
            {
                int shred = Skill(Skills.SunderingBlades) * (target.staggerTurns > 0 ? 2 : 1);
                target.duelistDefenseShredPct = Math.Min(Skill(Skills.SunderingBlades, 1), target.duelistDefenseShredPct + shred);
            }

            // Gathering Steel: every N extra hits grants Focus and a stacking bonus to the next main attack (max stacks = value 2).
            if (Has(Skills.GatheringSteel) && index % Skill(Skills.GatheringSteel) == 0)
            {
                GainDuelistFocus(1, allowHeal: true);
                int maxStacks = Math.Max(1, Skill(Skills.GatheringSteel, 2));
                duNextAttackDamageBonusPct = Math.Min(maxStacks * Skill(Skills.GatheringSteel, 1),
                    duNextAttackDamageBonusPct + Skill(Skills.GatheringSteel, 1));
            }

            // Blade Cyclone; Thousand-Blade Hurricane replaces its cadence (value 2) and damage values.
            if (!duResolvingCyclone && Has(Skills.BladeCyclone))
            {
                bool thousand = Has(Skills.ThousandBladeHurricane);
                int freq = thousand ? Math.Max(1, Skill(Skills.ThousandBladeHurricane, 2)) : Skill(Skills.BladeCyclone);
                if (index % freq == 0)
                {
                    duResolvingCyclone = true;
                    var others = enemies.Where(e => e != target && e.hp > 0).ToList();
                    if (others.Count > 0)
                    {
                        float pct = (thousand ? Skill(Skills.ThousandBladeHurricane) : Skill(Skills.BladeCyclone, 1)) / 100f;
                        foreach (var o in others)
                            Attack(o, pct * Area, false, false, "Blade Cyclone hits", preserveCadence: true);
                    }
                    else
                    {
                        float pct = (thousand ? Skill(Skills.ThousandBladeHurricane, 1) : Skill(Skills.BladeCyclone, 2)) / 100f;
                        Attack(target, pct, false, false, "Blade Cyclone hits", preserveCadence: true);
                    }
                    duResolvingCyclone = false;
                }
            }

            // Endless Tempest: every Nth extra hit (value 3) triggers one free Blade Dance hit.
            if (!duResolvingTempest && Has(Skills.EndlessTempest) &&
                index % Math.Max(1, Skill(Skills.EndlessTempest, 2)) == 0)
            {
                duResolvingTempest = true;
                float pct = Skill(Skills.BladeDance, 1) * (1f + Skill(Skills.WhirlingBlade) / 100f) / 100f;
                Attack(target, pct, false, false, "Endless Tempest strikes", preserveCadence: true);
                duResolvingTempest = false;
            }
        }

        bool DuelistTryParry(Enemy enemy, Strike miss)
        {
            if (!IsDuelist || duRiposteDepth > 2) return false;
            int chance = Skill(Skills.Parry) + Skill(Skills.FlawlessGuard);
            int poiseReq = Skills.Level(run, Skills.DuelistsPoise) >= 2 ? 2 : 3;
            if (duFocus >= poiseReq && Has(Skills.DuelistsPoise)) chance += Skill(Skills.DuelistsPoise);
            if (enemies.Count(e => e.hp > 0) == 1 && Has(Skills.LoneDuel)) chance += Skill(Skills.LoneDuel);
            bool cornered = Has(Skills.CorneredBeast) && hero.hp * 100 < hero.maxHp * Skill(Skills.CorneredBeast);
            if (cornered) chance += Skill(Skills.CorneredBeast, 1);
            if (!SkillRoll(chance)) return false;

            miss.popup = "parry";
            log.Add($"You parry {enemy.name}!", miss);
            duRiposteDepth++;
            duHitSerial++;

            // Focus from parries: Last Argument (low HP) grants 2; otherwise Focused Strike / Defensive Riposte grant 1.
            // Cornered Beast adds 1 more below its threshold.
            bool lastArgument = Has(Skills.LastArgument) && hero.hp * 100 < hero.maxHp * Skill(Skills.LastArgument);
            if (lastArgument) GainDuelistFocus(2, allowHeal: true);
            else if (Has(Skills.DefensiveRiposte) || Has(Skills.FocusedStrike)) GainDuelistFocus(1, allowHeal: true);
            if (cornered)
            {
                GainDuelistFocus(1, allowHeal: true);
                Heal(Math.Max(1, hero.maxHp * Skill(Skills.CorneredBeast, 3) / 100));
            }

            if (Has(Skills.DefensiveRiposte)) AddShieldPct(Skill(Skills.DefensiveRiposte));
            if (Has(Skills.FlawlessGuard)) { AddShieldPct(Skill(Skills.FlawlessGuard, 1)); duFlawlessNextPct += Skill(Skills.FlawlessGuard, 2); }
            if (Has(Skills.MirrorOfSteel)) Heal(Math.Max(1, hero.maxHp * Skill(Skills.MirrorOfSteel, 2) / 100));

            // Riposte crit comes from the riposte attack itself (DuelistCritBonus adds Riposte Mastery when countering).
            float pct = Skill(Skills.Parry, 1) / 100f;
            duLastLandedCrit = false;
            Counter(enemy, pct);
            bool firstCrit = duLastLandedCrit;

            bool anyRiposteCrit = firstCrit;
            if (Has(Skills.RiposteCascade) && enemy.hp > 0)
            {
                float secondPct = Has(Skills.MirrorOfSteel) ? Skill(Skills.MirrorOfSteel) / 100f : Skill(Skills.RiposteCascade) / 100f;
                duLastLandedCrit = false;
                Counter(enemy, secondPct);
                bool secondCrit = duLastLandedCrit;
                anyRiposteCrit |= secondCrit;

                if (anyRiposteCrit)
                {
                    GainDuelistFocus(1, allowHeal: true);
                    duNextCritChancePct = Math.Max(duNextCritChancePct, Skill(Skills.RiposteCascade, 1));
                }
                if (Has(Skills.MirrorOfSteel) && secondCrit && enemy.hp > 0)
                    Counter(enemy, Skill(Skills.MirrorOfSteel, 1) / 100f);
            }
            else if (firstCrit && Has(Skills.RiposteCascade))
            {
                GainDuelistFocus(1, allowHeal: true);
                duNextCritChancePct = Math.Max(duNextCritChancePct, Skill(Skills.RiposteCascade, 1));
            }

            duRiposteDepth--;
            return true;
        }

        int DuelistIncomingDamage(int taken)
        {
            if (!IsDuelist) return taken;
            duHitSerial++;
            duHeroHpBeforeHit = hero.hp;
            if (duLastStandDrTurns > 0 && Has(Skills.UndyingEdge))
                taken = Math.Max(1, taken * (100 - Skill(Skills.UndyingEdge)) / 100);
            if (Has(Skills.FocusedDuelist))
                taken = Math.Max(1, taken * (100 - Math.Min(6 * Skill(Skills.FocusedDuelist), duFocus * Skill(Skills.FocusedDuelist))) / 100);
            if (duHeartseekerDrArmed && Has(Skills.Heartseeker))
            {
                duHeartseekerDrArmed = false;
                taken = Math.Max(1, taken * (100 - Skill(Skills.Heartseeker, 1)) / 100);
            }
            return taken;
        }

        void DuelistAfterEnemyHit(Enemy enemy, int healthDamage)
        {
            // Duelist's Poise grants stagger/blind immunity to the hero. The engine applies stagger and blind only to
            // enemies, so there is nothing to clear here.
        }

        void DuelistOnEnemyMiss(Enemy enemy, bool blind)
        {
            if (!IsDuelist || !blind || !Has(Skills.BlindingDance)) return;
            if (!duBlindingDanceTurnGuard.Add(enemy)) return;
            GainDuelistFocus(1, allowHeal: true);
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
            int added = Math.Min(Math.Max(0, cap - duFocus), amount);
            duFocus += added;
            int overflow = amount - added;
            if (overflow > 0 && Has(Skills.PerfectClarity))
            {
                for (int i = 0; i < overflow; i++)
                    duNextCritDamagePct = Math.Min(Skill(Skills.PerfectClarity, 1) * Skill(Skills.PerfectClarity),
                        duNextCritDamagePct + Skill(Skills.PerfectClarity));
            }
            // Focused Mind: heal once per hit, no matter how much Focus the hit grants.
            if (added > 0 && allowHeal && Has(Skills.FocusedMind) && duFocusMindSerial != duHitSerial)
            {
                duFocusMindSerial = duHitSerial;
                Heal(Math.Max(1, hero.maxHp * Skill(Skills.FocusedMind) / 100));
            }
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
                GainDuelistFocus(Skill(Skills.LastStand, 1), allowHeal: true);
                duNextGuaranteedCrit = true;
                if (Has(Skills.UndyingEdge))
                {
                    duLastStandDrTurns = 2;
                    duLastStandHealTurns = 2;
                    duLastStandHealPct = Skill(Skills.UndyingEdge, 1);
                }
                if (Has(Skills.LastBreath))
                {
                    GainDuelistFocus(1, allowHeal: true);
                    foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                        Damage(e, Math.Max(1, hero.attack * Skill(Skills.LastBreath) / 100),
                            n => $"Last Breath hits {e.name} for {n}.", StrikeKind.Hit, true);
                }
                log.Add("Last Stand keeps you fighting!");
                return true;
            }

            if (Has(Skills.LastArgument) && !duLastArgumentUsed && duFocus >= 4 &&
                duHeroHpBeforeHit * 100 <= hero.maxHp * Skill(Skills.LastArgument))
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
