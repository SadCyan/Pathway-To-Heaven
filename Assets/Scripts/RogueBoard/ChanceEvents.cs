using System;
using System.Collections.Generic;

namespace RogueBoard
{
    // Chance spaces. Some events happen at once; others wait in run.pendingEvent for an answer.
    public static partial class RunRules
    {
        public const int BlackMarketChancePercent = 5;
        public const string LoadedDice = "loaded_dice", BloodAltar = "blood_altar", Gambler = "gambler",
            CursedIdol = "cursed_idol", Bounty = "bounty";

        // PLACEHOLDER numbers.
        const int DummyXp = 15, DummyXpPerLap = 5, CacheEssence = 3, ShiftCount = 3;
        const int AltarHpPercent = 25, AltarAttackPercent = 10;
        const int BetGold = 30, IdolGold = 100, IdolBattles = 3, BountyFirstLap = 3;
        const int TrapMinPercent = 5, TrapMaxPercent = 15, TrapMaxOfCurrentPercent = 50;   // of max HP, max HP, current HP
        const int HealerMinPercent = 10, HealerMaxPercent = 25;                             // of max HP
        const double HealerLowHpBias = 2.0;

        // Instant events come up a little more often, so runs don't stop too much.
        const int InstantWeight = 3, ChoiceWeight = 2;

        // The board for this lap, including spaces changed by events.
        public static SpaceType[] Board(RunData run)
        {
            var board = BoardGenerator.Generate(run.seed, run.lap);
            foreach (var index in run.boosted) board[index] = SpaceType.StatBoost;
            return board;
        }

        // Something is waiting for the player, so no rolling.
        public static bool Waiting(RunData run) =>
            run.shopPending || run.bossRewardPending || run.boostPending || !string.IsNullOrEmpty(run.pendingEvent)
            || !string.IsNullOrEmpty(run.rewardItem) || (run.skillOffers != null && run.skillOffers.Count > 0);

        public static int Bet(RunData run) => ScaledGold(BetGold, run.lap);
        public static int IdolPayout(RunData run) => WorldRules.NightGold(run, ScaledGold(IdolGold, run.lap));
        public static int AltarCost(RunData run) => run.hero.maxHp * AltarHpPercent / 100;
        public static int AltarAttack(RunData run) => Math.Max(1, run.hero.attack * AltarAttackPercent / 100);
        public static int SellPrice(RunData run, ItemDef item) => WorldRules.NightGold(run, ScaledGold(Shop.BasePrice(item.rarity) / 2, run.lap));

        // Battle and chance spaces still ahead on this lap.
        static List<int> Ahead(RunData run)
        {
            var board = Board(run);
            var list = new List<int>();
            for (int i = run.position + 1; i < board.Length && list.Count < ShiftCount; i++)
                if (board[i] == SpaceType.Battle || board[i] == SpaceType.Chance) list.Add(i);
            return list;
        }

        static void Chance(SaveData save, Random rng, TurnLog log)
        {
            var run = save.run;
            if (WorldRules.IsNight(run.lap) && rng.Next(100) < BlackMarketChancePercent)
            {
                Shop.OpenBlackMarket(run, rng);
                log.Add("Chance Space: You find a black market.");
                return;
            }
            var events = new List<Action>();
            void Instant(Action action) { for (int i = 0; i < InstantWeight; i++) events.Add(action); }
            void Choice(string id)
            {
                for (int i = 0; i < ChoiceWeight; i++)
                    events.Add(() => Offer(run, id, rng, log));
            }

            Instant(() =>
            {
                int purse = WorldRules.NightGold(run, ScaledGold(35, run.lap));
                run.gold += purse;
                log.Add($"Chance Space: You find a purse. +{purse} gold.");
            });
            Instant(() => Healer(run, rng, log));
            Instant(() => Trap(run, rng, log));
            Instant(() =>
            {
                int lost = Math.Min(run.gold, 20);
                run.gold -= lost;
                log.Add($"Chance Space: A pickpocket takes {lost} gold.");
            });
            Instant(() =>
            {
                int xp = ResearchRules.GainXp(save.meta, run, DummyXp + DummyXpPerLap * run.lap);
                log.Add($"Chance Space: A training dummy. +{xp} XP.");
                ApplyLevelUps(run, rng, log);
            });
            Instant(() =>
            {
                int essence = ScaledEssenceReward(CacheEssence, run.lap);
                save.meta.essence += essence;
                log.Add($"Chance Space: An essence cache. +{essence} essence.");
            });
            Instant(() => Ambush(save, rng, log));

            var ahead = Ahead(run);
            if (ahead.Count > 0)
                Instant(() =>
                {
                    run.boosted.AddRange(ahead);
                    log.Add($"Chance Space: The ground shifts. {ahead.Count} spaces ahead become boosts.");
                });

            Choice(LoadedDice);
            if (run.hero.hp > AltarCost(run)) Choice(BloodAltar);
            if (run.gold >= Bet(run)) Choice(Gambler);
            if (run.idolBattles == 0) Choice(CursedIdol);
            if (run.lap >= BountyFirstLap) Choice(Bounty);

            events[rng.Next(events.Count)]();
        }

        // Heals a share of max HP, more likely to be a big share the more hurt the hero is.
        static void Healer(RunData run, Random rng, TurnLog log)
        {
            var hero = run.hero;
            double missing = 1.0 - (double)hero.hp / hero.maxHp;
            double roll = 1.0 - Math.Pow(1.0 - rng.NextDouble(), 1.0 + HealerLowHpBias * missing);
            double percent = HealerMinPercent + roll * (HealerMaxPercent - HealerMinPercent);
            int rawHeal = (int)Math.Floor(hero.maxHp * percent / 100.0);
            int restored = Heal(run, rawHeal);
            log.Add(restored > 0
                ? $"Chance Space: A healer helps you. +{restored} HP."
                : "Chance Space: a healer finds no wounds to mend.");
        }

        // Takes a share of max HP, but never more than half of what the hero has left.
        static void Trap(RunData run, Random rng, TurnLog log)
        {
            var hero = run.hero;
            int percent = rng.Next(TrapMinPercent, TrapMaxPercent + 1);
            int damage = Math.Min(hero.maxHp * percent / 100, hero.hp * TrapMaxOfCurrentPercent / 100);
            hero.hp -= damage;
            log.Add(damage > 0
                ? $"Chance Space: A trap springs. -{damage} HP."
                : "Chance Space: On the brink of death, you narrowly avoid the trap that would have ended your run.");
        }

        static void Offer(RunData run, string id, Random rng, TurnLog log)
        {
            run.pendingEvent = id;
            if (id == LoadedDice)
            {
                run.diceOptions.Clear();
                while (run.diceOptions.Count < 3)
                {
                    int value = rng.Next(2, 13);
                    if (!run.diceOptions.Contains(value)) run.diceOptions.Add(value);
                }
                run.diceOptions.Sort();
            }
            log.Add("Chance Space: Something catches your eye...");
        }

        // A fight where the enemies go first, worth double gold.
        static void Ambush(SaveData save, Random rng, TurnLog log)
        {
            var run = save.run;
            log.Add("Chance Space: An ambush!");
            var enemies = Combat.RandomEnemies(run.lap, rng);
            if (!Combat.Fight(run, enemies, rng, log, ambush: true)) return;

            int gold = WorldRules.NightGold(run, ScaledGold(rng.Next(15, 31), run.lap) * 2);
            run.gold += gold;
            int essence = ScaledEssenceReward(1, run.lap);
            save.meta.essence += essence;
            log.Add($"Chance Space: Victory! +{gold} gold, +{essence} essence.");
            GainXp(save, WorldRules.NightBattleXp(run, 10 * enemies.Count), rng, log);
        }

        // Answers the waiting event. value is the chosen roll for Loaded Dice.
        public static TurnResult AnswerEvent(SaveData save, bool accept, int value = 0)
        {
            var run = save.run;
            string id = run.pendingEvent;
            run.pendingEvent = "";

            var rng = new Random(unchecked(run.seed * 31 + run.turn + 200003));
            var result = new TurnResult { from = run.position, log = new TurnLog(run) };
            var log = result.log;

            if (!accept)
            {
                log.Add("Chance Space: You walk on.");
                return result;
            }

            switch (id)
            {
                case LoadedDice:
                    run.nextRoll = value;
                    log.Add($"Chance Space: The dice are loaded. Your next roll is {value}.");
                    break;

                case BloodAltar:
                    int cost = AltarCost(run), gain = AltarAttack(run);
                    run.hero.hp = Math.Max(1, run.hero.hp - cost);
                    run.hero.attack += gain;
                    log.Add($"Chance Space: You bleed on the altar. -{cost} HP, +{gain} attack.");
                    break;

                case Gambler:
                    int bet = Bet(run), die = rng.Next(1, 7);
                    bool won = die >= 4;
                    int winnings = WorldRules.NightGold(run, bet);
                    run.gold += won ? winnings : -Math.Min(run.gold, bet);
                    log.Add("Chance Space: The gambler rolls...");
                    log.Add("Chance Space: " + (won ? $"A {die}! You win {winnings} gold." : $"A {die}. You lose {bet} gold."));
                    break;

                case CursedIdol:
                    int gold = IdolPayout(run);
                    run.gold += gold;
                    run.idolBattles = IdolBattles;
                    log.Add($"Chance Space: You take the idol's gold. +{gold} gold.");
                    log.Add($"Chance Space: Your next {IdolBattles} battles have tougher enemies.");
                    break;

                case Bounty:
                    FightBounty(save, rng, log);
                    break;
            }
            return result;
        }

        static void FightBounty(SaveData save, Random rng, TurnLog log)
        {
            var run = save.run;
            log.Add("Chance Space: You take the bounty!");
            var enemies = Combat.Elite(run.lap, rng);
            if (!Combat.Fight(run, enemies, rng, log))
            {
                CheckDefeat(save, log);
                return;
            }

            var rarity = Shop.RollBetter(run.lap, rng);
            var pool = Equipment.Pool(rarity, run.classId);
            var item = pool[rng.Next(pool.Count)];
            run.rewardItem = item.id;
            run.rewardLevel = Equipment.ClampLevel(run.lap);
            int essence = ScaledEssenceReward(1, run.lap);
            save.meta.essence += essence;
            log.Add($"Chance Space: Bounty claimed! You receive {item.Title} (+{essence} essence).");
            GainXp(save, WorldRules.NightBattleXp(run, 20), rng, log);
        }

        // Wear the item that was won, or sell it.
        public static void TakeReward(SaveData save, bool equip)
        {
            var run = save.run;
            var item = Equipment.Find(run.rewardItem);
            run.rewardItem = "";
            if (item == null) return;

            if (equip)
            {
                if (Equipment.CanUse(item, run.classId))
                    Equipment.Wear(run, item, run.rewardLevel);
                Equipment.AddLoot(run, item.id, run.rewardLevel);
            }
            else run.gold += SellPrice(run, item);
        }
    }
}
