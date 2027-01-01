using System;
using System.Collections.Generic;
using System.Linq;

namespace RogueBoard
{
    // A Paladin swing as it is being resolved. Filled in by the hooks and read by Attack.
    sealed class PalSwing
    {
        public bool smite, judgment, judgmentForced, forcedCrit, radiantHeal, holyCharge, verdictBlocked;
        public int preDefense, postDamage, defenseIgnore;
    }

    // Paladin Tier 2 and Tier 3 combat. Design: third-wave-stages/paladin-tier-2-3.md.
    // Numbers come from Skills.cs (R1 = first index, R2 = second index). Heals go through Heal and
    // barrier gains through AddShieldCore, so the shared barrier, Shield Power and overheal rules apply.
    partial class Battle
    {
        // Battle-local state. Each fight builds a new Battle, so nothing carries into the next one.
        double palZeal;
        int palPenance, palRadiance, palCharge, palTrance, palCrusade, palCrusadeCombo, palJudgmentProgress;
        int palSanctifiedCount, palSanctum, palShieldBashCount, palWrathful, palStalwartStart, palSpiritUntil;
        int palBlessing = -1, palBannerRounds;
        int palOverhealRound = -1, palChoirRound = -1, palDawnfireRound = -1, palAegisRound = -1;
        int palSunforgedRound = -1, palRadianceRound = -1, palRadianceEnemy = -1;
        bool palBannerActive, palHolyChargeUsed, palStalwartUsed, palUnbrokenUsed, palExtraAttackPending, palConverting;

        void PaladinTier23Reset()
        {
            palZeal = 0;
            palPenance = palRadiance = palCharge = palTrance = palCrusade = palCrusadeCombo = palJudgmentProgress = 0;
            palSanctifiedCount = palSanctum = palShieldBashCount = palWrathful = palStalwartStart = palSpiritUntil = 0;
            palBlessing = -1; palBannerRounds = 0;
            palOverhealRound = palChoirRound = palDawnfireRound = palAegisRound = -1;
            palSunforgedRound = palRadianceRound = palRadianceEnemy = -1;
            palBannerActive = palHolyChargeUsed = palStalwartUsed = palUnbrokenUsed = false;
            palExtraAttackPending = palConverting = false;
        }

        // ----- Shared helpers used by PaladinBattle.cs, Combat.cs and BattleShield.cs -----

        // Hero defense with Dawn Blessing (Wall) and Crusader's Ascension applied. Equals hero.defense otherwise.
        int HeroDefense() => hero.defense * (100 + PalDefenseBonusPct()) / 100;

        int PalDefenseBonusPct() =>
            (palBlessing == 1 ? Skill(Skills.RelicOfTheDawn, 1) : 0)
            + palCrusade * Skill(Skills.CrusadersAscension, 2);

        int PaladinHealingBonus() =>
            (palBlessing == 2 ? Skill(Skills.RelicOfTheDawn, 2) : 0)
            + (Has(Skills.ChoirOfDawn) ? Skill(Skills.ChoirOfDawn, 1) : 0);

        int PaladinWardBonus() => palBlessing == 3 ? Skill(Skills.RelicOfTheDawn, 3) : 0;

        int PalCritBonus()
        {
            int max = Skill(Skills.BattleTrance);
            return palTrance > 0 && palTrance >= max ? Skill(Skills.BattleTrance, 2) : 0;
        }

        // Incoming hit after Aegis and gear. Unburdened Faith, Penitent's Fury and Stalwart Heart.
        int PaladinIncomingDamage(int taken)
        {
            if (Has(Skills.UnburdenedFaith) && shield == 0)
                taken = Math.Max(1, taken * (100 - Skill(Skills.UnburdenedFaith, 1)) / 100);
            if (palPenance > 0)
                taken = Math.Max(1, taken * (100 - palPenance * Skill(Skills.PenitentsFury, 2)) / 100);
            if (PalStalwartActive())
                taken = Math.Max(1, taken * (100 - Skill(Skills.StalwartHeart)) / 100);
            return taken;
        }

        // Barrier gain attempt. Unburdened Faith turns it into healing. Returns true when it was converted.
        // A barrier attempt made during that conversion is lost, so Radiant Ward cannot loop back.
        bool PaladinConvertBarrierToHeal(int amount)
        {
            if (!IsPaladin || !Has(Skills.UnburdenedFaith)) return false;
            if (palConverting) return true;
            palConverting = true;
            try
            {
                int restored = Heal(amount * Skill(Skills.UnburdenedFaith) / 100);
                if (restored > 0) log.Add($"Unburdened Faith turns a barrier into {restored} healing.");
            }
            finally { palConverting = false; }
            return true;
        }

        // Called after a barrier gain that raised the barrier (from zero or from a positive amount).
        void PaladinOnBarrierGained()
        {
            if (!IsPaladin) return;
            if (Has(Skills.AegisPulse) && palAegisRound != round)
            {
                palAegisRound = round;
                PalAegisPulse();
            }
            PalAddCharge(1);
        }

        // Heal event. Called once per Heal with the attempted amount (before the health cap) and the restored amount.
        void PaladinOnHealEvents(int attempted, int restored)
        {
            if (restored > 0 && Has(Skills.SanctifiedFlame))
            {
                int total = restored * Skill(Skills.SanctifiedFlame) / 100;
                var living = enemies.Where(e => e.hp > 0).ToList();
                if (total > 0 && living.Count > 0)
                {
                    int each = Math.Max(1, total / living.Count);
                    foreach (var e in living)
                        if (e.hp > 0)
                            Damage(e, each, n => $"Sanctified Flame burns {e.name} for {n}.", StrikeKind.Tick, true);
                }
            }

            int excess = attempted - restored;
            if (excess > 0 && Has(Skills.SanctifiedFlame) && palOverhealRound != round)
            {
                palOverhealRound = round;
                AddShieldAmount(excess * Skill(Skills.SanctifiedFlame, 1) / 100);
            }

            PalAddCharge(1);
            if (Has(Skills.EternalSanctum)) palSanctum = Math.Min(3, palSanctum + 1);
            PalAddRadiance(1);
            if (Has(Skills.ChoirOfDawn) && palChoirRound != round)
            {
                palChoirRound = round;
                PalConsecrate(Skill(Skills.ChoirOfDawn) / 100f, true, null, false);
            }
        }

        // Landed hit on the hero. Runs before the barrier-break check so Martyr's Vow releases Zeal correctly.
        void PalAfterEnemyHitTier23(Enemy attacker, int absorbed, int healthDamage)
        {
            if (Has(Skills.VengefulMark)) attacker.vengefulTurns = 2;

            if (healthDamage > 0)
            {
                if (Has(Skills.PenitentsFury)) palPenance = Math.Min(Skill(Skills.PenitentsFury), palPenance + 1);
                PalStalwartCheck();
            }

            if (absorbed > 0)
            {
                if (Has(Skills.MartyrsVow))
                {
                    double cap = hero.maxHp * Skill(Skills.MartyrsVow, 1) / 100.0;
                    palZeal = Math.Min(cap, palZeal + absorbed * Skill(Skills.MartyrsVow) / 100.0);
                }
                PalRadianceFromAbsorb(attacker);
                PalShieldBash(attacker);
            }
        }

        // Barrier went from above zero to zero.
        void PalOnBarrierBroken()
        {
            if (Has(Skills.MartyrsVow) && palZeal > 0)
            {
                int burst = (int)Math.Round(palZeal);
                palZeal = 0;
                foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                    Damage(e, burst, n => $"Stored Zeal bursts on {e.name} for {n}.", StrikeKind.Tick, true);
            }

            if (Has(Skills.WrathfulReckoning)) palWrathful = Skill(Skills.WrathfulReckoning);

            if (Has(Skills.SunforgedAvatar) && palSunforgedRound != round)
            {
                palSunforgedRound = round;
                int raw = HeroDefense() * Skill(Skills.SunforgedAvatar, 1) / 100;
                foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                    Damage(e, Math.Max(1, raw - e.defense), n => $"Sunforged nova hits {e.name} for {n}.", StrikeKind.Tick, true);
                AddShield(Skill(Skills.SunforgedAvatar, 2));
            }
        }

        // Lethal damage check. Unbroken Oath: once per battle, leave the hero at 1 HP and burst.
        void PalUnbrokenOath()
        {
            if (hero.hp > 0 || palUnbrokenUsed || !Has(Skills.UnbrokenOath)) return;
            palUnbrokenUsed = true;
            hero.hp = 1;
            int zeal = (int)Math.Round(palZeal);
            palZeal = 0;
            shield = 0;
            log.Add("Unbroken Oath: lethal damage leaves you at 1 HP!");
            int defensePart = HeroDefense() * Skill(Skills.UnbrokenOath) / 100;
            foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                Damage(e, zeal + Math.Max(1, defensePart - e.defense), n => $"Unbroken Oath bursts on {e.name} for {n}.", StrikeKind.Tick, true);
            int restored = Heal(hero.maxHp * Skill(Skills.UnbrokenOath, 1) / 100);
            if (restored > 0) log.Add($"Unbroken Oath heals you for {restored}.");
        }

        void PalDawnburnTick(Enemy e)
        {
            int dot = Math.Max(1, e.maxHp * Skill(Skills.DawnfireBrand) / 100);
            OverTime(e, dot, n => $"{e.name} burns with Dawnburn for {n}.", "dawnburn");
            if (e.hp > 0) e.dawnburnTurns--;
        }

        // Guilt spreads from a dead Guilty enemy to the nearest living enemy, refreshing its duration once.
        void PalOnEnemyDeath(Enemy dead)
        {
            if (dead.guiltyTurns <= 0 || !Has(Skills.GuiltyVerdict)) return;
            dead.guiltyTurns = 0;
            int index = enemies.IndexOf(dead);
            var nearest = enemies.Where(e => e != dead && e.hp > 0)
                .OrderBy(e => Math.Abs(enemies.IndexOf(e) - index)).FirstOrDefault();
            if (nearest == null) return;
            nearest.guiltyTurns = Skill(Skills.GuiltyVerdict);
            log.Add($"Guilt spreads from {dead.name} to {nearest.name}.");
        }

        // Crit from an attack or a skill hit. Righteous Fury.
        void PalOnCrit()
        {
            if (!Has(Skills.RighteousFury)) return;
            palJudgmentProgress += Skill(Skills.RighteousFury);
            AddShield(Skill(Skills.RighteousFury, 1));
        }

        // ----- Battle start, round start and round end -----

        void PaladinTier23StartBattle()
        {
            if (Has(Skills.RelicOfTheDawn))
            {
                palBlessing = rng.Next(4);
                log.Add($"Dawn Blessing: {PalBlessingText()}.");
            }
            if (Has(Skills.StandardOfDawn))
            {
                palBannerActive = true;
                palBannerRounds = Skill(Skills.StandardOfDawn);
                log.Add($"Standard of Dawn is planted for {palBannerRounds} rounds.");
            }
        }

        string PalBlessingText()
        {
            switch (palBlessing)
            {
                case 0: return $"Blade (+{Skill(Skills.RelicOfTheDawn, 0)}% attack)";
                case 1: return $"Wall (+{Skill(Skills.RelicOfTheDawn, 1)}% defense)";
                case 2: return $"Mending (+{Skill(Skills.RelicOfTheDawn, 2)}% healing received)";
                default: return $"Ward (+{Skill(Skills.RelicOfTheDawn, 3)}% barrier strength)";
            }
        }

        void PaladinRoundEnd()
        {
            if (!IsPaladin) return;
            foreach (var e in enemies)
            {
                if (e.guiltyTurns > 0) e.guiltyTurns--;
                if (e.vengefulTurns > 0) e.vengefulTurns--;
            }
            // Standard of Dawn expires after its last round. No expiry heal if the battle is already over.
            if (palBannerActive && --palBannerRounds <= 0)
            {
                palBannerActive = false;
                log.Add("Standard of Dawn fades.");
                if (Alive)
                {
                    int restored = Heal(hero.maxHp * Skill(Skills.StandardOfDawn, 2) / 100);
                    if (restored > 0) log.Add($"Standard of Dawn heals you for {restored}.");
                }
            }
        }

        // After the hero's own swing: a pending Holy Charge extra attack, then the Spirit Paladin's strike.
        void PaladinAfterHeroSwing()
        {
            if (!IsPaladin || !Alive) return;
            if (palExtraAttackPending)
            {
                palExtraAttackPending = false;
                Attack(FirstAlive(), 1f, false, true, "Holy Charge's extra attack hits");
            }
            PalSpiritAttack();
        }

        // Everlasting Sanctuary: at round start, restore the barrier up to the threshold.
        void PalRoundStartBarrierFloor()
        {
            if (!Has(Skills.EverlastingSanctuary) || !Alive) return;
            int floor = hero.maxHp * Skill(Skills.EverlastingSanctuary) / 100;
            if (shield >= floor) return;
            if (PaladinConvertBarrierToHeal(floor - shield)) return;
            shield = floor;
            log.Add($"Everlasting Sanctuary restores your barrier ({shield}).");
            PaladinOnBarrierGained();
        }

        void PalRoundStartStalwart()
        {
            PalStalwartCheck();
            if (!PalStalwartActive() || hero.hp <= 0) return;
            int restored = Heal(hero.maxHp * Skill(Skills.StalwartHeart, 1) / 100);
            if (restored > 0) log.Add($"Stalwart Heart heals you for {restored}.");
        }

        void PalStalwartCheck()
        {
            if (palStalwartUsed || !Has(Skills.StalwartHeart) || hero.hp <= 0) return;
            if (hero.hp * 100 >= hero.maxHp * 40) return;
            palStalwartUsed = true;
            palStalwartStart = round + 1;
            log.Add("Stalwart Heart: you hold on for two rounds.");
        }

        bool PalStalwartActive() => palStalwartStart > 0 && round >= palStalwartStart && round < palStalwartStart + 2;

        // Host of Light: every 3rd round a Spirit Paladin fights for 2 rounds.
        void PalSpiritRoundStart()
        {
            if (!Has(Skills.HostOfLight)) return;
            if (round % 3 == 0)
            {
                palSpiritUntil = round + 1;
                log.Add("A Spirit Paladin joins the fight.");
            }
            if (!PalSpiritActive() || !Alive) return;
            PalConsecrate(0.5f, true, null, false);
        }

        bool PalSpiritActive() => Has(Skills.HostOfLight) && palSpiritUntil > 0 && round <= palSpiritUntil;

        void PalSpiritAttack()
        {
            if (!PalSpiritActive() || !Alive) return;
            var target = FirstAlive();
            int raw = (int)Math.Round((hero.attack + HeroDefense()) * Skill(Skills.HostOfLight) / 100.0);
            Damage(target, Math.Max(1, raw - target.defense), n => $"Spirit Paladin strikes {target.name} for {n}.", StrikeKind.Tick, true);
        }

        // ----- Consecration -----

        // One Consecration cast. free casts never build or use Charge. consumesSanctum spends Sanctum stacks.
        // focus, when set, hits only that enemy at its share of the full cast.
        void PalConsecrate(float power, bool free, Enemy focus, bool consumesSanctum)
        {
            if (!Has(Skills.Consecration)) return;
            var living = enemies.Where(e => e.hp > 0).ToList();
            if (living.Count == 0 || (focus != null && focus.hp <= 0)) return;

            bool doubles = !free && Has(Skills.ChargedFaith) && palCharge >= Skill(Skills.ChargedFaith);
            int sanctum = consumesSanctum ? palSanctum : 0;
            if (consumesSanctum) palSanctum = 0;
            double zeal = !free && focus == null ? palZeal : 0;
            if (zeal > 0) palZeal = 0;
            if (doubles) palCharge = 0;

            PalConsecratePass(power, focus, living, sanctum, zeal);
            if (doubles)
            {
                log.Add("Charged Faith: Consecration triggers again.");
                PalConsecratePass(Skill(Skills.ChargedFaith, 1) / 100f, focus, living, 0, 0);
            }
        }

        void PalConsecratePass(float power, Enemy focus, List<Enemy> living, int sanctum, double zeal)
        {
            int count = living.Count;
            double banner = palBannerActive ? 1 + Skill(Skills.StandardOfDawn, 1) / 100.0 : 1.0;
            double sanctumMult = 1 + sanctum * Skill(Skills.EternalSanctum, 1) / 100.0;
            double scale = power * (1 + Skill(Skills.HallowedGround) / 100.0) * Area * banner * sanctumMult / count;
            double zealShare = zeal / count;

            int hits = 0;
            foreach (var target in focus != null ? new List<Enemy> { focus } : living)
            {
                if (target.hp <= 0) continue;
                int scaledDefense = target.defense / count;
                double attackPart = Math.Max(1, hero.attack - scaledDefense) * Skill(Skills.Consecration) / 100.0;
                double defensePart = HeroDefense() * 1.5;
                if (shield > 0 && Has(Skills.SunforgedAvatar))
                    defensePart += HeroDefense() * Skill(Skills.SunforgedAvatar) / 100.0;

                double mult = scale;
                if (target.silenced && Has(Skills.ChainsOfLight)) mult *= 1 + Skill(Skills.ChainsOfLight) / 100.0;
                if (target.dawnburnTurns > 0 && Has(Skills.DawnfireBrand)) mult *= 1 + Skill(Skills.DawnfireBrand, 1) / 100.0;

                int share = Math.Max(1, (int)Math.Round((attackPart + defensePart) * mult + zealShare));
                Damage(target, share, n => $"Consecration burns {target.name} for {n}.", StrikeKind.Tick);
                hits++;
            }

            if (hits > 0 && Has(Skills.SacredRenewal))
            {
                int restored = Heal(hero.maxHp * hits / 100);
                if (restored > 0) log.Add($"Sacred Renewal heals you for {restored}.");
            }
        }

        // ----- Attack resolution -----

        // Before the miss roll. Can-miss flags and attack bonuses from battle state.
        void PalBeforeAttack(Enemy target, bool swing, PalSwing pal, ref bool canMiss, ref float bonus)
        {
            if (palTrance > 0) bonus += palTrance * Skill(Skills.BattleTrance, 1) / 100f;
            if (palPenance > 0) bonus += palPenance * Skill(Skills.PenitentsFury, 1) / 100f;
            if (palCrusade > 0) bonus += palCrusade * Skill(Skills.CrusadersAscension, 1) / 100f;
            if (palBlessing == 0) bonus += Skill(Skills.RelicOfTheDawn) / 100f;

            if (palWrathful > 0)
            {
                palWrathful--;
                canMiss = false;
                bonus += Skill(Skills.WrathfulReckoning, 1) / 100f;
            }
            if (target.vengefulTurns > 0 && Has(Skills.VengefulMark))
            {
                target.vengefulTurns = 0;
                canMiss = false;
                bonus += Skill(Skills.VengefulMark) / 100f;
            }
            if (shield > 0 && Has(Skills.SunforgedAvatar))
                pal.postDamage += HeroDefense() * Skill(Skills.SunforgedAvatar) / 100;

            if (!swing) return;

            if (Has(Skills.SwordOfFaith))
                pal.preDefense += HeroDefense() * Skill(Skills.SwordOfFaith) / 100;
            if (Has(Skills.HolyCharge) && !palHolyChargeUsed)
            {
                palHolyChargeUsed = true;
                pal.holyCharge = true;
                canMiss = false;
                bonus += Skill(Skills.HolyCharge) / 100f;
            }
            if (Has(Skills.RadiantParagon) && palRadiance > 0 && palRadiance >= Skill(Skills.RadiantParagon))
            {
                palRadiance = 0;
                pal.forcedCrit = true;
                pal.radiantHeal = true;
                canMiss = false;
                if (Has(Skills.Judgment)) pal.judgmentForced = true;
                else bonus += SkillDef.At(Skills.Find(Skills.Judgment).second, Skills.Level(run, Skills.RadiantParagon)) / 100f;
            }
        }

        // After the miss roll. Counters, Judgment and Smite, then the Crusader's Ascension combo.
        void PalResolveSwing(Enemy target, bool swing, PalSwing pal, ref float power)
        {
            if (swing)
            {
                paladinAttackCount++;
                bool combo = false;
                if (Has(Skills.CrusadersAscension) && palCrusade >= Skill(Skills.CrusadersAscension))
                    combo = ++palCrusadeCombo % 3 == 0;

                int every = Math.Max(1, Skill(Skills.Judgment) - Skill(Skills.FinalVerdict));
                palJudgmentProgress += Has(Skills.FinalJudgment) ? 2 : 1;
                bool due = palJudgmentProgress >= every;
                if (due) palJudgmentProgress -= every;

                pal.smite = Has(Skills.CrusaderSmite)
                    && (combo || SkillRoll(Skill(Skills.CrusaderSmite) + Skill(Skills.Zealotry)));
                pal.judgment = Has(Skills.Judgment) && (due || combo || pal.judgmentForced);
                if (pal.smite) PalGainCrusade();
                if (pal.judgment) PalGainCrusade();

                if (pal.smite)
                {
                    power *= 1f + (Skill(Skills.CrusaderSmite, 1) + Skill(Skills.RadiantEdge)) / 100f;
                    if (palBannerActive) power *= 1f + Skill(Skills.StandardOfDawn, 1) / 100f;
                    if (target.dawnburnTurns > 0 && Has(Skills.DawnfireBrand))
                        power *= 1f + Skill(Skills.DawnfireBrand, 1) / 100f;
                }
                if (pal.judgment)
                {
                    power *= 1f + (Skill(Skills.Judgment, 1) + Skill(Skills.WeightOfLaw)) / 100f;
                    if (Has(Skills.FinalJudgment))
                    {
                        power *= 1f + Skill(Skills.FinalJudgment, 1) / 100f;
                        pal.defenseIgnore = Skill(Skills.FinalJudgment);
                    }
                    if (target.hp > 0 && Has(Skills.GuiltyVerdict))
                        target.guiltyTurns = Math.Max(target.guiltyTurns, Skill(Skills.GuiltyVerdict));
                    if (Has(Skills.VerdictOfTheJust) && target.boss && target.hp > 0 && !CanStop(target))
                    {
                        pal.verdictBlocked = true;
                        pal.postDamage += hero.attack * Skill(Skills.VerdictOfTheJust) / 100;
                    }
                }
            }

            if (Has(Skills.AvatarLight) && shield > 0)
                power *= 1f + (Skill(Skills.AvatarLight) + Skill(Skills.Dawnbringer)) / 100f;
        }

        void PalGainCrusade()
        {
            int max = Skill(Skills.CrusadersAscension);
            if (max > 0 && palCrusade < max) palCrusade++;
        }

        // After a landed attack: Judgment trigger, Holy Charge, Radiant Paragon heal, and turn-attack counters.
        void PalAfterLanded(Enemy target, PalSwing pal, bool swing, bool crit)
        {
            if (crit) PalOnCrit();
            if (pal.judgment) PalJudgmentTrigger(target, pal);

            if (pal.holyCharge)
            {
                AddShield(Skill(Skills.HolyCharge, 1));
                if (target.hp <= 0) palExtraAttackPending = true;
            }
            if (pal.radiantHeal)
            {
                int restored = Heal(hero.maxHp * Skill(Skills.RadiantParagon, 1) / 100);
                if (restored > 0) log.Add($"Radiant Paragon heals you for {restored}.");
            }
            if (!swing) return;

            if (Has(Skills.BattleTrance)) palTrance = Math.Min(Skill(Skills.BattleTrance), palTrance + 1);

            if (Has(Skills.SanctifiedStrikes) && shield > 0)
            {
                palSanctifiedCount++;
                if (palSanctifiedCount >= Skill(Skills.SanctifiedStrikes))
                {
                    palSanctifiedCount = 0;
                    if (target.hp > 0) PalConsecrate(Skill(Skills.SanctifiedStrikes, 1) / 100f, false, target, true);
                }
            }

            if (Has(Skills.DawnfireBrand) && shield > 0 && target.hp > 0 && palDawnfireRound != round)
            {
                palDawnfireRound = round;
                target.dawnburnTurns = 2;
                log.Add($"{target.name} is branded with Dawnburn.");
            }
        }

        // Judgment no longer stuns: the target takes more damage for the rest of the round.
        const int JudgmentExposedPercent = 20;

        void PalJudgmentTrigger(Enemy target, PalSwing pal)
        {
            if (target.hp > 0)
            {
                target.exposedTurns = Math.Max(target.exposedTurns, 1);
                PalAddRadiance(1);
                log.Add($"{target.name} is exposed: takes {JudgmentExposedPercent}% more damage.");
            }
            if (Has(Skills.ChainsOfLight)) PalChainStun(target);
            if (pal.verdictBlocked) AddShield(Skill(Skills.VerdictOfTheJust, 1));
        }

        // Stuns one enemy. Applies Guilty and Radiance.
        void PalStun(Enemy e)
        {
            e.silenced = true;
            if (Has(Skills.GuiltyVerdict)) e.guiltyTurns = Math.Max(e.guiltyTurns, Skill(Skills.GuiltyVerdict));
            PalAddRadiance(1);
        }

        void PalChainStun(Enemy primary)
        {
            int n = enemies.Count;
            int start = enemies.IndexOf(primary);
            for (int k = 1; k < n; k++)
            {
                var e = enemies[(start + k) % n];
                if (e.hp > 0 && CanStop(e))
                {
                    PalStun(e);
                    log.Add($"Chains of Light stuns {e.name}.");
                    return;
                }
            }
        }

        void PalShieldBash(Enemy attacker)
        {
            if (!Has(Skills.ShieldBash)) return;
            palShieldBashCount++;
            if (palShieldBashCount < Skill(Skills.ShieldBash)) return;
            palShieldBashCount = 0;
            if (attacker.hp <= 0) return;

            int raw = (int)Math.Round(hero.attack * Skill(Skills.ShieldBash, 1) / 100.0
                + HeroDefense() * Skill(Skills.ShieldBash, 2) / 100.0);
            Damage(attacker, Math.Max(1, raw - attacker.defense), n => $"Shield Bash hits {attacker.name} for {n}.", StrikeKind.Tick, true);
            if (attacker.hp > 0 && CanStop(attacker))
            {
                PalStun(attacker);
                log.Add($"Shield Bash stuns {attacker.name}.");
            }
        }

        // Radiance from barrier absorption, at most once per enemy turn.
        void PalRadianceFromAbsorb(Enemy attacker)
        {
            if (!Has(Skills.RadiantParagon)) return;
            int index = enemies.IndexOf(attacker);
            if (palRadianceRound == round && palRadianceEnemy == index) return;
            palRadianceRound = round;
            palRadianceEnemy = index;
            PalAddRadiance(1);
        }

        void PalAddRadiance(int amount)
        {
            if (!Has(Skills.RadiantParagon)) return;
            int max = Skill(Skills.RadiantParagon);
            int now = Math.Min(max, palRadiance + amount);
            if (now == palRadiance) return;
            palRadiance = now;
            if (now == max) log.Add("Radiance is full: your next attack is a guaranteed Judgment critical.");
        }

        void PalAddCharge(int amount)
        {
            if (!Has(Skills.ChargedFaith)) return;
            palCharge = Math.Min(Skill(Skills.ChargedFaith), palCharge + amount);
        }

        void PalAegisPulse()
        {
            foreach (var e in enemies.Where(x => x.hp > 0).ToList())
            {
                int raw = (int)Math.Round(hero.attack * Skill(Skills.AegisPulse) / 100.0
                    + HeroDefense() * Skill(Skills.AegisPulse, 1) / 100.0);
                Damage(e, Math.Max(1, raw - e.defense), n => $"Aegis Pulse hits {e.name} for {n}.", StrikeKind.Tick, true);
            }
        }

        // Skill-trigger hook for Spellweaver skill hits that crit. Righteous Fury only.
        void PalOnSkillCrit() => PalOnCrit();

        // Adds the Paladin effects that should appear in the hero's status row.
        void PalAddHeroEffects(List<ActiveEffect> list)
        {
            if (palZeal > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Zeal, (int)Math.Round(palZeal), 0));
            if (palPenance > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Penance, palPenance, 0));
            if (palRadiance > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Radiance, palRadiance, 0));
            if (palCharge > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Charge, palCharge, 0));
            if (palTrance > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Trance, palTrance, 0));
            if (palCrusade > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Crusade, palCrusade, 0));
            if (palWrathful > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Wrathful, palWrathful, 0));
            if (palBannerActive) list.Add(ActiveEffect.Of(EffectsRegistry.Banner, 0, palBannerRounds));
            if (palSanctum > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Sanctum, palSanctum, 0));
            if (PalSpiritActive()) list.Add(ActiveEffect.Of(EffectsRegistry.Spirit, 0, palSpiritUntil - round + 1));
            if (PalStalwartActive()) list.Add(ActiveEffect.Of(EffectsRegistry.Stalwart, 0, palStalwartStart + 2 - round));
            if (palBlessing >= 0) list.Add(ActiveEffect.Of(EffectsRegistry.Blessing, palBlessing + 1, 0));
        }
    }

    // Enemies' Paladin status, read by EffectsRegistry.ForEnemy.
}
