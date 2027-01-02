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
        public int readyRound;
        public float powerMult = 1f;
        public int killsThisRound;
        public int wolfKillsFight;
        public int harmonicStacks, chorusStacks;
        public bool isWolf => kind == SummonKind.FallbackWolf || kind == SummonKind.SpiritWolf || kind == SummonKind.RiteWolf;
        public bool isMinion => isWolf || kind == SummonKind.SparkWisp;
        public bool isTotem => kind == SummonKind.HealingTotem || kind == SummonKind.StoneTotem || kind == SummonKind.AvatarOfTheWild;
    }

    partial class Battle
    {
        bool IsSummoner => Classes.OrDefault(run.classId).id == "summoner";

        readonly List<SummonInstance> suSummons = new List<SummonInstance>();
        int suRotationIndex, suSummonActions, suSummonPhaseCount, suTotemActionCount;
        int suDeathwatchTriggersThisRound, suGuidingTriggersThisRound, suReapingTriggersThisRound;
        int suBloomTriggersThisRound, suRetaliationsThisRound, suWolfKillTriggersThisRound;
        int suStoneShieldPool, suPendingNextDurationBonus;
        float suPendingNextPowerBonus;
        bool suSoothingAuraActive, suVerdantExtendUsedThisRound;
        bool suAvatarResummoned, suAncientsUsed, suResolvingFade;
        SummonInstance suPendingTitanResummon;
        readonly HashSet<Enemy> suLivingBulwarkHitThisTurn = new HashSet<Enemy>();
        readonly HashSet<SummonInstance> suActedThisPhase = new HashSet<SummonInstance>();
        bool suInSummonPhase;
        bool IsSummonReady(SummonInstance s) => s != null && round >= s.readyRound;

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
            suTotemActionCount = 0;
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
            suPendingTitanResummon = null;
            suLivingBulwarkHitThisTurn.Clear();
            suActedThisPhase.Clear();
            suInSummonPhase = false;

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
                wolf.powerMult += Skill(Skills.FirstHowl, 1) / 100f;
                AddSummon(wolf, triggerArrival: true);
            }
        }

        void SummonerEndBattle() => SummonerStartBattle();

        void SummonerRoundStart()
        {
            if (!IsSummoner) return;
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
                // Empower the current board at round start; never grant extra actions.
                foreach (var summon in suSummons)
                    EmpowerSummon(summon, Skill(Skills.SpiritSovereign) / 100f);
            }
        }

        void SummonerRoundEnd()
        {
            // Reserved for end-of-round summon cleanup if later mechanics need it.
        }

        void SummonerHeroAction()
        {
            suSummonActions++;

            var learned = SummonRotationIds.Where(Has).ToList();
            SummonInstance summoned;

            if (learned.Count == 0)
            {
                summoned = new SummonInstance { kind = SummonKind.FallbackWolf, duration = 3, baseDuration = 3 };
                log.Add("No summons known yet. A Fallback Wolf appears to help you fight.");
            }
            else if (!learned.Any(IsDamageSummonSkill))
            {
                // All known summons are support totems with no damage — use fallback wolf
                summoned = new SummonInstance { kind = SummonKind.FallbackWolf, duration = 3, baseDuration = 3 };
                log.Add("You have no damage summons yet. A Fallback Wolf appears to help you fight.");
            }
            else
            {
                summoned = CreateSummonFromSkill(learned[suRotationIndex++ % learned.Count]);
            }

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
                // Convergence is a coordinated power spike, not a second set of actions.
                suPendingNextDurationBonus += 1;
                foreach (var summon in suSummons)
                    EmpowerSummon(summon, Skill(Skills.PrimalConvergence, 2) / 100f);
                log.Add("Primal Convergence empowers your active summons.");
            }
        }

        bool IsDamageSummonSkill(string id) => id == Skills.SparkWisp
            || id == Skills.CallSpiritWolf
            || id == Skills.RiteOfTheHunt;

        SummonInstance CreateSummonFromSkill(string id)
        {
            switch (id)
            {
                case Skills.SparkWisp:
                    return new SummonInstance { kind = SummonKind.SparkWisp, duration = 3, baseDuration = 3 };
                case Skills.HealingTotem:
                    return new SummonInstance { kind = SummonKind.HealingTotem, duration = 4, baseDuration = 4 };
                case Skills.StoneTotem:
                    int stoneDur = 4 + Skill(Skills.SturdyTotem);
                    return new SummonInstance { kind = SummonKind.StoneTotem, duration = stoneDur, baseDuration = stoneDur };
                case Skills.AvatarOfTheWild:
                    int dur = 5 + (Has(Skills.WorldTitan) ? Skill(Skills.WorldTitan, 1) : 0);
                    dur += Skill(Skills.EnduringWilds);
                    return new SummonInstance { kind = SummonKind.AvatarOfTheWild, duration = dur, baseDuration = dur };
                default:
                    int wDur = 4 + (Has(Skills.HuntingPack) ? 1 : 0);
                    return new SummonInstance { kind = SummonKind.SpiritWolf, duration = wDur, baseDuration = wDur };
            }
        }

        void AddSummon(SummonInstance s, bool triggerArrival)
        {
            s.readyRound = round + 1;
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
                s.powerMult = Math.Min(2.5f, s.powerMult + suPendingNextPowerBonus);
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

            // New summons are empowered, never granted additional activations.
            EmpowerSummon(s, Skill(Skills.EndlessHunger) / 100f);
            if (s.isTotem && Has(Skills.SpiritLink))
                foreach (var other in suSummons.Where(x => x != s && x.isTotem).ToList())
                    EmpowerSummon(other, Skill(Skills.SpiritLink) / 100f);
        }

        void SummonerPhase()
        {
            if (hero.hp <= 0 || !enemies.Any(e => e.hp > 0)) return;
            suSummonPhaseCount++;
            suSoothingAuraActive = false;
            suActedThisPhase.Clear();
            suInSummonPhase = true;

            try
            {
                // A summon receives exactly one activation in this phase. Any skill
                // that attempts to trigger another activation is converted to power,
                // duration, healing, shielding, or a direct one-off effect instead.
                var snapshot = suSummons.ToList();
                foreach (var s in snapshot)
                {
                    if (!suSummons.Contains(s) || !enemies.Any(e => e.hp > 0)) break;
                    if (!IsSummonReady(s)) continue;
                    s.killsThisRound = 0;

                    PerformSummonAction(s, 1f, allowEcho: true);

                    if (s.isWolf && Has(Skills.FeralChorus) && s.chorusStacks < 2 && suSummonPhaseCount % Skill(Skills.FeralChorus) == 0)
                    {
                        EmpowerSummon(s, Skill(Skills.FeralChorus, 1) / 100f);
                        s.chorusStacks++;
                    }

                    s.duration--;
                    if (s.duration <= 0)
                    {
                        suSummons.Remove(s);
                        FadeSummon(s, replaced: false);
                    }
                }
            }
            finally
            {
                suInSummonPhase = false;
                suActedThisPhase.Clear();
            }
        }

        void EmpowerSummon(SummonInstance summon, float bonus)
        {
            if (summon == null || bonus <= 0f) return;
            summon.powerMult = Math.Min(2.5f, summon.powerMult + bonus);
        }

        float SummonCategoryMultiplier(SummonInstance s)
        {
            float categoryMult = 1f;
            if (s == null) return categoryMult;
            if (s.isMinion) categoryMult += Skill(Skills.FeralBond) / 100f;
            if (s.isTotem) categoryMult += Skill(Skills.TotemMastery) / 100f;
            if (s.isTotem && Has(Skills.GrandChorus)) categoryMult += Skill(Skills.GrandChorus) / 100f;
            if (s.kind == SummonKind.SpiritWolf) categoryMult += Skill(Skills.AlphaWolf) / 100f;
            if (s.kind == SummonKind.RiteWolf) categoryMult += Skill(Skills.FeralHunt) / 100f;
            if (s.kind == SummonKind.SparkWisp) categoryMult += Skill(Skills.BlazingWisp) / 100f;
            if (s.kind == SummonKind.AvatarOfTheWild) categoryMult += Skill(Skills.PrimalFury) / 100f;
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
            if (!suInSummonPhase || !IsSummonReady(s) || !suActedThisPhase.Add(s)) return 0;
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
                        if (Has(Skills.Sparkweave) || Has(Skills.EchoingSpark))
                            e.sparkMarkTurns = 2 + Skill(Skills.EchoingSpark);
                    }
                    break;
                case SummonKind.HealingTotem:
                    result = Heal(Math.Max(1, (int)Math.Round(hero.attack * Skill(Skills.HealingTotem) * finalMult * (1f + Skill(Skills.SoothingTotem) / 100f) / 100f)), fromHealingTotem: true);
                    if (Has(Skills.RenewingTotem) && result > 0)
                        AddShieldRaw(Math.Max(1, result * Skill(Skills.RenewingTotem) / 100));
                    if (Has(Skills.SoothingAura)) suSoothingAuraActive = true;
                    break;
                case SummonKind.StoneTotem:
                    result = Math.Max(1, (int)Math.Round(hero.attack * Skill(Skills.StoneTotem) * finalMult * (1f + Skill(Skills.ReinforcedStone) / 100f) / 100f));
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

            if (s.isTotem && allowEcho)
            {
                suTotemActionCount++;
                if (Has(Skills.HarmonicCircle))
                    foreach (var other in suSummons.Where(x => x != s && x.isTotem && x.harmonicStacks < 2))
                    {
                        EmpowerSummon(other, Skill(Skills.HarmonicCircle) / 100f);
                        other.harmonicStacks++;
                    }
                if (Has(Skills.TotemConduit) && suTotemActionCount % Skill(Skills.TotemConduit) == 0)
                {
                    var nextTotem = suSummons.FirstOrDefault(x => x != s && x.isTotem);
                    if (nextTotem != null) EmpowerSummon(nextTotem, Skill(Skills.TotemConduit, 1) / 100f);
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
            if (source != null && source.kind == SummonKind.SpiritWolf && target.hp * 2 < target.maxHp)
                mult *= 1f + Skill(Skills.TwinHowl) / 100f + (Has(Skills.PackLeader) ? Skill(Skills.PackLeader) / 100f : 0f);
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
                    if (Has(Skills.HuntingPack))
                        if (source.wolfKillsFight <= 3) EmpowerSummon(source, Skill(Skills.HuntingPack) / 100f);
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
                EmpowerSummon(suSummons[0], Skill(Skills.UnbrokenCircle, 1) / 100f);
            }

            if (!suResolvingFade)
            {
                suResolvingFade = true;
                if (Has(Skills.SpiritAegis) && suSummons.Count > 0)
                    EmpowerSummon(suSummons[0], Skill(Skills.SpiritAegis) / 100f);

                if (Has(Skills.FuneralRites))
                {
                    suPendingNextPowerBonus += Skill(Skills.FuneralRites, 1) / 100f;
                }
                if (Has(Skills.EternalWake))
                {
                    AddShieldPct(Skill(Skills.EternalWake));
                    suPendingNextPowerBonus += Skill(Skills.EternalWake, 1) / 100f;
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
                if (avatar != null) EmpowerSummon(avatar, Skill(Skills.PrimalVessel, 1) / 100f);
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
                    AddShieldRaw(Math.Max(1, hero.attack * Skill(Skills.ElderWard) / 100));
                taken = reduced;
            }
            return taken;
        }

        void SummonerAfterEnemyHit(Enemy enemy, int healthDamage)
        {
            if (!IsSummoner || suSummons.Count == 0) return;
            var oldest = suSummons[0];
            if (!IsSummonReady(oldest)) return;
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
                        EmpowerSummon(suSummons[0], Skill(Skills.BloodrootBloom) / 100f);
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
                EmpowerSummon(oldest, Skill(Skills.Deathwatch) / 100f);
            }

            if (Has(Skills.GuidingSpirits) && suGuidingTriggersThisRound == 0)
            {
                suGuidingTriggersThisRound++;
                foreach (var s in suSummons)
                    EmpowerSummon(s, Skill(Skills.GuidingSpirits) / 100f);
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
