using System;
using System.Linq;
using System.Collections.Generic;

namespace RogueBoard
{
    // Tier 2/3 Spellweaver mechanics. All mutable state belongs to this battle.
    partial class Battle
    {
        int swAttackCount, swSkillTriggers, swHarmony;
        int swRitualRound, swMeteorRound, swFamiliarRound, swTimeSlipRound, swLastBossFreezeRound = -1000;
        int swSingularityRound, swDischargeStacks, swTimeStopAttacks, swAetherShield, swEchoBonus, swExtraAttacks, swRuneDepth, swShatterDepth, swMultiFireballDepth;
        bool swFocused, swSimulacrumUsed, swAttunementUsed, swBloodUsed, swAetherUsed;
        bool swAbsoluteShield, swTimeStopUsed, swPhoenixUsed, swSingularityPending;
        bool swSpellRepeat, swNoHealthDamage = true, swFamiliarNextFireball = true, swFrostNovaHarmonyEligible;
        bool swMultiFireballAttuned, swMultiFireballBloodFirst, swMultiFireballBloodPaid;
        string swMimicTrait = "";
        int swMimicFirstRepeatRound = -1;
        readonly HashSet<Enemy> swControlled = new HashSet<Enemy>();

        bool IsSpellweaver => Classes.OrDefault(run.classId).id == "spellweaver";
        int Sw(string id, int rank = 0) => Skill(id, rank);
        void SwLog(string message) => log.Add(message);

        void SpellweaverStartBattle()
        {
            if (!IsSpellweaver) return;
            if (Has(Skills.Mimicry))
            {
                var strongest = enemies.OrderByDescending(e => e.maxHp).ThenByDescending(e => e.attack).FirstOrDefault();
                if (strongest != null) swMimicTrait = strongest.boss ? "boss" : strongest.hits > 1 ? "multi" : strongest.regen > 0 ? "regen" : strongest.pierce > 0 ? "pierce" : "default";
                SwLog("Mimicry copies " + swMimicTrait + ".");
                if (swMimicTrait == "boss") GainStacks(Sw(Skills.Mimicry, 1));
            }
        }

        void SwPayBloodOfTheArcane()
        {
            hero.hp = Math.Max(1, hero.hp - hero.maxHp * Sw(Skills.BloodOfTheArcane) / 100);
            GainStacks(Sw(Skills.BloodOfTheArcane, 1));
        }

        void SpellweaverOnHeal(int attempted, int restored)
        {
            if (!IsSpellweaver || !Has(Skills.Aetherflow)) return;
            if (!swAetherUsed)
            { swAetherUsed = true; GainStacks(Sw(Skills.Aetherflow)); }
            int excess = Math.Max(0, attempted - restored);
            int cap = hero.maxHp * Sw(Skills.Aetherflow, 2) / 100;
            int add = Math.Min(Math.Max(0, cap - swAetherShield), excess * Sw(Skills.Aetherflow, 1) / 100);
            if (add > 0) { swAetherShield += add; AddShieldAmount(add); }
        }

        void SpellweaverOnStacksChanged()
        {
            if (!Has(Skills.ArcaneSingularity) || !Has(Skills.Buildup) || round <= 0 || swSingularityPending) return;
            int every = Math.Max(1, Sw(Skills.ArcaneSingularity));
            if (round % every != 0 || swSingularityRound == round) return;
            int cap = Sw(Skills.Buildup, 1) + (Has(Skills.ManaFont) ? Sw(Skills.ManaFont) : 0);
            if (stacks >= cap) { swSingularityRound = round; swSingularityPending = true; swDischargeStacks = stacks; }
        }

        void SpellweaverRoundStart()
        {
            if (!IsSpellweaver) return;
            swSimulacrumUsed = swAttunementUsed = swBloodUsed = swAetherUsed = swAbsoluteShield = false;
            swSkillTriggers = 0; swEchoBonus = 0;
            swFocused = round > 1 && swNoHealthDamage;
            swNoHealthDamage = true;
            if (Has(Skills.TimeStop) && !swTimeStopUsed && hero.hp * 100 < hero.maxHp * Sw(Skills.TimeStop))
            {
                swTimeStopUsed = true; swTimeStopAttacks = Sw(Skills.TimeStop, 1);
                foreach (var e in enemies.Where(e => e.hp > 0)) e.swSkipAction = true;
                SwLog("Time Stop freezes the battlefield!");
            }
            if (Has(Skills.ManaFont)) GainStacks(2);
            if (Has(Skills.TimeSlip))
            {
                int every = Math.Max(1, Sw(Skills.TimeSlip));
                if (++swTimeSlipRound >= every) { swTimeSlipRound = 0; GainStacks(Sw(Skills.TimeSlip, 1)); swExtraAttacks++; }
            }
            if (Has(Skills.ArcaneRitual) && ++swRitualRound >= Math.Max(1, Sw(Skills.ArcaneRitual)))
            {
                swRitualRound = 0;
                if (Has(Skills.Fireball)) SwCastFireball(FirstAlive(), Sw(Skills.ArcaneRitual, 1) / 100f, "Arcane Ritual", false);
                if (Alive && Has(Skills.ChainLightning)) SwCastChainLightning(Sw(Skills.ArcaneRitual, 1) / 100f, "Arcane Ritual", false);
            }
            if (Has(Skills.MeteorFall) && ++swMeteorRound >= Math.Max(1, Sw(Skills.MeteorFall)))
            {
                swMeteorRound = 0;
                if (Has(Skills.Fireball))
                    SwCastFireballAll(Sw(Skills.MeteorFall, 2) / 100f, "Meteor Fall");
                else foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                { Damage(e, Math.Max(1, hero.attack * Sw(Skills.MeteorFall, 1) / 100), n => $"Meteor burns {e.name} for {n}.", StrikeKind.Hit, true); e.burnTurns = 2; }
            }
            if (Has(Skills.FrostboundHeart) && !enemies.Any(e => e.hp > 0 && e.frozen > 0))
            {
                var fastest = enemies.Where(e => e.hp > 0).OrderByDescending(e => e.speed).FirstOrDefault();
                if (fastest != null && CanStop(fastest) &&
                    (!fastest.boss || round - swLastBossFreezeRound >= Math.Max(1, Sw(Skills.FrostboundHeart))))
                { if (fastest.boss) swLastBossFreezeRound = round; ApplyControl(fastest, 1, "Frostbound Heart"); }
            }
            if (swMimicTrait == "regen") Heal(hero.maxHp * Sw(Skills.Mimicry, 3) / 100);
        }

        void SpellweaverRoundEnd()
        {
            if (!IsSpellweaver) return;
            swAetherShield = 0;
            if (Has(Skills.LivingSpellbook) && enemies.Any(e => e.hp > 0) && ++swFamiliarRound >= Math.Max(1, Sw(Skills.LivingSpellbook)))
            {
                swFamiliarRound = 0;
                if (Has(Skills.Fireball) && Has(Skills.ChainLightning))
                {
                    if (swFamiliarNextFireball) SwCastFireball(FirstAlive(), Sw(Skills.LivingSpellbook, 1) / 100f, "Living Spellbook", false);
                    else SwCastChainLightning(Sw(Skills.LivingSpellbook, 1) / 100f, "Living Spellbook", false);
                    swFamiliarNextFireball = !swFamiliarNextFireball;
                }
                else if (Has(Skills.Fireball)) SwCastFireball(FirstAlive(), Sw(Skills.LivingSpellbook, 1) / 100f, "Living Spellbook", false);
                else if (Has(Skills.ChainLightning)) SwCastChainLightning(Sw(Skills.LivingSpellbook, 1) / 100f, "Living Spellbook", false);
            }
            foreach (var e in enemies)
            {
                if (e.chilledTurns > 0) e.chilledTurns--;
                if (e.shockedTurns > 0) e.shockedTurns--;
                if (e.manaBurnTurns > 0) e.manaBurnTurns--;
                if (e.hypothermiaTurns > 0) e.hypothermiaTurns--;
                if (e.explosiveRuneTurns > 0 && --e.explosiveRuneTurns == 0) DetonateRune(e);
            }
        }


        void SpellweaverEndBattle()
        {
            if (!IsSpellweaver) return;
            swControlled.Clear(); swHarmony = swAttackCount = swSkillTriggers = 0;
            swPhoenixUsed = swTimeStopUsed = swSingularityPending = false;
            swMimicTrait = ""; swTimeStopAttacks = 0;
        }

        void SpellweaverExtraAttack()
        {
            if (!IsSpellweaver || swExtraAttacks <= 0 || !Alive) return;
            swExtraAttacks--;
            Attack(FirstAlive(), 1f, false, true, "Time Slip attack hits");
            if (Alive) SecondHit();
        }

        void SpellweaverAfterLandedAttack(Enemy target, int dealt, bool overcharged)
        {
            if (!IsSpellweaver || dealt <= 0) return;
            swAttackCount++;
            if (Has(Skills.Icicle) && swAttackCount % Math.Max(1, Sw(Skills.Icicle)) == 0)
                SwSpellLikeHit(target, Sw(Skills.Icicle, 1) / 100f, "Icicle", true);
            if (Has(Skills.Spellbreak) && target.hp > 0 && swAttackCount % Math.Max(1, Sw(Skills.Spellbreak)) == 0 && CanStop(target))
            { target.silenced = true; SwLog(target.name + " is silenced."); }
            if (Has(Skills.PrismaticInfusion) && target.hp > 0 && swAttackCount % Math.Max(1, Sw(Skills.PrismaticInfusion)) == 0)
            {
                int mark = rng.Next(3);
                if (mark == 0) ApplyBurn(target, Sw(Skills.PrismaticInfusion, 1));
                else if (mark == 1) ApplyChill(target, Sw(Skills.PrismaticInfusion, 1));
                else ApplyShock(target, Sw(Skills.PrismaticInfusion, 1));
            }
            if (overcharged && target.hp > 0 && Has(Skills.ManaBurn)) target.manaBurnTurns = Sw(Skills.ManaBurn);
            if (Has(Skills.TimeStop) && swTimeStopAttacks > 0) swTimeStopAttacks--;
            if (Has(Skills.ArcaneSingularity) && swSingularityPending && swDischargeStacks > 0)
            { DischargeSingularity(); }
        }

        float SpellweaverIncomingDamageMultiplier(Enemy target, StrikeKind kind)
        {
            float m = 1f;
            if (!IsSpellweaver) return m;
            if (target.burnTurns > 0 && Has(Skills.Conflagration)) m += Sw(Skills.Conflagration) / 100f;
            if (target.frozen > 0 && Has(Skills.FrostboundHeart)) m += Sw(Skills.FrostboundHeart, 1) / 100f;
            if (target.frozen > 0 || swControlled.Contains(target))
            { if (Has(Skills.EventHorizon)) m += Sw(Skills.EventHorizon) / 100f; }
            m += swEchoBonus / 100f;
            if (swMimicTrait == "boss" && target.boss) m += Sw(Skills.Mimicry) / 100f;
            return m;
        }

        int SpellweaverMimicCritBonus() => IsSpellweaver && swMimicTrait == "default" ? Sw(Skills.Mimicry, 5) : 0;

        float SpellweaverAttackMultiplier()
        {
            if (!IsSpellweaver) return 1f;
            float bonus = swFocused ? Sw(Skills.FocusedCasting) : 0;
            if (swTimeStopAttacks > 0) bonus += Sw(Skills.TimeStop, 2);
            return 1f + bonus / 100f;
        }

        float SpellweaverSpellMultiplier(Enemy target, bool frost = false)
        {
            if (!IsSpellweaver) return 1f;
            float bonus = swFocused ? Sw(Skills.FocusedCasting) : 0;
            if (target.manaBurnTurns > 0) bonus += Sw(Skills.ManaBurn, 1);
            if (target.shockedTurns > 0 || (target.silenced && Has(Skills.Spellbreak))) bonus += Has(Skills.Spellbreak) ? Sw(Skills.Spellbreak, 1) : (Skills.Level(run, Skills.PrismaticInfusion) > 1 || Skills.Level(run, Skills.ElementalAttunement) > 1 ? 15 : 10);
            if (frost && target.chilledTurns > 0) bonus += Has(Skills.GlacialAegis) ? Sw(Skills.GlacialAegis, 1) : (Skills.Level(run, Skills.Icicle) > 1 || Skills.Level(run, Skills.PrismaticInfusion) > 1 || Skills.Level(run, Skills.ElementalAttunement) > 1 ? 15 : 10);
            if (swHarmony > 0) bonus += swHarmony * Sw(Skills.ElementalHarmony, 2);
            return 1f + bonus / 100f;
        }

        int SpellweaverChilledDamageReduction()
        {
            if (Has(Skills.GlacialAegis)) return Skill(Skills.GlacialAegis);
            return Skills.Level(run, Skills.Icicle) > 1 || Skills.Level(run, Skills.PrismaticInfusion) > 1 || Skills.Level(run, Skills.ElementalAttunement) > 1 ? 30 : 20;
        }

        float SpellweaverBurnMultiplier() => IsSpellweaver && Has(Skills.Cinderstorm) ? 1f + Sw(Skills.Cinderstorm, 2) / 100f : 1f;

        void SpellweaverOnShieldAbsorbed(Enemy attacker, int absorbed)
        {
            if (!IsSpellweaver || absorbed <= 0) return;
            if (Has(Skills.ReactiveWard)) { GainStacks(1); SwSpellLikeHit(attacker, Sw(Skills.ReactiveWard) / 100f, "Reactive Ward", false); }
            if (Has(Skills.GlacialAegis)) ApplyChill(attacker, Skills.Level(run, Skills.GlacialAegis) + 1);
        }

        void SpellweaverOnEnemyDeath(Enemy dead)
        {
            if (!IsSpellweaver) return;
            if (dead.burnTurns > 0 && Has(Skills.Conflagration))
                foreach (var e in enemies.Where(e => e != dead && e.hp > 0).ToList())
                { Damage(e, dead.maxHp * Sw(Skills.Conflagration, 1) / 100, n => $"Conflagration explodes on {e.name} for {n}.", StrikeKind.Hit, true); ApplyBurn(e, 1); }
            if (dead.explosiveRuneTurns > 0 && swRuneDepth == 0) DetonateRune(dead);
            if (swShatterDepth == 0 && swControlled.Remove(dead) && Has(Skills.AbsoluteZero))
                ShatterOthers(dead, hero.attack * Sw(Skills.AbsoluteZero, 1) / 100, "Absolute Zero");
            if (swShatterDepth == 0 && dead.frozen > 0 && Has(Skills.FrostboundHeart))
                ShatterOthers(dead, dead.maxHp * Sw(Skills.FrostboundHeart, 2) / 100, "Frostbound Heart");
        }

        void ShatterOthers(Enemy dead, int amount, string source)
        {
            swShatterDepth++;
            try
            {
                foreach (var e in enemies.Where(e => e != dead && e.hp > 0).ToList())
                    Damage(e, amount, n => source + " shatters " + e.name + " for " + n + ".", StrikeKind.Hit, true);
            }
            finally { swShatterDepth--; }
        }

        bool SpellweaverEnemySkip(Enemy enemy)
        { if (!IsSpellweaver || !enemy.swSkipAction) return false; enemy.swSkipAction = false; SwLog(enemy.name + " loses its turn to Time Stop."); return true; }

        void SpellweaverOnControlEnd(Enemy enemy)
        {
            if (!IsSpellweaver || !swControlled.Remove(enemy)) return;
            if (Has(Skills.Hypothermia)) enemy.hypothermiaTurns = 2;
            if (Has(Skills.EventHorizon) && enemy.hp > 0)
            { Damage(enemy, hero.attack * Sw(Skills.EventHorizon, 1) / 100, n => $"Event Horizon hits {enemy.name} for {n}.", StrikeKind.Hit); GainStacks(Sw(Skills.EventHorizon, 2)); }
        }

        bool SpellweaverPhoenixRebirth()
        {
            if (!IsSpellweaver || !Has(Skills.PhoenixRebirth) || swPhoenixUsed) return false;
            swPhoenixUsed = true;
            hero.hp = Math.Max(1, hero.maxHp * Sw(Skills.PhoenixRebirth) / 100);
            poisoned = bleeding = false;
            GainStacks(Sw(Skills.PhoenixRebirth, 1));
            SwLog("Phoenix Rebirth restores you from lethal damage!");
            if (Has(Skills.Fireball))
                SwCastFireballAll(Sw(Skills.PhoenixRebirth, 2) / 100f, "Phoenix Rebirth");
            else foreach (var e in enemies.Where(e => e.hp > 0).ToList())
                Damage(e, hero.attack * Sw(Skills.PhoenixRebirth, 3) / 100, n => $"Phoenix flame hits {e.name} for {n}.", StrikeKind.Hit, true);
            return true;
        }

        void ApplyControl(Enemy e, int turns, string source)
        {
            if (!CanStop(e)) return;
            if (Has(Skills.AbsoluteZero)) turns++;
            e.frozen = Math.Max(e.frozen, turns);
            swControlled.Add(e);
            if (Has(Skills.AbsoluteZero) && !swAbsoluteShield)
            { swAbsoluteShield = true; AddShield(Sw(Skills.AbsoluteZero)); }
            SwLog(source + " freezes " + e.name + ".");
        }

        void SpellweaverRegisterPush(Enemy enemy)
        {
            if (!IsSpellweaver) return;
            swControlled.Add(enemy);
            if (!Has(Skills.AbsoluteZero)) return;
            enemy.swControlSilenceTurns = Math.Max(enemy.swControlSilenceTurns, 1);
            if (!swAbsoluteShield)
            { swAbsoluteShield = true; AddShield(Sw(Skills.AbsoluteZero)); }
        }

        void ApplyBurn(Enemy e, int turns) { e.burnTurns = Math.Max(e.burnTurns, turns); }
        void ApplyChill(Enemy e, int turns) { e.chilledTurns = Math.Max(e.chilledTurns, turns); }
        void ApplyShock(Enemy e, int turns) { e.shockedTurns = Math.Max(e.shockedTurns, turns); }

        void DetonateRune(Enemy target)
        {
            if (target.runeDetonating) return;
            target.runeDetonating = true; target.explosiveRuneTurns = 0; swRuneDepth++;
            try
            {
                foreach (var e in enemies.Where(e => e != target && e.hp > 0).ToList())
                { Damage(e, hero.attack * Sw(Skills.ExplosiveRune) / 100, n => $"Explosive Rune hits {e.name} for {n}.", StrikeKind.Hit, true); ApplyBurn(e, Sw(Skills.ExplosiveRune, 1)); }
            }
            finally { swRuneDepth--; target.runeDetonating = false; }
        }

        void SwSpellLikeHit(Enemy target, float power, string source, bool frost)
        {
            if (target == null || target.hp <= 0) return;
            bool isIcicle = source == "Icicle";
            bool attune = isIcicle && Has(Skills.ElementalAttunement) && !swAttunementUsed;
            if (attune) swAttunementUsed = true;
            if (isIcicle)
            {
                bool landed = SpellHit(target, power * (attune ? 1f + Sw(Skills.ElementalAttunement) / 100f : 1f),
                    n => source + " hits " + target.name + " for " + n + ".", out int icicleDamage, true);
                if (landed)
                {
                    if (frost) ApplyChill(target, 2);
                    if (attune) ApplyChill(target, 2);
                }
            }
            else
            {
                int amount = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - target.defense) * power));
                Damage(target, amount, n => source + " hits " + target.name + " for " + n + ".", StrikeKind.Hit);
            }
        }

        void SwOnFrostNovaCast()
        {
            swFrostNovaHarmonyEligible = Has(Skills.ElementalHarmony) && HarmonyCondition() && !swSpellRepeat;
            bool attune = Has(Skills.ElementalAttunement) && !swAttunementUsed;
            if (attune) { swAttunementUsed = true; foreach (var e in enemies.Where(e => e.hp > 0)) ApplyChill(e, 2); }
            if (Has(Skills.BloodOfTheArcane) && !swBloodUsed)
            { swBloodUsed = true; SwPayBloodOfTheArcane(); }
            if (Has(Skills.Simulacrum) && !swSimulacrumUsed)
            {
                swSimulacrumUsed = true;
                foreach (var e in enemies.Where(e => e.hp > 0 && CanStop(e))) ApplyControl(e, Math.Max(1, Sw(Skills.FrostNova, 1) * Sw(Skills.Simulacrum) / 100), "Simulacrum");
            }
            if (swMimicTrait == "multi" && swMimicFirstRepeatRound != round)
            {
                swMimicFirstRepeatRound = round;
                foreach (var e in enemies.Where(e => e.hp > 0 && CanStop(e))) ApplyControl(e, Math.Max(1, Sw(Skills.FrostNova, 1) * Sw(Skills.Mimicry, 2) / 100), "Mimicry");
            }
        }

        void SwAfterFrostNova()
        {
            if (!swFrostNovaHarmonyEligible || swSpellRepeat) return;
            swFrostNovaHarmonyEligible = false;
            swHarmony = Math.Min(Sw(Skills.ElementalHarmony, 1), swHarmony + 1);
            swSpellRepeat = true;
            foreach (var e in enemies.Where(e => e.hp > 0 && CanStop(e)))
                ApplyControl(e, Math.Max(1, (int)Math.Round(Sw(Skills.FrostNova, 1) * Sw(Skills.ElementalHarmony) / 100f)), "Elemental Harmony");
            swSpellRepeat = false;
        }

        void SwCastFireballAll(float multiplier, string source)
        {
            var targets = enemies.Where(e => e.hp > 0).ToList();
            if (targets.Count == 0) return;
            bool harmonyActive = Has(Skills.ElementalHarmony) && HarmonyCondition() && !swSpellRepeat;
            bool mimicRepeat = swMimicTrait == "multi" && swMimicFirstRepeatRound != round && !swSpellRepeat;
            bool attuned = Has(Skills.ElementalAttunement) && !swAttunementUsed;
            if (attuned) swAttunementUsed = true;
            bool bloodFirst = Has(Skills.BloodOfTheArcane) && !swBloodUsed;
            if (bloodFirst) swBloodUsed = true;
            swMultiFireballDepth++;
            swMultiFireballAttuned = attuned;
            swMultiFireballBloodFirst = bloodFirst;
            swMultiFireballBloodPaid = false;
            try
            {
                foreach (var target in targets)
                    if (target.hp > 0) SwCastFireball(target, multiplier, source, false);
            }
            finally { swMultiFireballDepth--; }
            if (harmonyActive && !swSpellRepeat)
            {
                swHarmony = Math.Min(Sw(Skills.ElementalHarmony, 1), swHarmony + 1);
                swSpellRepeat = true;
                SwCastFireballAll(multiplier * Sw(Skills.ElementalHarmony) / 100f, "Elemental Harmony");
                swSpellRepeat = false;
            }
            if (mimicRepeat && !swSpellRepeat)
            {
                swMimicFirstRepeatRound = round;
                swSpellRepeat = true;
                SwCastFireballAll(multiplier * Sw(Skills.Mimicry, 2) / 100f, "Mimicry");
                swSpellRepeat = false;
            }
        }

        void SwCastFireball(Enemy target, float multiplier, string source, bool multi)
        {
            if (target == null || target.hp <= 0) return;
            bool multiCast = swMultiFireballDepth > 0;
            bool harmonyActive = !multiCast && Has(Skills.ElementalHarmony) && HarmonyCondition() && !swSpellRepeat;
            bool bloodFirst = multiCast ? swMultiFireballBloodFirst && !swMultiFireballBloodPaid : Has(Skills.BloodOfTheArcane) && !swBloodUsed;
            if (!multiCast && bloodFirst) swBloodUsed = true;
            bool attune = multiCast ? swMultiFireballAttuned : Has(Skills.ElementalAttunement) && !swAttunementUsed;
            if (!multiCast && attune) swAttunementUsed = true;
            float bonus = attune ? Sw(Skills.ElementalAttunement) : 0;
            float power = (Has(Skills.FlameMastery) ? Sw(Skills.FlameMastery) : Sw(Skills.Fireball, 1)) / 100f * multiplier * (1 + bonus / 100f);
            bool hadRune = target.explosiveRuneTurns > 0;
            bool landed = SpellHit(target, power, n => source + " Fireball hits " + target.name + " for " + n + ".", out int fireballDamage);
            if (landed)
            {
                if (bloodFirst) { SwPayBloodOfTheArcane(); if (multiCast) swMultiFireballBloodPaid = true; }
                bool wasBurning = target.burnTurns > 0;
                if (Has(Skills.ExplosiveRune))
                {
                    if (target.hp > 0) target.explosiveRuneTurns = 2;
                    else if (!hadRune) { target.explosiveRuneTurns = 2; DetonateRune(target); }
                }
                if (Has(Skills.Flashpoint) && wasBurning)
                {
                    int remainingTurns = target.burnTurns;
                    target.burnTurns = 0;
                    int burn = (int)Math.Round(Math.Max(1, target.maxHp * 5 / 100) * remainingTurns * SpellweaverBurnMultiplier());
                    if (burn > 0) Damage(target, burn, n => "Flashpoint consumes Burn on " + target.name + " for " + n + ".", StrikeKind.Hit);
                    if (target.hp > 0)
                    {
                        int attackPart = SpellAmount(target, Sw(Skills.Flashpoint) / 100f * SpellweaverSpellMultiplier(target));
                        Damage(target, attackPart, n => "Flashpoint detonates " + target.name + " for " + n + ".", StrikeKind.Hit);
                    }
                    if (target.hp <= 0)
                    {
                        int spread = Sw(Skills.Flashpoint, 1);
                        foreach (var other in enemies.Where(e => e != target && e.hp > 0).Take(spread)) ApplyBurn(other, 2);
                    }
                }
                else
                {
                    if (Has(Skills.Inferno)) ApplyBurn(target, 2);
                    if (attune) ApplyBurn(target, 2);
                }
                if (Has(Skills.Cinderstorm))
                    foreach (var e in enemies.Where(e => e != target && e.hp > 0).ToList())
                    { Damage(e, Math.Max(1, fireballDamage * Sw(Skills.Cinderstorm) / 100), n => "Cinderstorm burns " + e.name + " for " + n + ".", StrikeKind.Hit, true); ApplyBurn(e, Sw(Skills.Cinderstorm, 1)); }
            }
            if (!multiCast && multi && Has(Skills.Simulacrum) && !swSimulacrumUsed && !swSpellRepeat)
            { swSimulacrumUsed = true; swSpellRepeat = true; SwCastFireball(target, Sw(Skills.Simulacrum) / 100f, "Simulacrum", false); swSpellRepeat = false; }
            if (harmonyActive && !swSpellRepeat)
            { swHarmony = Math.Min(Sw(Skills.ElementalHarmony, 1), swHarmony + 1); swSpellRepeat = true; SwCastFireball(target, Sw(Skills.ElementalHarmony) / 100f, "Elemental Harmony", false); swSpellRepeat = false; }
            if (!multiCast && swMimicTrait == "multi" && swMimicFirstRepeatRound != round && !swSpellRepeat)
            { swMimicFirstRepeatRound = round; swSpellRepeat = true; SwCastFireball(target, Sw(Skills.Mimicry, 2) / 100f, "Mimicry", false); swSpellRepeat = false; }
        }

        readonly HashSet<Enemy> swLightningTargets = new HashSet<Enemy>();
        bool swAttuneLightning;
        void SwCastChainLightning(float multiplier, string source, bool allowRepeats)
        {
            if (!Alive) return;
            bool harmonyActive = Has(Skills.ElementalHarmony) && HarmonyCondition() && !swSpellRepeat;
            bool firstSpell = Has(Skills.ElementalAttunement) && !swAttunementUsed;
            if (firstSpell) swAttunementUsed = true;
            bool bloodFirst = Has(Skills.BloodOfTheArcane) && !swBloodUsed;
            if (bloodFirst) swBloodUsed = true;

            bool surge = Has(Skills.ElementalSurge) && stacks >= Skill(Skills.ElementalSurge);
            float power = Skill(Skills.ChainLightning, 1) / 100f * multiplier * (firstSpell ? 1f + Sw(Skills.ElementalAttunement) / 100f : 1f);
            if (surge) power *= 1f + Skill(Skills.ElementalSurge, 1) / 100f;
            float bounce = power * (1f + Skill(Skills.Prismatic) / 100f);

            swAttuneLightning = firstSpell;
            swLightningTargets.Clear();
            var first = FirstAlive();
            bool struck = LightningHitsAll(power);
            if (struck && first.hp > 0 && CanStop(first) && Proc(Skill(Skills.Electrocute)))
            {
                first.silenced = true;
                log.Add($"{first.name} is stunned.");
            }
            if (surge) LightningHitsAll(bounce);
            int struckCount = swLightningTargets.Count;
            if (bloodFirst && struckCount > 0) SwPayBloodOfTheArcane();
            if (Has(Skills.LightningStorm) && Alive)
            {
                var living = enemies.Where(e => e.hp > 0).ToList();
                if (living.Count > 0)
                {
                    var lead = living[0];
                    bool crit = SpellCrit(lead);
                    float boosted = bounce * Area * (crit ? CritPower(lead) : 1f);
                    Lightning(living[rng.Next(living.Count)], boosted, crit, SpellAmount(lead, boosted));
                }
            }
            swAttuneLightning = false;

            if (Has(Skills.Stormwell) && struckCount > 0)
            { AddShieldAmount(hero.maxHp * Skill(Skills.Stormwell) * struckCount / 100); GainStacks(struckCount); }

            if (surge)
            {
                if (Skills.Level(run, Skills.ManaSurge) < 2) SpendStacks();
                else if (consumeTimer == 0) consumeTimer = 2;
            }

            if (allowRepeats && Has(Skills.Simulacrum) && !swSimulacrumUsed && !swSpellRepeat)
            { swSimulacrumUsed = true; swSpellRepeat = true; SwCastChainLightning(Sw(Skills.Simulacrum) / 100f, "Simulacrum", false); swSpellRepeat = false; }
            if (swMimicTrait == "multi" && swMimicFirstRepeatRound != round && !swSpellRepeat)
            { swMimicFirstRepeatRound = round; swSpellRepeat = true; SwCastChainLightning(Sw(Skills.Mimicry, 2) / 100f, "Mimicry", false); swSpellRepeat = false; }
            if (harmonyActive && !swSpellRepeat)
            { swHarmony = Math.Min(Sw(Skills.ElementalHarmony, 1), swHarmony + 1); swSpellRepeat = true; SwCastChainLightning(Sw(Skills.ElementalHarmony) / 100f, "Elemental Harmony", false); swSpellRepeat = false; }
        }

        bool HarmonyCondition() => enemies.Any(e => e.hp > 0 && e.burnTurns > 0) &&
            enemies.Any(e => e.hp > 0 && (e.chilledTurns > 0 || e.frozen > 0)) &&
            enemies.Any(e => e.hp > 0 && e.shockedTurns > 0);

        void DischargeSingularity()
        {
            int count = enemies.Count(e => e.hp > 0);
            if (count == 0) return;
            int pool = swDischargeStacks * hero.attack * Sw(Skills.ArcaneSingularity, 1) / 100;
            var living = enemies.Where(e => e.hp > 0).ToList();
            int each = pool / count, remainder = pool % count;
            for (int i = 0; i < living.Count; i++)
            {
                int amount = each + (i < remainder ? 1 : 0);
                if (amount > 0)
                    Damage(living[i], amount, n => "Arcane Singularity hits " + living[i].name + " for " + n + ".", StrikeKind.Hit, true);
            }
            int restore = swDischargeStacks / 2;
            if (Has(Skills.ManaFont)) restore = Math.Max(restore, Sw(Skills.ManaFont, 1));
            swSingularityPending = false; swDischargeStacks = 0;
            stacks = 0;
            UpdateResonance();
            GainStacks(restore);
        }
    }
}
