using System;
using System.Collections.Generic;
using System.Linq;

namespace RogueBoard
{
    enum BladeConjureSource
    {
        Normal,
        Orbit,
        Command,
        Skill
    }

    partial class Battle
    {
        bool IsBladeCharmer => Classes.OrDefault(run.classId).id == "blade_charmer";

        int bcCadenceStep;
        int bcOrbitingBlades;
        int bcCommandCounter;
        int bcEncoreCounter;
        int bcAttackCounter;
        int bcHailCounter;
        int bcTempo, bcMomentum, bcArmoryStacks, bcArcaneTempoStacks, bcGrandArmadaStacks;
        int bcCritBladesThisTurn, bcDaggerCritBladesThisTurn, bcCritCountThisBattle;
        int bcWardDrStacks, bcWardDrTurns, bcSentinelDrTurns;
        int bcGreataxeCount, bcHailTriggersThisRound, bcOverflowCountThisAction;
        int bcMirrorTriggersUsed, bcLastBladesConsumed;
        int bcEnemyTurnId, bcCurrentEnemyTurnId; bool bcInEnemyTurn;
        bool bcTempoCritBladeUsedThisTurn;
        bool bcMirrorUsed, bcFinalEncoreUsed;
        bool bcMirrorEdgeCritArmed, bcSentinelCritArmed, bcFreeCommandArmed;
        bool bcGrandArmadaCounterReducedThisTurn, bcGrandArmadaGrantedThisOverflow;
        bool bcOrbitConjuredThisRound;
        bool bcSentinelDrAppliedThisRound, bcWardDrAppliedThisRound;
        bool bcInBattleStart;
        bool bcResolvingOrbitLaunch, bcResolvingOverflow, bcResolvingNova, bcResolvingCadence;
        bool bcResolvingFinalEncore, bcResolvingEncore, bcResolvingTempest;
        bool bcResolvingDaggerHailPrimary, bcResolvingGreataxePrimary;
        bool bcPendingTitanConsume;
        float bcLastAttackMultiplier = 1f;
        float bcEncorePowerScale = 1f;
        string bcDamageSourceTag = "none";
        readonly HashSet<string> bcWardTurnConsumed = new HashSet<string>();
        readonly HashSet<string> bcWardingCadenceRewardedEnemyTurns = new HashSet<string>();
        readonly HashSet<Enemy> bcDeathHookedThisAction = new HashSet<Enemy>();
        readonly HashSet<Enemy> bcGreataxeDeathRewardedThisAction = new HashSet<Enemy>();
        readonly Dictionary<Enemy, int> bcDaggerHitsThisAttack = new Dictionary<Enemy, int>();

        int BladeCharmerMaxBlades() =>
            4 + Skill(Skills.MyriadBlades) + Skill(Skills.BladeReservoir);

        float BladeCharmerFormPowerScale =>
            (bcResolvingEncore || bcResolvingFinalEncore) ? bcEncorePowerScale : 1f;

        int BladeCharmerWeaponCritBonus(bool swing)
        {
            if (!IsBladeCharmer || !swing) return 0;
            int bonus = Skill(Skills.ArcaneEdge);
            if (bcResolvingDaggerHailPrimary && Has(Skills.SerratedVolley))
                bonus += Skill(Skills.SerratedVolley);
            return bonus;
        }

        void BeginBladeCharmerAction()
        {
            bcOverflowCountThisAction = 0;
            bcGrandArmadaGrantedThisOverflow = false;
            bcLastBladesConsumed = 0;
            bcDeathHookedThisAction.Clear();
            bcGreataxeDeathRewardedThisAction.Clear();
            bcDaggerHitsThisAttack.Clear();
        }

        void EndBladeCharmerAction()
        {
            bcOverflowCountThisAction = 0;
            bcLastBladesConsumed = 0;
            bcDeathHookedThisAction.Clear();
            bcGreataxeDeathRewardedThisAction.Clear();
            bcDaggerHitsThisAttack.Clear();
            bcResolvingDaggerHailPrimary = false;
            bcResolvingGreataxePrimary = false;
            bcDamageSourceTag = "none";
            bcLastAttackMultiplier = 1f;
            bcEncorePowerScale = 1f;
        }

        bool BladeCharmerForcedCrit(bool swing, ref float power, ref string note)
        {
            if (!IsBladeCharmer || bcResolvingOrbitLaunch) return false;
            bool forced = false;
            if (bcMirrorEdgeCritArmed)
            {
                bcMirrorEdgeCritArmed = false;
                power *= 1f + Skill(Skills.MirrorEdge) / 100f;
                note += " (Mirror Edge crit)";
                forced = true;
            }
            if (bcSentinelCritArmed)
            {
                bcSentinelCritArmed = false;
                power *= 1f + Skill(Skills.MirrorSentinel, 1) / 100f;
                note += " (Mirror Sentinel crit)";
                forced = true;
            }
            return forced;
        }

        void BladeCharmerStartBattle()
        {
            bcCadenceStep = 0;
            bcOrbitingBlades = 0;
            bcCommandCounter = 0;
            bcEncoreCounter = 0;
            bcAttackCounter = 0;
            bcHailCounter = 0;
            bcTempo = 0;
            bcMomentum = 0;
            bcArmoryStacks = 0;
            bcArcaneTempoStacks = 0;
            bcGrandArmadaStacks = 0;
            bcCritBladesThisTurn = 0;
            bcDaggerCritBladesThisTurn = 0;
            bcCritCountThisBattle = 0;
            bcWardDrStacks = 0;
            bcWardDrTurns = 0;
            bcSentinelDrTurns = 0;
            bcGreataxeCount = 0;
            bcHailTriggersThisRound = 0;
            bcOverflowCountThisAction = 0;
            bcMirrorTriggersUsed = 0;
            bcLastBladesConsumed = 0;
            bcEnemyTurnId = 0;
            bcCurrentEnemyTurnId = 0;
            bcInEnemyTurn = false;
            bcTempoCritBladeUsedThisTurn = false;
            bcMirrorUsed = false;
            bcFinalEncoreUsed = false;
            bcMirrorEdgeCritArmed = false;
            bcSentinelCritArmed = false;
            bcFreeCommandArmed = false;
            bcGrandArmadaCounterReducedThisTurn = false;
            bcGrandArmadaGrantedThisOverflow = false;
            bcOrbitConjuredThisRound = false;
            bcSentinelDrAppliedThisRound = false;
            bcWardDrAppliedThisRound = false;
            bcInBattleStart = false;
            bcResolvingOrbitLaunch = false;
            bcResolvingOverflow = false;
            bcResolvingNova = false;
            bcResolvingCadence = false;
            bcResolvingFinalEncore = false;
            bcResolvingEncore = false;
            bcResolvingTempest = false;
            bcResolvingDaggerHailPrimary = false;
            bcResolvingGreataxePrimary = false;
            bcPendingTitanConsume = false;
            bcDamageSourceTag = "none";
            bcLastAttackMultiplier = 1f;
            bcEncorePowerScale = 1f;
            bcWardTurnConsumed.Clear();
            bcWardingCadenceRewardedEnemyTurns.Clear();
            bcDeathHookedThisAction.Clear();
            bcGreataxeDeathRewardedThisAction.Clear();
            bcDaggerHitsThisAttack.Clear();

            foreach (var e in enemies)
            {
                e.bcRuneTurns = 0;
                e.bcKnifeRuneTurns = 0;
                e.bcOrbitDefenseShredPct = 0;
            }

            if (!IsBladeCharmer) return;

            int startBlades = 0;
            if (Has(Skills.WhirlingBlades)) startBlades += 1 + Skill(Skills.Everblade);
            if (Has(Skills.GrandArmory)) startBlades += Skill(Skills.GrandArmory);
            if (Has(Skills.BladeReservoir)) startBlades += Skill(Skills.BladeReservoir);
            if (Has(Skills.ArmoryAscendant)) startBlades += 2;
            if (Has(Skills.ArcaneGrandmaster)) startBlades += 1;

            bcInBattleStart = true;
            for (int i = 0; i < startBlades; i++)
                ConjureBlade(isStartOfBattle: true);
            bcInBattleStart = false;
        }

        void BladeCharmerEndBattle() => BladeCharmerStartBattle();

        void BladeCharmerRoundStart()
        {
            if (!IsBladeCharmer) return;
            bcCritBladesThisTurn = 0;
            bcDaggerCritBladesThisTurn = 0;
            bcTempoCritBladeUsedThisTurn = false;
            bcHailTriggersThisRound = 0;
            bcGrandArmadaCounterReducedThisTurn = false;
            bcOrbitConjuredThisRound = false;
            bcResolvingDaggerHailPrimary = false;
            bcResolvingGreataxePrimary = false;
            bcWardTurnConsumed.Clear();
            bcDeathHookedThisAction.Clear();
            bcGreataxeDeathRewardedThisAction.Clear();

            if (Has(Skills.BladeBulwark) && bcOrbitingBlades >= 4)
                AddShieldPct(Skill(Skills.BladeBulwark));
        }

        void BladeCharmerBeforeAttack(Enemy target, bool firstAttack, bool swing, bool preserveCadence, ref float power, ref float bonus)
        {
            if (!IsBladeCharmer) return;
            if (!swing) return;

            bcPendingTitanConsume = false;
            bcLastBladesConsumed = 0;

            if (bcCadenceStep == 1)
            {
                int basePct = Has(Skills.ConjureGreataxe) ? Skill(Skills.ConjureGreataxe) : 140;
                bool scaled = bcResolvingEncore || bcResolvingFinalEncore;
                power = scaled ? (basePct / 100f) * power : (basePct / 100f);

                if (!bcResolvingEncore && !bcResolvingFinalEncore && Has(Skills.ExecutionersArc) && target.hp * 2 < target.maxHp)
                    bonus += Skill(Skills.ExecutionersArc) / 100f;

                if (!bcResolvingEncore && !bcResolvingFinalEncore && Has(Skills.GreataxeTyrant))
                {
                    int perBlade = Has(Skills.Worldsplitter) ? Skill(Skills.Worldsplitter) : Skill(Skills.GreataxeTyrant);
                    int cap = Skill(Skills.GreataxeTyrant, 1);
                    bonus += Math.Min(cap, bcOrbitingBlades * perBlade) / 100f;
                }

                if (!bcResolvingEncore && !bcResolvingFinalEncore && Has(Skills.CadenceMastery) && bcTempo > 0)
                    bonus += bcTempo * Skill(Skills.CadenceMastery, 1) / 100f;

                if (!bcResolvingEncore && !bcResolvingFinalEncore && Has(Skills.TitansSwing) && bcOrbitingBlades > 0)
                {
                    int maxConsume = Has(Skills.TitansRequiem) ? Skill(Skills.TitansRequiem)
                        : (Has(Skills.TitansBargain) ? Skill(Skills.TitansBargain) : 1);
                    int consume = Math.Min(bcOrbitingBlades, maxConsume);
                    bcLastBladesConsumed = consume;
                    bcPendingTitanConsume = true;

                    int perBlade = Has(Skills.TitansRequiem) ? Skill(Skills.TitansRequiem, 1)
                        : (Has(Skills.TitansBargain) ? Skill(Skills.TitansBargain, 1) : Skill(Skills.TitansSwing));
                    bonus += consume * perBlade / 100f;
                }

                if (!bcResolvingEncore && Has(Skills.CleavingArc) &&
                    !enemies.Any(e => e != target && e.hp > 0))
                    bonus += Skill(Skills.CleavingArc) / 100f;
            }
            else
            {
                power = (bcResolvingEncore || bcResolvingFinalEncore) ? 0.35f * power : 0.35f;
            }
        }

        void BladeCharmerOnMissedSwing(Enemy target)
        {
            bcPendingTitanConsume = false;
            bcLastBladesConsumed = 0;

            AdvanceBladeCharmerCounters();
            if (bcCadenceStep == 1) bcTempo = 0;
            if (!bcResolvingEncore && !bcResolvingFinalEncore)
                bcCadenceStep = 1 - bcCadenceStep;
        }

        void AdvanceBladeCharmerCounters()
        {
            bcAttackCounter++;
            bcCommandCounter++;
            bcEncoreCounter++;
            bcHailCounter++;
        }

        int BladeCharmerAdjustDefense(Enemy target, int defense, bool swing, bool isCrit, bool isOrbit = false, bool isLaunch = false)
        {
            if (!IsBladeCharmer) return defense;
            if (swing && bcCadenceStep == 1 && Has(Skills.ConjureGreataxe))
                defense = defense * (100 - Skill(Skills.ConjureGreataxe, 1)) / 100;
            if (swing && bcCadenceStep == 1 && !bcResolvingEncore && !bcResolvingFinalEncore &&
                Has(Skills.Worldsplitter) &&
                (bcGreataxeCount + 1) % Skill(Skills.Worldsplitter, 1) == 0)
                return 0;
            if (isCrit && Has(Skills.ResonantEdge))
                defense = defense * (100 - Skill(Skills.ResonantEdge, 1)) / 100;
            if (isOrbit && Has(Skills.RazorOrbit))
                defense = defense * (100 - Skill(Skills.RazorOrbit, 1)) / 100;
            if (target.bcOrbitDefenseShredPct > 0)
                defense = defense * (100 - target.bcOrbitDefenseShredPct) / 100;
            return defense;
        }

        float BladeCharmerAttackMultiplier(Enemy target, bool swing, bool isCrit, bool includeRune = false, bool includeKnifeRune = false)
        {
            if (!IsBladeCharmer) return 1f;
            float mult = 1f
                + bcArmoryStacks * (Has(Skills.ArmoryAscendant) ? Skill(Skills.ArmoryAscendant) : 0) / 100f
                + bcMomentum * Skill(Skills.MomentumSwing, 1) / 100f
                + bcArcaneTempoStacks * Skill(Skills.ArcaneTempo) / 100f
                + bcGrandArmadaStacks * Skill(Skills.GrandArmada, 2) / 100f;

            if (includeRune && target != null && target.bcRuneTurns > 0 && Has(Skills.RunicEdge))
                mult += Skill(Skills.RunicEdge) / 100f;
            if (includeKnifeRune && target != null && target.bcKnifeRuneTurns > 0 && Has(Skills.RuneOfTheKnife))
                mult += Skill(Skills.RuneOfTheKnife) / 100f;

            if (isCrit && Has(Skills.ResonantEdge))
                mult += Skill(Skills.ResonantEdge) / 100f;
            if (isCrit && Has(Skills.ArcaneGrandmaster))
                mult += Skill(Skills.ArcaneGrandmaster) / 100f;
            return mult;
        }

        static int DecrementCounterMinZero(int counter, int amount) => Math.Max(0, counter - amount);

        void BladeCharmerAfterLandedAttack(Enemy target, bool swing, bool preserveCadence, bool isCrit, int hit, int hpBefore)
        {
            if (!IsBladeCharmer) return;

            if (Has(Skills.RunicEdge) && !bcResolvingFinalEncore && target.hp > 0)
                target.bcRuneTurns = 2;

            if (isCrit && !log.countering && !bcResolvingFinalEncore)
            {
                bcCritCountThisBattle++;
                if (target.bcRuneTurns > 0) target.bcRuneTurns = 2;

                if (Has(Skills.ArcaneEdge) && bcCritBladesThisTurn == 0)
                {
                    int bladesToConjure = Has(Skills.BladeEcho) ? 2 : 1;
                    bcCritBladesThisTurn = bladesToConjure;
                    for (int i = 0; i < bladesToConjure; i++)
                        ConjureBlade(false);
                }

                if (Has(Skills.ArcaneTempo) && !bcTempoCritBladeUsedThisTurn)
                {
                    bcTempoCritBladeUsedThisTurn = true;
                    ConjureBlade(false);
                }

                if (Has(Skills.ArcaneTempo))
                {
                    bcArcaneTempoStacks = Math.Min(Skill(Skills.ArcaneTempo, 1), bcArcaneTempoStacks + 1);
                    bcCommandCounter = DecrementCounterMinZero(bcCommandCounter, 1);
                }

                if (Has(Skills.ArcaneGrandmaster) && bcCritCountThisBattle % Skill(Skills.ArcaneGrandmaster, 1) == 0)
                {
                    bcCommandCounter = DecrementCounterMinZero(bcCommandCounter, 1);
                    bcEncoreCounter = DecrementCounterMinZero(bcEncoreCounter, 1);
                    bcHailCounter = DecrementCounterMinZero(bcHailCounter, 1);
                }
            }

            if (!swing) return;

            if (!bcResolvingFinalEncore) AdvanceBladeCharmerCounters();

            if (bcCadenceStep == 0)
            {
                ResolveDaggerHailExtras(target, hit, isCrit);
                if (Has(Skills.CadenceMastery) && !bcResolvingEncore && !bcResolvingFinalEncore)
                    bcTempo = Math.Min(Skill(Skills.CadenceMastery), bcTempo + 1);
            }
            else
            {
                if (!bcResolvingEncore && !bcResolvingFinalEncore)
                    bcGreataxeCount++;
                ResolveGreataxeExtras(target, hit, isCrit);
                if (!bcResolvingFinalEncore) bcTempo = 0;
            }

            if (!preserveCadence && !bcResolvingEncore && !bcResolvingFinalEncore)
                bcCadenceStep = 1 - bcCadenceStep;
        }

        void ResolveDaggerHailExtras(Enemy primaryTarget, int primaryHit, bool primaryCrit)
        {
            bcDaggerHitsThisAttack.Clear();
            bcDaggerHitsThisAttack[primaryTarget] = 1;

            float formScale = BladeCharmerFormPowerScale;
            if (primaryCrit) TryDaggerCritConjure();
            TryRicochet(primaryTarget, hero.attack * 0.35f * formScale, inheritRune: true);

            int extraDaggers = 2 + Skill(Skills.DaggerFan);
            Enemy prevTarget = primaryTarget;

            for (int i = 0; i < extraDaggers && Alive; i++)
            {
                var otherLiving = enemies.Where(e => e.hp > 0 && e != primaryTarget).ToList();
                Enemy dTarget = otherLiving.Count > 0 ? otherLiving[i % otherLiving.Count] : FirstAlive();
                if (dTarget == null) break;

                int priorHitsOnTarget = bcDaggerHitsThisAttack.TryGetValue(dTarget, out int hCount) ? hCount : 0;
                bcDaggerHitsThisAttack[dTarget] = priorHitsOnTarget + 1;

                float dPower = 0.35f * formScale;
                if (Has(Skills.TempestOfDaggers) && (dTarget == prevTarget || priorHitsOnTarget >= 1))
                    dPower *= 1f + Skill(Skills.TempestOfDaggers) / 100f;
                else if (dTarget == prevTarget && Has(Skills.DaggerStorm))
                    dPower *= 1f + Skill(Skills.DaggerStorm) / 100f;

                if (dTarget.bcRuneTurns > 0 && Has(Skills.RunicEdge))
                    dPower *= 1f + Skill(Skills.RunicEdge) / 100f;
                if (dTarget.bcKnifeRuneTurns > 0 && Has(Skills.RuneOfTheKnife))
                    dPower *= 1f + Skill(Skills.RuneOfTheKnife) / 100f;

                bool dCrit = Chance(Math.Min(100, CritChance(dTarget) + Skill(Skills.SerratedVolley)));
                if (dCrit) dPower *= CritPower(dTarget);

                int dDef = BladeCharmerAdjustDefense(dTarget, dTarget.defense, false, dCrit);

                float mult = BladeCharmerAttackMultiplier(dTarget, false, dCrit, includeRune: false);
                int dDmg = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - dDef) * dPower * mult));

                string prevTag = bcDamageSourceTag;
                bcDamageSourceTag = bcResolvingTempest ? "tempest_dagger" : "dagger_hail";
                Damage(dTarget, dDmg, n => $"Dagger Hail hits {dTarget.name} for {n}.", StrikeKind.Hit, crit: dCrit, blade: BladeVisual.Knife);
                bcDamageSourceTag = prevTag;

                if (dCrit) TryDaggerCritConjure();
                TryRicochet(dTarget, hero.attack * 0.35f * formScale, inheritRune: true);
                prevTarget = dTarget;
            }

            if (!bcResolvingEncore && Has(Skills.Hailstorm))
            {
                foreach (var other in enemies.Where(e => e != primaryTarget && e.hp > 0).ToList())
                {
                    for (int h = 0; h < Skill(Skills.Hailstorm) && other.hp > 0 && Alive; h++)
                    {
                        Enemy hTarget = other;
                        int priorHits = bcDaggerHitsThisAttack.TryGetValue(hTarget, out int hc) ? hc : 0;
                        bcDaggerHitsThisAttack[hTarget] = priorHits + 1;

                        float hPower = 0.35f * formScale;
                        if (hTarget.bcRuneTurns > 0 && Has(Skills.RunicEdge))
                            hPower *= 1f + Skill(Skills.RunicEdge) / 100f;
                        float hMult = 1f;
                        if (hTarget.bcKnifeRuneTurns > 0 && Has(Skills.RuneOfTheKnife))
                            hMult *= 1f + Skill(Skills.RuneOfTheKnife) / 100f;
                        if (Has(Skills.TempestOfDaggers) && (hTarget == prevTarget || priorHits >= 1))
                            hMult *= 1f + Skill(Skills.TempestOfDaggers) / 100f;
                        else if (hTarget == prevTarget && Has(Skills.DaggerStorm))
                            hMult *= 1f + Skill(Skills.DaggerStorm) / 100f;

                        bool hCrit = Chance(Math.Min(100, CritChance(hTarget) + Skill(Skills.SerratedVolley)));
                        if (hCrit) hPower *= CritPower(hTarget);
                        int hDef = BladeCharmerAdjustDefense(hTarget, hTarget.defense, false, hCrit);
                        hMult *= BladeCharmerAttackMultiplier(hTarget, false, hCrit, includeRune: false);
                        int hDmg = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - hDef) * hPower * hMult));

                        string prevTag = bcDamageSourceTag;
                        bcDamageSourceTag = bcResolvingTempest ? "tempest_dagger" : "dagger_hail";
                        Damage(hTarget, hDmg, n => $"Hailstorm hits {hTarget.name} for {n}.", StrikeKind.Hit, true, crit: hCrit, blade: BladeVisual.Knife);
                        bcDamageSourceTag = prevTag;
                        if (hCrit) TryDaggerCritConjure();
                    }
                }
            }
        }

        void ApplyGreataxeKillRewards(Enemy killed)
        {
            if (killed == null || killed.hp > 0 || !bcGreataxeDeathRewardedThisAction.Add(killed)) return;

            if (Has(Skills.ExecutionersArc)) ConjureBlade(false);
            if (Has(Skills.MomentumSwing))
            {
                bcMomentum = Math.Min(Skill(Skills.MomentumSwing), bcMomentum + 1);
                ConjureBlade(false);
            }
            if (Has(Skills.BladeForge) && !Has(Skills.TitansBargain))
            {
                ConjureBlade(false);
                ConjureBlade(false);
            }
        }

        void ResolveGreataxeExtras(Enemy target, int hit, bool isCrit)
        {
            if (bcPendingTitanConsume && bcLastBladesConsumed > 0)
            {
                bcPendingTitanConsume = false;
                ConsumeBlades(bcLastBladesConsumed, fromTitanSwing: true);
            }

            if (!bcResolvingEncore)
            {
                if (Has(Skills.CleavingArc))
                {
                    var others = enemies.Where(e => e != target && e.hp > 0).ToList();
                    foreach (var o in others)
                    {
                        if (o.hp <= 0) continue;
                        Damage(o, Math.Max(1, (int)Math.Round(hit * 0.5f * Area)),
                            n => $"Cleaving Arc hits {o.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Greataxe);
                        if (o.hp <= 0) ApplyGreataxeKillRewards(o);
                    }
                }

                if (Has(Skills.Worldsplitter) && !bcResolvingFinalEncore &&
                    bcGreataxeCount % Skill(Skills.Worldsplitter, 1) == 0)
                {
                    foreach (var o in enemies.Where(e => e != target && e.hp > 0).ToList())
                    {
                        if (o.hp <= 0) continue;
                        Damage(o, Math.Max(1, (int)Math.Round(hit * Skill(Skills.Worldsplitter, 2) / 100f * Area)),
                            n => $"Worldsplitter hits {o.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Greataxe);
                        if (o.hp <= 0) ApplyGreataxeKillRewards(o);
                    }
                }

                if (Has(Skills.Earthshaker) && bcLastBladesConsumed > 0)
                {
                    foreach (var o in enemies.Where(e => e != target && e.hp > 0).ToList())
                    {
                        if (o.hp <= 0) continue;
                        Damage(o, Math.Max(1, (int)Math.Round(hit * Skill(Skills.Earthshaker) / 100f * Area)),
                            n => $"Earthshaker hits {o.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Greataxe);
                        if (o.hp <= 0) ApplyGreataxeKillRewards(o);
                    }
                }
            }

            if (isCrit && Has(Skills.GreataxeTyrant) && bcOrbitingBlades > 0)
            {
                ConsumeBlades(1, fromTitanSwing: false);
                float aoePct = Skill(Skills.GreataxeTyrant, 2) / 100f;
                float formScale = BladeCharmerFormPowerScale;
                foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                {
                    float mult = BladeCharmerAttackMultiplier(e, false, false, includeRune: true);
                    Damage(e, Math.Max(1, (int)Math.Round(hero.attack * aoePct * formScale * mult * Area)),
                        n => $"Greataxe Tyrant shatters a blade onto {e.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Greataxe);
                    if (e.hp <= 0) ApplyGreataxeKillRewards(e);
                }
            }

            if (Has(Skills.CadenceMastery) && bcTempo >= 2)
            {
                float aoePct = Skill(Skills.CadenceMastery, 2) / 100f;
                float unmultipliedBase = hit / Math.Max(0.01f, bcLastAttackMultiplier);
                foreach (var e in enemies.Where(x => x != target && x.hp > 0).ToList())
                {
                    float mult = BladeCharmerAttackMultiplier(e, false, false);
                    Damage(e, Math.Max(1, (int)Math.Round(unmultipliedBase * aoePct * mult * Area)),
                        n => $"Cadence Mastery strikes {e.name} for {n}.", StrikeKind.Hit, true);
                    if (e.hp <= 0) ApplyGreataxeKillRewards(e);
                }
            }

            if (target.hp <= 0 && !bcResolvingEncore)
            {
                ApplyGreataxeKillRewards(target);
                if (bcLastBladesConsumed > 0)
                {
                    bool requiemTriggered = Has(Skills.TitansRequiem) && bcLastBladesConsumed >= 3;
                    if (requiemTriggered)
                    {
                        float reqPct = Skill(Skills.TitansRequiem, 2) / 100f;
                        foreach (var e in enemies.Where(x => x != target && x.hp > 0).ToList())
                        {
                            Damage(e, Math.Max(1, (int)Math.Round(hit * reqPct * Area)),
                                n => $"Titan's Requiem strikes {e.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Greataxe);
                            if (e.hp <= 0) ApplyGreataxeKillRewards(e);
                        }
                        ConjureBlade(false);
                        ConjureBlade(false);
                    }
                    else if (Has(Skills.TitansBargain))
                    {
                        int reward = bcLastBladesConsumed + 1;
                        for (int i = 0; i < reward; i++) ConjureBlade(false);
                    }
                    else if (Has(Skills.TitansSwing) && !Has(Skills.BladeForge))
                    {
                        ConjureBlade(false);
                    }
                }
            }
        }

        void TryDaggerCritConjure()
        {
            if (!Has(Skills.SerratedVolley) && !Has(Skills.DaggerStorm)) return;
            int cap = Has(Skills.TempestOfDaggers) ? Skill(Skills.TempestOfDaggers, 1)
                : (Has(Skills.DaggerStorm) ? Skill(Skills.DaggerStorm, 1) : 1);
            if (bcDaggerCritBladesThisTurn < cap)
            {
                bcDaggerCritBladesThisTurn++;
                ConjureBlade(false);
            }
        }

        void TryRicochet(Enemy hitEnemy, float sourceAttackPower, bool inheritRune)
        {
            if (!Has(Skills.Ricochet)) return;
            var other = enemies.FirstOrDefault(e => e != hitEnemy && e.hp > 0);
            if (other == null) return;

            bool rCrit = Chance(Math.Min(100, CritChance(other) + Skill(Skills.SerratedVolley)));
            int rDef = BladeCharmerAdjustDefense(other, other.defense, false, rCrit);
            float rMult = BladeCharmerAttackMultiplier(other, false, rCrit, includeRune: inheritRune);
            if (inheritRune && other.bcKnifeRuneTurns > 0 && Has(Skills.RuneOfTheKnife))
                rMult *= 1f + Skill(Skills.RuneOfTheKnife) / 100f;
            float rRaw = Math.Max(0f, sourceAttackPower * (Skill(Skills.Ricochet) / 100f) - rDef);
            int dmg = Math.Max(1, (int)Math.Round(rRaw * rMult * (rCrit ? CritPower(other) : 1f)));
            Damage(other, dmg, n => $"Ricochet hits {other.name} for {n}.", StrikeKind.Hit, true, crit: rCrit, blade: BladeVisual.Knife);
        }

        void BladeCharmerOnEnemyDeath(Enemy dead)
        {
            if (!IsBladeCharmer || !bcDeathHookedThisAction.Add(dead)) return;

            if (bcDamageSourceTag == "dagger_hail" && Has(Skills.TempestOfDaggers) && !bcResolvingTempest)
            {
                bcResolvingTempest = true;
                ConjureBlade(false);
                ConjureBlade(false);
                string prevTag = bcDamageSourceTag;
                bcDamageSourceTag = "tempest_dagger";
                for (int i = 0; i < 2 && Alive; i++)
                {
                    Enemy tTarget = enemies.FirstOrDefault(e => e != dead && e.hp > 0);
                    if (tTarget == null) break;

                    bool tCrit = Chance(Math.Min(100, CritChance(tTarget) + Skill(Skills.SerratedVolley)));
                    int tDef = BladeCharmerAdjustDefense(tTarget, tTarget.defense, false, tCrit);
                    float tMult = BladeCharmerAttackMultiplier(tTarget, false, tCrit, includeRune: false);
                    if (tTarget.bcKnifeRuneTurns > 0 && Has(Skills.RuneOfTheKnife))
                        tMult *= 1f + Skill(Skills.RuneOfTheKnife) / 100f;
                    float tRaw = Math.Max(0f, hero.attack * 0.35f * BladeCharmerFormPowerScale - tDef);
                    int tDmg = Math.Max(1, (int)Math.Round(tRaw * tMult * (tCrit ? CritPower(tTarget) : 1f)));
                    Damage(tTarget, tDmg, n => $"Tempest dagger strikes {tTarget.name} for {n}.",
                        StrikeKind.Hit, true, crit: tCrit, blade: BladeVisual.Knife);
                }
                bcDamageSourceTag = prevTag;
                bcResolvingTempest = false;
            }
            if (Has(Skills.Supernova) && bcResolvingNova)
            {
                ConjureBlade(false);
                ConjureBlade(false);
            }
        }

        bool TryConsumePreActionUnbreakableMirror(Enemy target)
        {
            if (!IsBladeCharmer || !bcFreeCommandArmed) return false;
            bcFreeCommandArmed = false;
            int basePct = Has(Skills.BladeCommand) ? Skill(Skills.BladeCommand, 1) : 50;
            float powerMult = Skill(Skills.UnbreakableMirror) / 100f;
            LaunchOrbitingBlades(powerMult, basePct);
            return true;
        }

        void BladeCharmerAfterHeroSwing()
        {
            if (!IsBladeCharmer || !Alive) return;

            if (Has(Skills.BladeCommand) && bcCommandCounter >= Skill(Skills.BladeCommand) && bcOrbitingBlades > 0)
            {
                bcCommandCounter = 0;
                LaunchOrbitingBlades(1f);
            }

            int maxHailPerRound = Has(Skills.RainingSteel) ? 2 : 1;
            int fanaticFreq = Has(Skills.KnifeApocalypse) ? Skill(Skills.KnifeApocalypse) : Skill(Skills.KnifeFanatic);
            bool knifeFanaticDue = Has(Skills.KnifeFanatic) && fanaticFreq > 0 && bcHailCounter % fanaticFreq == 0;

            if (knifeFanaticDue || (bcHailTriggersThisRound < maxHailPerRound && SkillRoll(Skill(Skills.HailOfKnives))))
            {
                if (!knifeFanaticDue) bcHailTriggersThisRound++;
                var alive = enemies.Where(x => x.hp > 0).ToList();
                int hits = alive.Count;
                float knifeBonusPct = Skill(Skills.KnifeFanatic, 1) + Skill(Skills.KnifeApocalypse, 1);
                float kPct = Skill(Skills.HailOfKnives, 1) * (1f + knifeBonusPct / 100f) / 100f;
                int kDefIgnore = Skill(Skills.PiercingKnives, 1) + (Has(Skills.KnifeApocalypse) ? 100 : 0);

                foreach (var e in alive)
                {
                    if (e.hp <= 0) continue;
                    if (Has(Skills.RuneOfTheKnife)) e.bcKnifeRuneTurns = 2;
                    int def = BladeCharmerAdjustDefense(e, e.defense, false, false);
                    def = def * Math.Max(0, 100 - kDefIgnore) / 100;
                    float mult = BladeCharmerAttackMultiplier(e, false, false, includeRune: true);
                    if (Has(Skills.PiercingKnives))
                        mult *= 1f + Skill(Skills.PiercingKnives) / 100f;
                    int dmg = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - def) * kPct * mult));
                    Damage(e, dmg, n => $"Hail of Knives hits {e.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Knife);

                    if (Has(Skills.KnifeApocalypse) && e.hp > 0 && e.hp * 100 < e.maxHp * 35)
                    {
                        int repeatDmg = Math.Max(1, (int)Math.Round(dmg * 0.5f));
                        Damage(e, repeatDmg, n => $"Knife Apocalypse repeats on {e.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Knife);
                    }
                }

                if (hits >= 3 && Has(Skills.KnifeFanatic)) { ConjureBlade(false); ConjureBlade(false); }
                else if (hits >= 2) ConjureBlade(false);
                if (Has(Skills.RainingSteel) && hits == 1) ConjureBlade(false);
            }

            if (Has(Skills.Encore) && bcEncoreCounter >= Skill(Skills.Encore))
            {
                bcEncoreCounter = 0;
                int prevForm = 1 - bcCadenceStep;
                int savedStep = bcCadenceStep;
                bcCadenceStep = prevForm;
                bcResolvingEncore = true;
                float prevEncoreScale = bcEncorePowerScale;
                bcEncorePowerScale = Skill(Skills.Encore, 1) / 100f;
                Attack(FirstAlive(), bcEncorePowerScale, false, true, "Encore repeats", preserveCadence: true);
                bcEncorePowerScale = prevEncoreScale;
                bcResolvingEncore = false;
                bcCadenceStep = savedStep;
            }
        }

        void LaunchOrbitingBlades(float powerMult, int basePctOverride = 0)
        {
            if (bcResolvingOrbitLaunch || bcOrbitingBlades <= 0) return;
            bcResolvingOrbitLaunch = true;
            int count = bcOrbitingBlades;
            int launchPct = basePctOverride > 0 ? basePctOverride : Skill(Skills.BladeCommand, 1);
            float basePct = launchPct * (1f + Skill(Skills.FocusedBarrage) / 100f + Skill(Skills.BladeNova, 1) / 100f) / 100f * powerMult;
            int defIgnore = Skill(Skills.FocusedBarrage, 1);
            int returned = 0;

            for (int i = 0; i < count && Alive; i++)
            {
                var target = FirstAlive();
                if (target == null) break;
                float bladePct = basePct;
                if (target.bcKnifeRuneTurns > 0 && Has(Skills.RuneOfTheKnife)) bladePct *= 1f + Skill(Skills.RuneOfTheKnife) / 100f;

                bool crit = Chance(CritChance(target));
                if (crit) bladePct *= CritPower(target);

                int def = BladeCharmerAdjustDefense(target, target.defense, false, crit, isLaunch: true);
                def = def * Math.Max(0, 100 - defIgnore) / 100;
                float mult = BladeCharmerAttackMultiplier(target, false, crit, includeRune: true);
                int dmg = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - def) * bladePct * mult));
                Damage(target, dmg, n => $"Blade Command launches at {target.name} for {n}.", StrikeKind.Hit, crit: crit, blade: BladeVisual.Sword);

                if (Has(Skills.ShatterRhythm) && Chance(Skill(Skills.ShatterRhythm)))
                    returned++;
            }

            int shattered = Math.Max(0, count - returned);
            bcOrbitingBlades = Math.Min(BladeCharmerMaxBlades(), returned);
            if (shattered > 0) OnBladesShattered(shattered);
            if (Has(Skills.VolleyReturn)) ConjureBlade(false);
            bcResolvingOrbitLaunch = false;
        }

        void ConjureBlade(bool isStartOfBattle = false, BladeConjureSource source = BladeConjureSource.Normal)
        {
            int cap = BladeCharmerMaxBlades();
            if (bcOrbitingBlades < cap)
            {
                bcOrbitingBlades++;
                if (Has(Skills.ArmoryAscendant))
                    bcArmoryStacks = Math.Min(Skill(Skills.ArmoryAscendant, 1), bcArmoryStacks + 1);
                return;
            }

            if (source == BladeConjureSource.Orbit) return;
            if (bcResolvingOverflow || !Has(Skills.GrandArmory)) return;
            bcResolvingOverflow = true;

            if (!isStartOfBattle && !bcInBattleStart)
                bcOverflowCountThisAction++;

            int launches = Has(Skills.GrandConductor) && bcOverflowCountThisAction >= 2 ? 2 : 1;
            float pct = Skill(Skills.GrandArmory, 1) / 100f;
            if (Has(Skills.MyriadBlades))
                pct *= 1f + Skill(Skills.MyriadBlades, 1) / 100f;
            if (Has(Skills.GrandConductor))
                pct *= 1f + Skill(Skills.GrandConductor) / 100f;
            if (Has(Skills.GrandArmada))
                pct *= 1f + Skill(Skills.GrandArmada) / 100f;

            bcGrandArmadaGrantedThisOverflow = false;
            string prevTag = bcDamageSourceTag;
            bcDamageSourceTag = "overflow";
            for (int l = 0; l < launches && Alive; l++)
            {
                var primary = FirstAlive();
                if (primary == null) break;
                int def = BladeCharmerAdjustDefense(primary, primary.defense, false, false, isLaunch: true);
                float mult = BladeCharmerAttackMultiplier(primary, false, false, includeRune: false);
                int dmg = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - def) * pct * mult));
                Damage(primary, dmg, n => $"Overflow blade launches at {primary.name} for {n}.", StrikeKind.Hit, blade: BladeVisual.Sword);

                var others = enemies.Where(e => e != primary && e.hp > 0).ToList();
                if (Has(Skills.GrandConductor) && others.Count > 0)
                {
                    float kPct = Skill(Skills.GrandConductor, 1) / 100f;
                    foreach (var o in others)
                    {
                        if (o.hp <= 0) continue;
                        Damage(o, Math.Max(1, (int)Math.Round(dmg * kPct * Area)),
                            n => $"Grand Conductor knife hits {o.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Knife);
                    }
                }
                if (Has(Skills.MasterConductor))
                {
                    foreach (var o in enemies.Where(e => e != primary && e.hp > 0).ToList())
                        Damage(o, Math.Max(1, (int)Math.Round(dmg * 0.4f * Area)),
                            n => $"Master Conductor hits {o.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Sword);
                }

                if (Has(Skills.GrandArmada) && !bcGrandArmadaGrantedThisOverflow)
                {
                    bcGrandArmadaStacks = Math.Min(Skill(Skills.GrandArmada, 1), bcGrandArmadaStacks + 1);
                    if (!bcGrandArmadaCounterReducedThisTurn)
                    {
                        bcGrandArmadaCounterReducedThisTurn = true;
                        bcCommandCounter = DecrementCounterMinZero(bcCommandCounter, 1);
                    }
                    bcGrandArmadaGrantedThisOverflow = true;
                }
            }
            bcDamageSourceTag = prevTag;
            bcResolvingOverflow = false;
        }

        void ConsumeBlades(int amount, bool fromTitanSwing)
        {
            int consumed = Math.Min(bcOrbitingBlades, amount);
            if (consumed <= 0) return;
            bcOrbitingBlades -= consumed;
            OnBladesShattered(consumed);
        }

        void OnBladesShattered(int count)
        {
            if (count <= 0) return;
            if (Has(Skills.ShatterGuard))
                AddShieldPct(Skill(Skills.ShatterGuard) * count);

            if (Has(Skills.WardingCadence))
            {
                string turnKey = bcInEnemyTurn
                    ? $"r{round}_turn_{bcCurrentEnemyTurnId}"
                    : $"r{round}_action";
                if (bcWardingCadenceRewardedEnemyTurns.Add(turnKey))
                {
                    AddShieldPct(Skill(Skills.WardingCadence, 2));
                    bcWardDrStacks = Math.Min(Skill(Skills.WardingCadence, 4), bcWardDrStacks + 1);
                    bcWardDrTurns = 2;
                    bcWardDrAppliedThisRound = true;
                }
            }

            if (Has(Skills.BladeNova) && !bcResolvingNova)
            {
                bcResolvingNova = true;
                float pct = (Has(Skills.Supernova) ? Skill(Skills.Supernova) : Skill(Skills.BladeNova)) / 100f;
                for (int b = 0; b < count && Alive; b++)
                {
                    if (Has(Skills.Supernova)) AddShieldPct(Skill(Skills.Supernova, 1));
                    foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                    {
                        float mult = BladeCharmerAttackMultiplier(e, false, false, includeRune: false);
                        Damage(e, Math.Max(1, (int)Math.Round(hero.attack * pct * mult * Area)),
                            n => $"Blade Nova hits {e.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Sword);
                    }
                }
                bcResolvingNova = false;
            }
        }

        int BladeCharmerIncomingDamage(Enemy attacker, int taken)
        {
            if (!IsBladeCharmer) return taken;

            if (bcOrbitingBlades > 0 && Has(Skills.BladeWard))
                taken = Math.Max(1, taken * (100 - Skill(Skills.BladeWard, 1)) / 100);
            if (bcWardDrTurns > 0 && bcWardDrStacks > 0)
                taken = Math.Max(1, taken * (100 - bcWardDrStacks * Skill(Skills.WardingCadence, 3)) / 100);
            if (bcSentinelDrTurns > 0)
                taken = Math.Max(1, taken * (100 - Skill(Skills.MirrorSentinel)) / 100);

            int chance = Has(Skills.WardingCadence) ? Skill(Skills.WardingCadence) : Skill(Skills.BladeWard);
            if (bcOrbitingBlades > 0 && Chance(chance))
            {
                int red = Has(Skills.WardingCadence) ? Skill(Skills.WardingCadence, 1) : (Has(Skills.GuardingOrbit) ? Skill(Skills.GuardingOrbit) : 50);
                taken = Math.Max(1, taken * (100 - red) / 100);
                ConsumeBlades(1, fromTitanSwing: false);
                if (Has(Skills.GuardingOrbit) && attacker != null && attacker.hp > 0)
                {
                    float gPct = Skill(Skills.GuardingOrbit, 1) / 100f;
                    if (Has(Skills.RazorOrbit)) gPct *= 1f + Skill(Skills.RazorOrbit) / 100f;
                    bool gCrit = Chance(CritChance(attacker));
                    if (gCrit) gPct *= CritPower(attacker);
                    int gDef = BladeCharmerAdjustDefense(attacker, attacker.defense, false, gCrit, isOrbit: true);
                    float gMult = BladeCharmerAttackMultiplier(attacker, false, gCrit, includeRune: true);
                    int gDmg = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - gDef) * gPct * gMult));
                    Damage(attacker, gDmg, n => $"Guarding Orbit strikes {attacker.name} for {n}.", StrikeKind.Hit, crit: gCrit, blade: BladeVisual.Sword);
                }
            }
            return taken;
        }

        void BladeCharmerEndRound()
        {
            if (!IsBladeCharmer) return;
            if (bcWardDrTurns > 0 && !bcWardDrAppliedThisRound)
            {
                bcWardDrTurns--;
                if (bcWardDrTurns == 0) bcWardDrStacks = 0;
            }
            if (bcSentinelDrTurns > 0 && !bcSentinelDrAppliedThisRound)
                bcSentinelDrTurns--;
            bcSentinelDrAppliedThisRound = false;
            bcWardDrAppliedThisRound = false;
            bcWardingCadenceRewardedEnemyTurns.Clear();

            if (!Has(Skills.WhirlingBlades) || bcOrbitingBlades <= 0) return;

            int waveBlades = bcOrbitingBlades;
            int baseStrikes = Has(Skills.BladeConstellation) ? 3 : (Has(Skills.OrbitEngine) ? 2 : 1);
            bool ascendantExtra = Has(Skills.ArmoryAscendant) && bcArmoryStacks >= Skill(Skills.ArmoryAscendant, 1);
            int totalStrikes = baseStrikes + (ascendantExtra ? 1 : 0);
            float basePct = Skill(Skills.WhirlingBlades) * (1f + Skill(Skills.RazorOrbit) / 100f) / 100f;

            for (int s = 0; s < totalStrikes && Alive; s++)
            {
                float mult = s == 0 ? 1f
                    : (s == 1 ? (Has(Skills.OrbitEngine) ? Skill(Skills.OrbitEngine) / 100f : 0.4f)
                    : (s == 2 ? (Has(Skills.BladeConstellation) ? Skill(Skills.BladeConstellation) / 100f : 0.4f) : 0.4f));

                for (int b = 0; b < waveBlades && Alive; b++)
                {
                    var target = FirstAlive();
                    if (target == null) break;
                    float strikeMult = mult;

                    bool crit = Has(Skills.BladeConstellation) && bcOrbitingBlades >= 4 && Chance(CritChance(target));
                    if (crit) strikeMult *= CritPower(target);

                    int def = BladeCharmerAdjustDefense(target, target.defense, false, crit, isOrbit: true);
                    float aMult = BladeCharmerAttackMultiplier(target, false, crit, includeRune: true);
                    int dmg = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - def) * basePct * strikeMult * aMult));
                    Damage(target, dmg, n => $"Orbiting blade hits {target.name} for {n}.", StrikeKind.Hit, crit: crit, blade: BladeVisual.Sword);

                    if (Has(Skills.SpinningEdge) && target.hp > 0)
                        target.bcOrbitDefenseShredPct = Math.Min(Skill(Skills.SpinningEdge, 1), target.bcOrbitDefenseShredPct + Skill(Skills.SpinningEdge));

                    if (!bcOrbitConjuredThisRound)
                    {
                        int cChance = Has(Skills.BladeConstellation) ? Skill(Skills.BladeConstellation, 1) : Skill(Skills.OrbitEngine, 1);
                        if (Chance(cChance))
                        {
                            bcOrbitConjuredThisRound = true;
                            ConjureBlade(false, BladeConjureSource.Orbit);
                        }
                    }
                }
            }
        }

        bool BladeCharmerCheckLethal()
        {
            if (!IsBladeCharmer || hero.hp > 0 || bcResolvingFinalEncore) return false;

            if (Has(Skills.MirrorWard) && !bcMirrorUsed && bcOrbitingBlades > 0)
            {
                bcMirrorUsed = true;
                int shattered = bcOrbitingBlades;
                bcOrbitingBlades = 0;
                hero.hp = 1;
                AddShieldPct(Skill(Skills.MirrorWard) * shattered);
                OnBladesShattered(shattered);

                if (Has(Skills.ShatteredReprise))
                {
                    float aoePct = Skill(Skills.ShatteredReprise) * shattered / 100f;
                    foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                    {
                        float mult = BladeCharmerAttackMultiplier(e, false, false, includeRune: false);
                        Damage(e, Math.Max(1, (int)Math.Round(hero.attack * aoePct * mult * Area)),
                            n => $"Shattered Reprise hits {e.name} for {n}.", StrikeKind.Hit, true, blade: BladeVisual.Sword);
                    }
                    for (int i = 0; i < Skill(Skills.ShatteredReprise, 1); i++) ConjureBlade(false);
                }

                ConjureBlade(false);
                if (Has(Skills.MirrorEdge)) bcMirrorEdgeCritArmed = true;
                log.Add("Mirror Ward saves you at 1 HP!");
                return true;
            }

            int maxSentinel = Has(Skills.UnbreakableMirror) ? 2 : 1;
            if (Has(Skills.MirrorSentinel) && bcMirrorTriggersUsed < maxSentinel && bcOrbitingBlades == 0)
            {
                bcMirrorTriggersUsed++;
                hero.hp = 1;
                bcSentinelDrTurns = Has(Skills.UnbreakableMirror) ? 3 : 2;
                bcSentinelDrAppliedThisRound = true;
                bcSentinelCritArmed = true;
                if (Has(Skills.MirrorEdge)) bcMirrorEdgeCritArmed = true;
                int addBlades = Has(Skills.UnbreakableMirror) ? 3 : 2;
                for (int i = 0; i < addBlades; i++) ConjureBlade(false);
                if (Has(Skills.UnbreakableMirror)) bcFreeCommandArmed = true;
                log.Add("Mirror Sentinel saves you at 1 HP!");
                return true;
            }

            if (Has(Skills.FinalEncore) && !bcFinalEncoreUsed)
            {
                bcFinalEncoreUsed = true;
                bool prevFinal = bcResolvingFinalEncore;
                bool prevEncore = bcResolvingEncore;
                bool prevCadence = bcResolvingCadence;
                bcResolvingFinalEncore = true;
                bcResolvingEncore = false;
                bcResolvingCadence = false;
                hero.hp = 1;
                for (int i = 0; i < 4; i++) ConjureBlade(false);

                float pct = Skill(Skills.FinalEncore) / 100f;
                float prevEncoreScale = bcEncorePowerScale;
                bcEncorePowerScale = pct;
                int savedStep = bcCadenceStep;

                bcCadenceStep = 0;
                string prevTag = bcDamageSourceTag;
                bcDamageSourceTag = "dagger_hail";
                Attack(FirstAlive(), pct, false, true, "Final Encore Dagger Hail", preserveCadence: true);
                bcDamageSourceTag = prevTag;
                bcCadenceStep = 1;
                Attack(FirstAlive(), pct, false, true, "Final Encore Greataxe", preserveCadence: true);

                bcEncorePowerScale = prevEncoreScale;
                bcResolvingEncore = prevEncore;
                bcResolvingCadence = prevCadence;
                bcCadenceStep = savedStep;
                bcResolvingFinalEncore = prevFinal;
                log.Add("Final Encore saves you at 1 HP!");
                return true;
            }

            return false;
        }
    }
}