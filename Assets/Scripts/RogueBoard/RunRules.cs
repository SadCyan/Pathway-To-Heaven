using System;
using System.Collections.Generic;

namespace RogueBoard
{
    public class TurnResult
    {
        public int die1, die2;
        public int from, steps;
        public TurnLog log;
    }

    // All game rules. No UnityEngine code in here.
    public static partial class RunRules
    {
        // The lap new runs begin on. A checkpoint choice will go here later.
        public static int StartLap(MetaData meta) => 1;

        // The hero as a run would begin: base stats, essence upgrades and the worn gear.
        public static RunData NewHero(MetaData m, int startLap)
        {
            int hp = 120 + (int)Math.Round(HealthBonus(m.healthLevel), MidpointRounding.AwayFromZero);
            var run = new RunData
            {
                classId = Classes.OrDefault(m.activeClass).id,
                lap = Math.Max(1, startLap),
                gold = 50,
                hero = new HeroStats
                {
                    hp = hp,
                    maxHp = hp,
                    attack = 18 + (int)Math.Round(AttackBonus(m.attackLevel), MidpointRounding.AwayFromZero),
                    defense = 4 + (int)Math.Round(DefenseBonus(m.defenseLevel), MidpointRounding.AwayFromZero),
                    speed = 6
                }
            };
            Equipment.Apply(m, run, run.lap);
            return run;
        }

        static readonly int[] UpgradeTierCounts = { 5, 5, 10, 15, int.MaxValue };
        static readonly double[] HealthTierGains = { 8, 10, 12, 15, 18 };
        static readonly double[] AttackTierGains = { 1.5, 2.0, 2.5, 3.0, 3.5 };
        static readonly double[] DefenseTierGains = { 0.8, 1.0, 1.2, 1.5, 1.8 };

        static double CumulativeUpgradeBonus(int level, double[] gains)
        {
            int remaining = Math.Max(0, level);
            double total = 0;
            for (int tier = 0; tier < UpgradeTierCounts.Length && remaining > 0; tier++)
            {
                int count = Math.Min(remaining, UpgradeTierCounts[tier]);
                total += count * gains[tier];
                remaining -= count;
            }
            return total;
        }

        public static double HealthBonus(int level) => CumulativeUpgradeBonus(level, HealthTierGains);
        public static double AttackBonus(int level) => CumulativeUpgradeBonus(level, AttackTierGains);
        public static double DefenseBonus(int level) => CumulativeUpgradeBonus(level, DefenseTierGains);

        public static double HealthUpgradeGain(int currentLevel) => TierGain(currentLevel, HealthTierGains);
        public static double AttackUpgradeGain(int currentLevel) => TierGain(currentLevel, AttackTierGains);
        public static double DefenseUpgradeGain(int currentLevel) => TierGain(currentLevel, DefenseTierGains);

        static double TierGain(int currentLevel, double[] gains)
        {
            int level = Math.Max(0, currentLevel);
            for (int tier = 0; tier < UpgradeTierCounts.Length; tier++)
            {
                if (level < UpgradeTierCounts[tier]) return gains[tier];
                level -= UpgradeTierCounts[tier];
            }
            return gains[gains.Length - 1];
        }

        public static int UpgradeCost(int level)
        {
            int baseCost = 5 * (level + 1);
            double multiplier;
            if (level <= 5) multiplier = 0.25;
            else if (level <= 10) multiplier = 0.50;
            else if (level <= 20) multiplier = 0.75;
            else if (level <= 35) multiplier = 0.90;
            else multiplier = 1.00;
            return (int)Math.Round(baseCost * multiplier, MidpointRounding.AwayFromZero);
        }

        public static int LapEssenceReward(int lap)
        {
            int bonus;
            if (lap <= 5) bonus = 0;
            else if (lap <= 10) bonus = 1;
            else if (lap <= 20) bonus = 2;
            else if (lap <= 35) bonus = 3;
            else if (lap <= 50) bonus = 5;
            else if (lap <= 75) bonus = 8;
            else if (lap <= 100) bonus = 12;
            else if (lap <= 150) bonus = 18;
            else if (lap <= 200) bonus = 25;
            else if (lap <= 300) bonus = 35;
            else if (lap <= 450) bonus = 50;
            else if (lap <= 600) bonus = 70;
            else bonus = 100;
            return 2 + bonus;
        }

        public static double LapEssenceMultiplier(int lap)
        {
            if (lap <= 5) return 1.00;
            else if (lap <= 10) return 1.25;
            else if (lap <= 20) return 1.50;
            else if (lap <= 35) return 1.75;
            else if (lap <= 50) return 1.90;
            else return 2.00;
        }

        public static int ScaledEssenceReward(int baseEssence, int lap) =>
            (int)Math.Round(baseEssence * LapEssenceMultiplier(lap), MidpointRounding.AwayFromZero);

        public static void StartRun(SaveData save, int seed) => StartRun(save, seed, StartLap(save.meta));

        public static void StartRun(SaveData save, int seed, int startLap)
        {
            save.run = NewHero(save.meta, startLap);
            save.run.active = true;
            save.run.seed = seed;
            // Remember the level the permanent gear went in at.
            for (int i = 0; i < Equipment.SlotCount; i++)
            {
                var worn = Equipment.Find(save.run.gear[i]);
                if (worn == null || Equipment.IsSoulboundSlot(save.run, (Slot)i)) continue;
                var gear = GearPulls.Owned(save.meta, save.run.gear[i].Split('+')[0]);
                if (gear != null) gear.level = save.run.gearLevels[i];
            }
            save.run.levelsPending = 1;   // the run opens with a choice of 3 skills
            OfferSkills(save.run, new Random(unchecked(seed * 17)));
        }

        // Throws the run away. Nothing from it is kept, and permanent progress is untouched.
        public static void AbandonRun(SaveData save) => save.run = new RunData();

        // Predicts the final board destination of the full roll without mutating the run.
        // Intermediate stops such as the shop or Start are handled during movement, but
        // the Loaded Dice preview should show where all rolled steps ultimately lead.
        public static int PreviewDestination(RunData run, int steps)
        {
            return (run.position + steps) % BoardGenerator.Size;
        }

        public static TurnResult TakeTurn(SaveData save)
        {
            var run = save.run;
            run.turn++;
            // Seeded per turn, so closing the app can't be used to reroll.
            var rng = new Random(unchecked(run.seed * 31 + run.turn));

            var result = new TurnResult
            {
                die1 = rng.Next(1, 7),
                die2 = rng.Next(1, 7),
                from = run.position,
                log = new TurnLog(run)
            };
            if (run.nextRoll > 0)   // loaded dice
            {
                result.die1 = rng.Next(Math.Max(1, run.nextRoll - 6), Math.Min(6, run.nextRoll - 1) + 1);
                result.die2 = run.nextRoll - result.die1;
                run.nextRoll = 0;
            }
            result.steps = result.die1 + result.die2;
            result.log.Add($"Rolled {result.die1 + result.die2}.");

            Advance(save, result, result.steps, rng);
            return result;
        }

        // Moves up to the given distance, pausing at the shop or at Start on the way.
        static void Advance(SaveData save, TurnResult result, int steps, Random rng)
        {
            var run = save.run;
            int toStart = BoardGenerator.Size - run.position;
            int toShop = (BoardGenerator.ShopIndex - run.position + BoardGenerator.Size) % BoardGenerator.Size;
            run.stepsLeft = 0;
            result.steps = steps;

            if (toShop > 0 && toShop <= steps)
            {
                result.steps = toShop;
                run.position = BoardGenerator.ShopIndex;
                run.stepsLeft = steps - toShop;
                Shop.Open(run, run.stepsLeft == 0, new Random(unchecked(run.seed * 131 + run.turn)));
                result.log.Add(run.stepsLeft == 0 ? "You land on the shop." : "You stop by the shop.");
            }
            else if (steps >= toStart)
            {
                // Pause on Start. The rest of the move happens after the player picks a boost.
                result.steps = toStart;
                run.position = 0;
                run.stepsLeft = steps - toStart;
                if (Combat.IsBossLap(run.lap))
                {
                    // The reward for the lap is only earned by getting past the boss.
                    BossFight(save, rng, result.log);
                    if (CheckDefeat(save, result.log)) return;
                }
                run.boostPending = true;
                int reward = LapEssenceReward(run.lap);
                save.meta.essence += reward;
                save.meta.bestLap = Math.Max(save.meta.bestLap, run.lap);
                result.log.Add($"Lap {run.lap} complete! +{reward} essence.");
            }
            else if (steps > 0)
            {
                Move(save, steps, rng, result.log);
            }
        }

        static Random SecondLegRandom(RunData run) => new Random(unchecked(run.seed * 31 + run.turn + 100003));

        public static TurnResult LeaveShop(SaveData save)
        {
            var run = save.run;
            run.shopPending = false;
            bool blackMarket = run.blackMarket;
            run.blackMarket = false;
            run.blackMarketMarkup = 0;
            var result = new TurnResult { from = run.position, log = new TurnLog(run) };
            result.log.Add(blackMarket ? "You leave the black market." : "You leave the shop.");
            Advance(save, result, run.stepsLeft, SecondLegRandom(run));
            return result;
        }

        // Lap reward, choice 1. stat: 0 = max health, 1 = attack, 2 = defense
        public static TurnResult ChooseLapBoost(SaveData save, int stat)
        {
            var hero = save.run.hero;
            if (stat == 0) { hero.maxHp += 25; hero.hp += 25; }
            else if (stat == 1) hero.attack += 4;
            else hero.defense += 2;
            return FinishLap(save);
        }

        // Seeded by lap, so backing out of the menu can't reroll the choices.
        public static List<string> LapUpgradeOffers(RunData run) =>
            Skills.RollUpgrades(run, new Random(unchecked(run.seed * 71 + run.lap)));

        // Lap reward, choice 2: level up a skill already owned.
        public static TurnResult ChooseLapUpgrade(SaveData save, string skillId)
        {
            Skills.Learn(save.run, skillId);
            return FinishLap(save);
        }

        static TurnResult FinishLap(SaveData save)
        {
            var run = save.run;
            run.boostPending = false;
            int oldLap = run.lap;
            run.lap++;   // phase and zone derive from the new lap
            run.boosted.Clear();
            // The soulbound item levels up with the lap.
            var soulbound = Equipment.Find(run.soulboundId);
            if (soulbound != null) Equipment.SetLevel(run, soulbound.slot, run.lap);

            var result = new TurnResult { from = 0, log = new TurnLog(run) };
            result.log.Add("The board reshuffles.");
            if (!WorldRules.IsNight(oldLap) && WorldRules.IsNight(run.lap))
                result.log.Add("Night falls. Enemies act first and night creatures appear; gold and XP rewards rise.");
            else if (WorldRules.IsNight(oldLap) && !WorldRules.IsNight(run.lap))
                result.log.Add("Day breaks.");
            if (WorldRules.ZoneId(oldLap) != WorldRules.ZoneId(run.lap))
                result.log.Add(WorldRules.EnterZoneLine(run.lap));
            Advance(save, result, run.stepsLeft, SecondLegRandom(run));
            return result;
        }

        public static int XpNeeded(int level) => 20 + 10 * (level - 1);

        // Every enemy beaten is worth 10 XP. Each level gained raises all stats a little.
        static void GainXp(RunData run, int amount, Random rng, TurnLog log)
        {
            var hero = run.hero;
            run.xp += amount;
            while (run.xp >= XpNeeded(run.level))
            {
                run.xp -= XpNeeded(run.level);
                run.level++;
                run.levelsPending++;
                hero.maxHp += 8;
                hero.hp += 8;
                hero.attack++;
                hero.defense++;
                hero.speed++;
                log.Add($"Level {run.level}! All stats up.");
            }
            OfferSkills(run, rng);
        }

        // Puts up the next level-up choice, if one is owed. Saved, so it can't be rerolled.
        static void OfferSkills(RunData run, Random rng)
        {
            if (run.skillOffers == null) run.skillOffers = new List<string>();
            while (run.levelsPending > 0 && run.skillOffers.Count == 0)
            {
                run.skillOffers = Skills.RollOffers(run, rng);
                if (run.skillOffers.Count == 0) run.levelsPending--;   // nothing left to learn
            }
        }

        // Repairs stale/legacy offer state before it can open an empty level-up screen.
        // Boost spaces do not grant XP; they must never expose an unrelated empty picker.
        public static bool PrepareSkillOffers(RunData run)
        {
            if (run.skillOffers == null) run.skillOffers = new List<string>();
            int oldPending = run.levelsPending;
            string before = string.Join("|", run.skillOffers.ToArray());
            run.skillOffers.RemoveAll(id => !Skills.IsOfferEligible(run, id));
            if (run.levelsPending <= 0)
                run.skillOffers.Clear();
            else if (run.skillOffers.Count == 0)
                OfferSkills(run, new Random(unchecked(run.seed * 53 + run.turn * 7 + run.levelsPending + 1907)));
            return oldPending != run.levelsPending || before != string.Join("|", run.skillOffers.ToArray());
        }

        public static void ChooseSkill(SaveData save, string skillId)
        {
            var run = save.run;
            if (run.levelsPending <= 0 || run.skillOffers == null || !run.skillOffers.Contains(skillId)
                || !Skills.IsOfferEligible(run, skillId)) return;

            Skills.Learn(run, skillId);
            run.skillOffers.Clear();
            run.levelsPending--;
            OfferSkills(run, new Random(unchecked(run.seed * 53 + run.turn * 7 + run.levelsPending)));
        }

        static void Move(SaveData save, int steps, Random rng, TurnLog log)
        {
            var run = save.run;
            run.position += steps;
            var space = Board(run)[run.position];
            Resolve(save, space, rng, log);
            CheckDefeat(save, log);
        }

        // Ends the run if the hero has fallen.
        static bool CheckDefeat(SaveData save, TurnLog log)
        {
            var run = save.run;
            if (run.hero.hp > 0) return false;

            run.active = false;
            run.shopPending = false;
            run.pendingEvent = "";
            run.rewardItem = "";
            run.bossRewardPending = false;
            if (run.bossSkillOffers == null) run.bossSkillOffers = new List<string>();
            run.bossSkillOffers.Clear();
            run.keepPending = Equipment.Keepable(save).Count > 0;
            log.Add("You were defeated. Run over.");
            return true;
        }

        static void BossFight(SaveData save, Random rng, TurnLog log)
        {
            var run = save.run;
            log.boss = true;
            var enemies = Combat.BossFight(run.lap, rng);
            log.Add($"BOSS FIGHT! The {Combat.BossName} blocks the way.");
            if (!Combat.Fight(run, enemies, rng, log)) return;

            // PLACEHOLDER rewards.
            int gold = WorldRules.NightGold(run, ScaledGold(100, run.lap));
            run.gold += gold;
            int essence = ScaledEssenceReward(5, run.lap);
            save.meta.essence += essence;
            log.Add($"The {Combat.BossName} falls! +{gold} gold, +{essence} essence.");
            GainXp(run, WorldRules.NightBattleXp(run, 50 + 10 * (enemies.Count - 1)), rng, log);

            // Persist the choice before Advance marks the lap boost pending.
            run.bossSkillOffers = Skills.RollBossOffers(run, BossSkillRandom(run));
            run.bossRewardPending = true;
        }

        const int BossGearEpicChance = 85;
        const int BossGearLegendaryChance = 15;
        const int BossGearRandomSalt = 0x5B09;
        static Random BossSkillRandom(RunData run) => new Random(unchecked(run.seed * 397 ^ run.turn * 7919 ^ run.lap * 104729 ^ 0x39A7));
        static Random BossGearRandom(RunData run) => new Random(unchecked(run.seed * 613 ^ run.turn * 3571 ^ run.lap * 65537 ^ BossGearRandomSalt));

        public static void TakeBossSkill(SaveData save, string skillId)
        {
            var run = save.run;
            if (!run.bossRewardPending || run.bossSkillOffers == null || !run.bossSkillOffers.Contains(skillId)) return;
            var skill = Skills.Find(skillId);
            if (skill == null || !Skills.IsOfferEligible(run, skillId)) return;
            int before = Skills.Level(run, skillId);
            if (before >= skill.MaxLevel) return;

            Skills.Learn(run, skillId);
            run.bossRewardPending = false;
            run.bossSkillOffers.Clear();

            // A boss XP level-up may have offered this same skill. Remove it only if
            // the boss pick has now mastered it; refill only when no valid choices remain.
            if (run.skillOffers != null && Skills.Level(run, skillId) >= skill.MaxLevel)
            {
                run.skillOffers.RemoveAll(id => id == skillId || Skills.Find(id) == null
                    || Skills.Level(run, id) >= Skills.Find(id).MaxLevel);
                if (run.levelsPending > 0)
                {
                    var refill = new Random(unchecked(run.seed * 53 + run.turn * 7 + run.levelsPending + 901));
                    Skills.RefillOffers(run, run.skillOffers, refill);
                    if (run.skillOffers.Count == 0) OfferSkills(run, refill);
                }
            }
        }

        public static void TakeBossGear(SaveData save)
        {
            var run = save.run;
            if (!run.bossRewardPending) return;
            var rng = BossGearRandom(run);
            Rarity first = rng.Next(BossGearEpicChance + BossGearLegendaryChance) < BossGearEpicChance ? Rarity.Epic : Rarity.Legendary;
            Rarity second = first == Rarity.Epic ? Rarity.Legendary : Rarity.Epic;
            var pool = Equipment.Pool(first, run.classId);
            if (pool.Count == 0) pool = Equipment.Pool(second, run.classId);
            // Defensive fallback for future content packs with no Epic/Legendary item
            // for a class; normal game data always supplies at least one of those rarities.
            if (pool.Count == 0)
            {
                pool = new List<ItemDef>();
                foreach (Rarity rarity in Enum.GetValues(typeof(Rarity)))
                    pool.AddRange(Equipment.Pool(rarity, run.classId));
            }
            if (pool.Count == 0) return;

            var item = pool[rng.Next(pool.Count)];
            run.rewardItem = item.id;
            run.rewardLevel = Equipment.ClampLevel(run.lap);
            run.bossRewardPending = false;
            if (run.bossSkillOffers == null) run.bossSkillOffers = new List<string>();
            run.bossSkillOffers.Clear();
        }

        static void Resolve(SaveData save, SpaceType space, Random rng, TurnLog log)
        {
            var run = save.run;
            var hero = run.hero;

            switch (space)
            {
                case SpaceType.Battle:
                    log.Add("Battle!");
                    var enemies = Combat.RandomEnemies(run.lap, rng);
                    if (Combat.Fight(run, enemies, rng, log))
                    {
                        int gold = WorldRules.NightGold(run, ScaledGold(rng.Next(15, 31), run.lap));
                        run.gold += gold;
                        int essence = ScaledEssenceReward(1, run.lap);
                        save.meta.essence += essence;
                        log.Add($"Victory! +{gold} gold, +{essence} essence.");
                        GainXp(run, WorldRules.NightBattleXp(run, 10 * enemies.Count), rng, log);
                    }
                    break;

                case SpaceType.Chance:
                    Chance(save, rng, log);
                    break;

                case SpaceType.StatBoost:
                    Boost(run, rng, log);
                    break;

                case SpaceType.Rest:
                    int restored = Heal(run, hero.maxHp * 3 / 10);
                    log.Add(restored > 0
                        ? $"You rest and recover {restored} HP."
                        : "You rest, but you are already at full HP.");
                    break;

                case SpaceType.Treasure:
                    int treasure = WorldRules.NightGold(run, ScaledGold(40, run.lap));
                    run.gold += treasure;
                    log.Add($"Treasure! +{treasure} gold.");
                    break;
            }
        }

        static void Boost(RunData run, Random rng, TurnLog log)
        {
            var hero = run.hero;
            switch (rng.Next(3))
            {
                case 0: hero.attack += 3; log.Add("Boost: +3 attack."); break;
                case 1: hero.defense += 1; log.Add("Boost: +1 defense."); break;
                default: hero.maxHp += 15; hero.hp += 15; log.Add("Boost: +15 max HP."); break;
            }
            if (!WorldRules.IsNight(run.lap) || rng.Next(100) >= 20) return;
            var eligible = new List<Stat>();
            foreach (Stat stat in Enum.GetValues(typeof(Stat)))
                if (stat <= Stat.Counter && (stat != Stat.ShieldPower || Classes.CanShield(run.classId)))
                    eligible.Add(stat);
            if (eligible.Count == 0) return;
            Stat chosen = eligible[rng.Next(eligible.Count)];
            int amount = chosen == Stat.SecondStrike ? 15 : 10;
            if (run.bonusStats == null || run.bonusStats.Length != Equipment.StatCount)
                run.bonusStats = new int[Equipment.StatCount];
            run.bonusStats[(int)chosen] += amount;
            log.Add(chosen == Stat.SecondStrike ? "Night bonus: +1.5% 2nd hit." : $"Night bonus: +1% {Equipment.StatName(chosen)}.");
        }

        // 10% more gold for each lap after the first.
        static int ScaledGold(int amount, int lap) => (int)Math.Round(amount * (1f + 0.1f * (lap - 1)));

        public static int Heal(RunData run, int rawAmount)
        {
            if (run == null || run.hero == null || rawAmount <= 0) return 0;
            var hero = run.hero;
            int before = hero.hp;
            int adjusted = Equipment.Healing(run, rawAmount);
            hero.hp = Math.Min(hero.maxHp, hero.hp + adjusted);
            return hero.hp - before;
        }

        // stat: 0 = health, 1 = attack, 2 = defense
        public static void BuyUpgrade(MetaData meta, int stat)
        {
            int level = stat == 0 ? meta.healthLevel : stat == 1 ? meta.attackLevel : meta.defenseLevel;
            int cost = UpgradeCost(level);
            if (meta.essence < cost) return;

            meta.essence -= cost;
            if (stat == 0) meta.healthLevel++;
            else if (stat == 1) meta.attackLevel++;
            else meta.defenseLevel++;
        }
    }
}
