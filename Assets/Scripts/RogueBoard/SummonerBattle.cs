using System;
using System.Collections.Generic;
using System.Linq;

namespace RogueBoard
{
    enum SummonKind
    {
        FallbackWolf,
        SpiritWolf,
        RiteWolf,
        SparkWisp,
        HealingTotem,
        StoneTotem,
        AvatarOfTheWild
    }

    class SummonInstance
    {
        public SummonKind kind;
        public int duration;
        public int baseDuration;
        public float powerMult = 1f;
        public int killsThisRound;
        public int wolfKillsFight;
        public int extraActionsQueued;
        public bool isWolf => kind == SummonKind.FallbackWolf || kind == SummonKind.SpiritWolf || kind == SummonKind.RiteWolf;
        public bool isMinion => isWolf || kind == SummonKind.SparkWisp;
        public bool isTotem => kind == SummonKind.HealingTotem || kind == SummonKind.StoneTotem || kind == SummonKind.AvatarOfTheWild;
    }

    partial class Battle
    {
        bool IsSummoner => Classes.OrDefault(run.classId).id == "summoner";

        readonly List<SummonInstance> suSummons = new List<SummonInstance>();
        int suRotationIndex, suSummonActions, suSummonPhaseCount, suStoredActions;
        int suWardExtraActionsNextPhase, suTotemActionCount;
        int suEchoKillsThisRound, suDeathwatchTriggersThisRound, suGuidingTriggersThisRound, suReapingTriggersThisRound;
        int suBloomTriggersThisRound, suRetaliationsThisRound, suWolfKillTriggersThisRound;
        int suStoneShieldPool, suPendingNextDurationBonus;
        float suPendingNextPowerBonus;
        bool suSoothingAuraActive, suVerdantExtendUsedThisRound;
        bool suAvatarResummoned, suAncientsUsed, suResolvingFade, suResolvingEcho;
        SummonInstance suPendingTitanResummon;
        readonly HashSet<Enemy> suLivingBulwarkHitThisTurn = new HashSet<Enemy>();

        static readonly string[] SummonRotationIds =
        {
            Skills.CallSpiritWolf,
            Skills.SparkWisp,
            Skills.HealingTotem,
            Skills.StoneTotem,
            Skills.AvatarOfTheWild
        };

        void SummonerStartBattle()
        {
            suSummons.Clear();
            suRotationIndex = 0;
            suSummonActions = 0;
            suSummonPhaseCount = 0;
            suStoredActions = 0;
            suWardExtraActionsNextPhase = 0;
            suTotemActionCount = 0;
            suEchoKillsThisRound = 0;
            suDeathwatchTriggersThisRound = 0;
            suGuidingTriggersThisRound = 0;
            suReapingTriggersThisRound = 0;
            suBloomTriggersThisRound = 0;
            suRetaliationsThisRound = 0;
            suWolfKillTriggersThisRound = 0;
            suStoneShieldPool = 0;
            suPendingNextDurationBonus = 0;
            suPendingNextPowerBonus = 0f;
            suSoothingAuraActive = false;
            suVerdantExtendUsedThisRound = false;
            suAvatarResummoned = false;
            suAncientsUsed = false;
            suResolvingFade = false;
            suResolvingEcho = false;
            suPendingTitanResummon = null;
            suLivingBulwarkHitThisTurn.Clear();

            if (!IsSummoner) return;

            if (Has(Skills.FirstHowl))
            {
                int baseDur = Skill(Skills.FirstHowl);
                var wolf = new SummonInstance
                {
                    kind = SummonKind.SpiritWolf,
                    duration = baseDur + (Has(Skills.HuntingPack) ? 1 : 0),
                    baseDuration = baseDur
                };
                AddSummon(wolf, triggerArrival: true);
                int attacks = Skill(Skills.FirstHowl, 1);
                for (int i = 0; i < attacks && Alive; i++) PerformSummonAction(wolf, 1f, allowEcho: false);
            }
        }

        void SummonerEndBattle() => SummonerStartBattle();

        void SummonerRoundStart()
        {
            if (!IsSummoner) return;
            suEchoKillsThisRound = 0;
            suDeathwatchTriggersThisRound = 0;
            suGuidingTriggersThisRound = 0;
            suReapingTriggersThisRound = 0;
            suBloomTriggersThisRound = 0;
            suRetaliationsThisRound = 0;
            suWolfKillTriggersThisRound = 0;
            suVerdantExtendUsedThisRound = false;
            suLivingBulwarkHitThisTurn.Clear();

            if (Has(Skills.SpiritSovereign) && suSummons.Count > 0)
            {
                var oldestMax = suSummons.OrderByDescending(s => s.duration).First();
                PerformSummonAction(oldestMax, Skill(Skills.SpiritSovereign) / 100f, allowEcho: false);
            }
        }

        void SummonerRoundEnd()
        {
            if (!IsSummoner) return;
            suWardExtraActionsNextPhase = 0;
        }

        void SummonerHeroAction()
        {
            suSummonActions++;

            var learned = SummonRotationIds.Where(Has).ToList();
            SummonInstance summoned = learned.Count == 0
                ? new SummonInstance { kind = SummonKind.FallbackWolf, duration = 3, baseDuration = 3 }
                : CreateSummonFromSkill(learned[suRotationIndex++ % learned.Count]);

            AddSummon(summoned, triggerArrival: true);
            if (!Alive) return;

            if (Has(Skills.RiteOfTheHunt))
            {
                int req = Math.Max(1, Skill(Skills.RiteOfTheHunt) - Skill(Skills.HuntersRhythm));
                if (suSummonActions % req == 0)
                {
                    int rDur = 3 + (Has(Skills.HuntingPack) ? 1 : 0);
                    AddSummon(new SummonInstance { kind = SummonKind.RiteWolf, duration = rDur, baseDuration = rDur }, triggerArrival: true);
                    if (!Alive) return;
                }
            }

            if (Has(Skills.PrimalConvergence) && suSummonActions % Skill(Skills.PrimalConvergence) == 0)
            {
                suPendingNextDurationBonus += 1;
                int repeats = Skill(Skills.PrimalConvergence, 1);
                float pct = Skill(Skills.PrimalConvergence, 2) / 100f;
                foreach (var s in suSummons.ToList())
                    for (int r = 0; r < repeats && Alive; r++)
                        PerformSummonAction(s, pct, allowEcho: false);
            }
        }

        SummonInstance CreateSummonFromSkill(string id)
        {
            switch (id)
            {
                case Skills.SparkWisp:
                    return new SummonInstance { kind = SummonKind.SparkWisp, duration = 3, baseDuration = 3 };
                case Skills.HealingTotem:
                    return new SummonInstance { kind = SummonKind.HealingTotem, duration = 4, baseDuration = 4 };
                case Skills.StoneTotem:
                    return new SummonInstance { kind = SummonKind.StoneTotem, duration = 4, baseDuration = 4 };
                case Skills.AvatarOfTheWild:
                    int dur = 5 + (Has(Skills.WorldTitan) ? Skill(Skills.WorldTitan, 1) : 0);
                    return new SummonInstance { kind = SummonKind.AvatarOfTheWild, duration = dur, baseDuration = dur };
                default:
                    int wDur = 4 + (Has(Skills.HuntingPack) ? 1 : 0);
                    return new SummonInstance { kind = SummonKind.SpiritWolf, duration = wDur, baseDuration = wDur };
            }
        }

        void AddSummon(SummonInstance s, bool triggerArrival)
        {
            if (Has(Skills.FuneralRites))
                s.duration = Math.Max(1, s.duration - Skill(Skills.FuneralRites));
            if (Has(Skills.SpiritSovereign))
                s.duration += 1;
            if (suPendingNextDurationBonus > 0)
            {
                s.duration += suPendingNextDurationBonus;
                suPendingNextDurationBonus = 0;
            }
            if (suPendingNextPowerBonus > 0f)
            {
                s.powerMult += suPendingNextPowerBonus;
                suPendingNextPowerBonus = 0f;
            }

            while (suSummons.Count >= 3)
            {
                var oldest = suSummons[0];
                suSummons.RemoveAt(0);
                FadeSummon(oldest, replaced: true);
            }

            suSummons.Add(s);

            if (suPendingTitanResummon != null)
            {
                var titan = suPendingTitanResummon;
                suPendingTitanResummon = null;
                AddSummon(titan, triggerArrival: false);
            }

            if (!triggerArrival) return;

            for (int i = 0; i < Skill(Skills.EndlessHunger) && Alive; i++)
                PerformSummonAction(s, 1f, allowEcho: false);

            if (suStoredActions > 0)
            {
                int stored = suStoredActions;
                suStoredActions = 0;
                for (int i = 0; i < stored && Alive; i++)
                    PerformSummonAction(s, 1f, allowEcho: false);
            }

            if (s.kind == SummonKind.SparkWisp && Has(Skills.EchoingSpark))
                for (int i = 0; i < Skill(Skills.EchoingSpark) && Alive; i++) PerformSummonAction(s, 1f, allowEcho: false);
            if (s.kind == SummonKind.HealingTotem && Has(Skills.RenewingTotem))
            {
                int healed = PerformSummonAction(s, 1f, allowEcho: false);
                if (healed > 0) AddShieldRaw(Math.Max(1, healed * Skill(Skills.RenewingTotem) / 100));
            }
            if (s.kind == SummonKind.StoneTotem && Has(Skills.SturdyTotem))
                for (int i = 0; i < Skill(Skills.SturdyTotem) && Alive; i++) PerformSummonAction(s, 1f, allowEcho: false);
            if (s.kind == SummonKind.AvatarOfTheWild && Has(Skills.EnduringWilds))
                PerformSummonAction(s, 1f, allowEcho: false);
            if (s.isTotem && Has(Skills.SpiritLink))
                foreach (var other in suSummons.Where(x => x != s && x.isTotem).ToList())
                    PerformSummonAction(other, 1f, allowEcho: false);
        }

        void SummonerPhase()
        {
            if (hero.hp <= 0 || !enemies.Any(e => e.hp > 0)) return;
            suSummonPhaseCount++;
            suSoothingAuraActive = false;

            var snapshot = suSummons.ToList();
            foreach (var s in snapshot)
            {
                if (!suSummons.Contains(s) || !enemies.Any(e => e.hp > 0)) break;
                s.killsThisRound = 0;

                int actions = 1 + suWardExtraActionsNextPhase + s.extraActionsQueued;
                s.extraActionsQueued = 0;

                if (s.kind == SummonKind.SpiritWolf) actions += Skill(Skills.AlphaWolf) + Skill(Skills.TwinHowl);
                if (s.kind == SummonKind.RiteWolf) actions += Skill(Skills.FeralHunt);
                if (s.kind == SummonKind.SparkWisp) actions += Skill(Skills.BlazingWisp);
                if (s.kind == SummonKind.HealingTotem) actions += Skill(Skills.SoothingTotem);
                if (s.kind == SummonKind.StoneTotem) actions += Skill(Skills.ReinforcedStone);
                if (s.kind == SummonKind.AvatarOfTheWild) actions += Skill(Skills.PrimalFury);
                if (s.isMinion && Has(Skills.PackLeader) && enemies.Any(e => e.hp > 0 && e.hp * 2 < e.maxHp))
                    actions += Skill(Skills.PackLeader);
                if (s.isWolf && Has(Skills.ApexPredator) && s.wolfKillsFight >= Skill(Skills.ApexPredator, 1))
                    actions += 1;

                for (int a = 0; a < actions && enemies.Any(e => e.hp > 0); a++)
                    PerformSummonAction(s, 1f, allowEcho: true);

                if (s.isWolf && Has(Skills.FeralChorus) && suSummonPhaseCount % Skill(Skills.FeralChorus) == 0)
                    PerformSummonAction(s, Skill(Skills.FeralChorus, 1) / 100f, allowEcho: false);

                s.duration--;
                if (s.duration <= 0)
                {
                    suSummons.Remove(s);
                    FadeSummon(s, replaced: false);
                }
            }
        }

        float SummonCategoryMultiplier(SummonInstance s)
        {
            float categoryMult = 1f;
            if (s == null) return categoryMult;
            if (s.isMinion) categoryMult += Skill(Skills.FeralBond) / 100f;
            if (s.isTotem) categoryMult += Skill(Skills.TotemMastery) / 100f;
            if (suSummons.Count >= 3 && Has(Skills.EternalVigils)) categoryMult += Skill(Skills.EternalVigils, 1) / 100f;
            if (s.kind == SummonKind.AvatarOfTheWild)
            {
                if (Has(Skills.PrimalVessel)) categoryMult += (Has(Skills.WorldTitan) ? Skill(Skills.WorldTitan) : Skill(Skills.PrimalVessel)) / 100f;
            }
            else
            {
                if (suSummons.Any(x => x.kind == SummonKind.AvatarOfTheWild) && Has(Skills.PrimalVessel)) categoryMult -= 0.25f;
                if (suSummons.Any(x => x.kind == SummonKind.AvatarOfTheWild) && Has(Skills.Worldheart)) categoryMult += Skill(Skills.Worldheart, 1) / 100f;
            }
            if (s.isWolf && Has(Skills.ApexPredator))
                categoryMult += Math.Min(Skill(Skills.ApexPredator, 1), s.wolfKillsFight) * Skill(Skills.ApexPredator) / 100f;
            return categoryMult;
        }

        int PerformSummonAction(SummonInstance s, float powerMult, bool allowEcho)
        {
            float finalMult = s.powerMult * powerMult * SummonCategoryMultiplier(s);
            int result = 0;

            var targetEnemy = enemies.FirstOrDefault(e => e.hp > 0);
            if (targetEnemy != null && s.isWolf && Has(Skills.PackLeader))
            {
                var lowHp = enemies.FirstOrDefault(e => e.hp > 0 && e.hp * 2 < e.maxHp);
                if (lowHp != null) targetEnemy = lowHp;
            }

            switch (s.kind)
            {
                case SummonKind.FallbackWolf:
                    DealSummonDamage(targetEnemy, 35f * finalMult, false, s);
                    break;
                case SummonKind.SpiritWolf:
                    DealSummonDamage(targetEnemy, Skill(Skills.CallSpiritWolf) * finalMult, false, s);
                    break;
                case SummonKind.RiteWolf:
                    result = DealSummonDamage(targetEnemy, Skill(Skills.RiteOfTheHunt, 1) * finalMult, false, s);
                    if (result > 0 && Has(Skills.BloodRite))
                        Heal(Math.Max(1, result * Skill(Skills.BloodRite) / 100));
                    break;
                case SummonKind.SparkWisp:
                    foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                    {
                        if (Has(Skills.SmolderingSpark)) e.smolderingSparkTurns = 2;
                        DealSummonDamage(e, Skill(Skills.SparkWisp) * finalMult, true, s);
                        if (Has(Skills.Sparkweave)) e.sparkMarkTurns = 2;
                    }
                    break;
                case SummonKind.HealingTotem:
                    result = Heal(Math.Max(1, (int)Math.Round(hero.attack * Skill(Skills.HealingTotem) * finalMult / 100f)), fromHealingTotem: true);
                    if (Has(Skills.SoothingAura)) suSoothingAuraActive = true;
                    break;
                case SummonKind.StoneTotem:
                    result = Math.Max(1, (int)Math.Round(hero.attack * Skill(Skills.StoneTotem) * finalMult / 100f));
                    suStoneShieldPool += result;
                    AddShieldRaw(result);
                    break;
                case SummonKind.AvatarOfTheWild:
                    foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                        DealSummonDamage(e, Skill(Skills.AvatarOfTheWild) * finalMult, true, s);
                    float shieldMult = s.powerMult * powerMult * (1f + Skill(Skills.TotemMastery) / 100f + Skill(Skills.PrimalVessel, 1) / 100f);
                    AddShieldRaw(Math.Max(1, (int)Math.Round(hero.attack * Skill(Skills.AvatarOfTheWild, 1) * shieldMult / 100f)));
                    break;
            }

            if (s.isTotem && allowEcho && !suResolvingEcho)
            {
                suTotemActionCount++;
                if (Has(Skills.HarmonicCircle))
                {
                    suResolvingEcho = true;
                    float echoPct = Has(Skills.GrandChorus) ? Skill(Skills.GrandChorus) / 100f : Skill(Skills.HarmonicCircle) / 100f;
                    int beforeKills = enemies.Count(e => e.hp <= 0);
                    PerformSummonAction(s, echoPct, allowEcho: false);
                    int afterKills = enemies.Count(e => e.hp <= 0);
                    if (Has(Skills.GrandChorus) && afterKills > beforeKills && suEchoKillsThisRound == 0)
                    {
                        suEchoKillsThisRound++;
                        foreach (var other in suSummons.Where(x => x != s && x.isTotem).ToList())
                            PerformSummonAction(other, Skill(Skills.GrandChorus, 1) / 100f, allowEcho: false);
                    }
                    suResolvingEcho = false;
                }
                if (Has(Skills.TotemConduit) && suTotemActionCount % Skill(Skills.TotemConduit) == 0 && suSummons.Count > 0)
                {
                    int idx = suSummons.IndexOf(s);
                    var nextTotem = suSummons[(idx + 1) % suSummons.Count];
                    PerformSummonAction(nextTotem, Skill(Skills.TotemConduit, 1) / 100f, allowEcho: false);
                }
            }

            return result;
        }

        int DealSummonDamage(Enemy target, float percent, bool aoe, SummonInstance source)
        {
            if (target == null || target.hp <= 0) return 0;
            float mult = percent / 100f;
            if (aoe) mult *= Area;
            if (target.sparkMarkTurns > 0 && Has(Skills.Sparkweave))
                mult *= 1f + Skill(Skills.Sparkweave) / 100f;
            if (Has(Skills.ReapingTide) && target.hp * 100 < target.maxHp * Skill(Skills.ReapingTide))
                mult *= 1f + Skill(Skills.ReapingTide, 1) / 100f;

            int raw = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - target.defense) * mult));
            int before = target.hp;
            Damage(target, raw, n => $"{(source != null ? source.kind.ToString() : "Summon")} hits {target.name} for {n}.", StrikeKind.Tick, splash: aoe);
            int dealt = Math.Max(0, before - target.hp);

            if (target.hp <= 0 && source != null)
            {
                source.killsThisRound++;
                if (source.isWolf)
                {
                    source.wolfKillsFight++;
                    if (Has(Skills.HuntingPack) && suWolfKillTriggersThisRound == 0)
                    {
                        suWolfKillTriggersThisRound++;
                        for (int i = 0; i < Skill(Skills.HuntingPack) && Alive; i++)
                            PerformSummonAction(source, 1f, allowEcho: false);
                    }
                }
                if (Has(Skills.ReapingTide) && suReapingTriggersThisRound == 0)
                {
                    suReapingTriggersThisRound++;
                    Heal(Math.Max(1, hero.maxHp * Skill(Skills.ReapingTide, 2) / 100));
                    if (suSummons.Count > 0) suSummons[0].duration++;
                }
            }
            return dealt;
        }

        void FadeSummon(SummonInstance faded, bool replaced)
        {
            if (hero.hp <= 0) return;

            if (Has(Skills.SpiritFeast))
            {
                int heal = Heal(Math.Max(1, (int)Math.Round(hero.attack * Skill(Skills.SpiritFeast) / 100f)));
                if (heal > 0) log.Add($"Spirit Feast heals you for {heal}.");
            }

            if (Has(Skills.SpiritBurst))
            {
                var burstSource = suSummons.FirstOrDefault() ?? faded;
                float burstPct = Skill(Skills.SpiritBurst) * SummonCategoryMultiplier(burstSource);
                foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                    DealSummonDamage(e, burstPct, true, burstSource);
            }

            if (suSummons.Count >= 2 && Has(Skills.UnbrokenCircle))
            {
                Heal(Math.Max(1, hero.maxHp * Skill(Skills.UnbrokenCircle, 2) / 100));
                PerformSummonAction(suSummons[0], 1f, allowEcho: false);
            }

            if (!suResolvingFade)
            {
                suResolvingFade = true;
                if (Has(Skills.SpiritAegis) && suSummons.Count > 0)
                    PerformSummonAction(suSummons[0], 1f, allowEcho: false);

                if (Has(Skills.FuneralRites))
                {
                    suPendingNextPowerBonus += Skill(Skills.FuneralRites, 1) / 100f;
                    suStoredActions = Math.Min(Has(Skills.EternalWake) ? Skill(Skills.EternalWake, 1) : 1, suStoredActions + 1);
                }
                if (Has(Skills.EternalWake))
                {
                    AddShieldPct(Skill(Skills.EternalWake));
                    suStoredActions = Math.Min(Skill(Skills.EternalWake, 1), suStoredActions + 1);
                }
                if (Has(Skills.SpiritLegacy))
                {
                    suPendingNextDurationBonus += Skill(Skills.SpiritLegacy);
                    suPendingNextPowerBonus = Math.Max(suPendingNextPowerBonus, Skill(Skills.SpiritLegacy, 1) / 100f);
                }
                suResolvingFade = false;
            }

            if (faded.kind != SummonKind.AvatarOfTheWild && Has(Skills.PrimalVessel))
            {
                var avatar = suSummons.FirstOrDefault(x => x.kind == SummonKind.AvatarOfTheWild);
                if (avatar != null) PerformSummonAction(avatar, 1f, allowEcho: false);
            }

            if (faded.kind == SummonKind.AvatarOfTheWild && Has(Skills.WorldTitan) && !suAvatarResummoned)
            {
                suAvatarResummoned = true;
                suPendingTitanResummon = new SummonInstance { kind = SummonKind.AvatarOfTheWild, duration = 3, baseDuration = 5 };
            }
        }

        int SummonerIncomingDamage(int taken)
        {
            if (!IsSummoner) return taken;
            int dr = 0;
            if (suSummons.Count > 0 && Has(Skills.AncestralGuard)) dr += Skill(Skills.AncestralGuard);
            if (suSummons.Count >= 2 && Has(Skills.EternalVigils)) dr += Skill(Skills.EternalVigils);
            if (suSummons.Count >= 3 && Has(Skills.UnbrokenCircle)) dr += Skill(Skills.UnbrokenCircle);
            if (suSummons.Any(x => x.kind == SummonKind.AvatarOfTheWild) && Has(Skills.Worldheart)) dr += Skill(Skills.Worldheart);
            if (suSoothingAuraActive && Has(Skills.SoothingAura)) dr += Skill(Skills.SoothingAura);
            dr = Math.Min(40, dr);
            if (dr > 0)
            {
                int reduced = Math.Max(1, taken * (100 - dr) / 100);
                if (reduced < taken && Has(Skills.ElderWard) && suSummons.Count > 0)
                    suWardExtraActionsNextPhase += Skill(Skills.ElderWard);
                taken = reduced;
            }
            return taken;
        }

        void SummonerAfterEnemyHit(Enemy enemy, int healthDamage)
        {
            if (!IsSummoner || suSummons.Count == 0) return;
            var oldest = suSummons[0];
            int maxRet = Has(Skills.AncestralVengeance) ? Skill(Skills.AncestralVengeance, 1) : 0;
            if (maxRet > 0 && suRetaliationsThisRound < maxRet)
            {
                suRetaliationsThisRound++;
                DealSummonDamage(enemy, Skill(Skills.AncestralVengeance) * oldest.powerMult * SummonCategoryMultiplier(oldest), false, oldest);
            }
            if (suSummons.Count >= 3 && Has(Skills.UnbrokenCircle))
                DealSummonDamage(enemy, Skill(Skills.UnbrokenCircle, 1) * oldest.powerMult * SummonCategoryMultiplier(oldest), false, oldest);
        }

        void SummonerOnShieldAbsorbed(Enemy attacker, int absorbed, int shieldBefore, int shieldAfter)
        {
            if (!IsSummoner || absorbed <= 0 || attacker == null || attacker.hp <= 0 || suStoneShieldPool <= 0) return;
            int stoneAbsorbed = Math.Min(suStoneShieldPool, absorbed);
            suStoneShieldPool -= stoneAbsorbed;

            if (Has(Skills.LivingBulwark) && suLivingBulwarkHitThisTurn.Add(attacker))
            {
                var source = suSummons.FirstOrDefault(s => s.kind == SummonKind.StoneTotem) ?? suSummons.FirstOrDefault();
                float pct = Skill(Skills.LivingBulwark) * SummonCategoryMultiplier(source);
                DealSummonDamage(attacker, pct, false, source);
            }

            if (suStoneShieldPool == 0 && shieldAfter == 0 && Has(Skills.ShatterWard))
            {
                var source = suSummons.FirstOrDefault(s => s.kind == SummonKind.StoneTotem) ?? suSummons.FirstOrDefault();
                float pct = Skill(Skills.ShatterWard) * SummonCategoryMultiplier(source);
                foreach (var e in enemies.Where(x => x.hp > 0).ToList())
                    DealSummonDamage(e, pct, true, source);
            }
        }

        void SummonerOnHealed(int adjusted, int restored, int overheal, bool fromHealingTotem)
        {
            if (!IsSummoner || !fromHealingTotem) return;

            if (Has(Skills.VerdantOvergrowth) && !suVerdantExtendUsedThisRound && suSummons.Count > 0)
            {
                suVerdantExtendUsedThisRound = true;
                foreach (var s in suSummons) s.duration++;
            }

            if (Has(Skills.BloodrootBloom))
            {
                int cap = Has(Skills.VerdantOvergrowth) ? 2 : 1;
                if (suBloomTriggersThisRound < cap)
                {
                    suBloomTriggersThisRound++;
                    if (overheal > 0)
                    {
                        int ohPct = Has(Skills.VerdantOvergrowth) ? Skill(Skills.VerdantOvergrowth) : Skill(Skills.BloodrootBloom, 1);
                        AddShieldRaw(Math.Max(1, overheal * ohPct / 100));
                    }
                    if (restored > 0)
                        AddShieldRaw(Math.Max(1, restored * Skill(Skills.BloodrootBloom) / 100));
                    if (suSummons.Count > 0)
                        PerformSummonAction(suSummons[0], 1f, allowEcho: false);
                }
            }
        }

        void SummonerOnEnemyDeath(Enemy dead, bool fromHeroAttack)
        {
            if (!IsSummoner) return;
            if (dead.sparkMarkTurns > 0 && Has(Skills.Sparkweave))
            {
                var next = enemies.FirstOrDefault(e => e.hp > 0 && e.sparkMarkTurns == 0) ?? enemies.FirstOrDefault(e => e.hp > 0);
                if (next != null) next.sparkMarkTurns = 2;
            }

            if (Has(Skills.Deathwatch) && suDeathwatchTriggersThisRound == 0 && suSummons.Count > 0)
            {
                suDeathwatchTriggersThisRound++;
                var oldest = suSummons[0];
                oldest.duration = Math.Min(oldest.baseDuration + 2, oldest.duration + 1);
                PerformSummonAction(oldest, Skill(Skills.Deathwatch) / 100f, allowEcho: false);
            }

            if (Has(Skills.GuidingSpirits) && suGuidingTriggersThisRound == 0)
            {
                suGuidingTriggersThisRound++;
                foreach (var s in suSummons.ToList())
                    PerformSummonAction(s, Skill(Skills.GuidingSpirits) / 100f, allowEcho: false);
                suPendingNextDurationBonus += 1;
            }
        }

        bool SummonerCheckLethal()
        {
            if (!IsSummoner || hero.hp > 0) return false;
            if (Has(Skills.CallOfTheAncients) && !suAncientsUsed && suSummons.Count > 0)
            {
                suAncientsUsed = true;
                var oldest = suSummons[0];
                suSummons.RemoveAt(0);
                hero.hp = Math.Max(1, hero.maxHp * Skill(Skills.CallOfTheAncients) / 100);
                FadeSummon(oldest, replaced: true);
                AddShieldPct(Skill(Skills.CallOfTheAncients, 1));
                int rDur = 3 + (Has(Skills.HuntingPack) ? 1 : 0);
                AddSummon(new SummonInstance { kind = SummonKind.RiteWolf, duration = rDur, baseDuration = rDur }, triggerArrival: true);
                log.Add("Call of the Ancients saves you!");
                return true;
            }
            return false;
        }
    }
}