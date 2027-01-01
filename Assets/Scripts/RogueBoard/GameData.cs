using System;
using System.Collections.Generic;

namespace RogueBoard
{
    public enum SpaceType { Start, Battle, Chance, StatBoost, Rest, Shop, Treasure }

    [Serializable]
    public class HeroStats
    {
        public int hp, maxHp, attack, defense, speed;
    }

    [Serializable]
    public class ResearchRecord
    {
        public string id = "";
        public int level;
        public int progressBaseSeconds;
        public bool freeResume;
    }

    [Serializable]
    public class ResearchSlot
    {
        public string id = "";
        public long startUtcTicks;
        public long endUtcTicks;
        public int baseRemainingAtStart;
    }

    [Serializable]
    public class RunResearchState
    {
        public int vitalityLevel;
        public int mightLevel;
        public int fortitudeLevel;
        public int ascendanceLevel;
        public int bossStudyLevel;
        public int bossSlayerLevel;
    }

    // Permanent progress, kept between runs.
    [Serializable]
    public class OwnedGear
    {
        public string id;
        public int stars;
        public int dupes;   // collected toward the next star
        public int level = 1;   // item level it started its last run at; never shown in the menu
    }

    [Serializable]
    public class MetaData
    {
        public int essence;
        public int healthLevel, attackLevel, defenseLevel;
        public int bestLap;
        public List<string> soulbound = new List<string>();   // items kept for good
        public string carried;                               // the one taken into a run
        public List<OwnedGear> owned = new List<OwnedGear>();   // gear pulled with essence
        public string[] loadout = new string[6];             // owned gear worn at run start, per Slot
        public int smithingStones;                           // from breaking down gear
        public int[] slotLevels = new int[6];                // 0 or 1 = not upgraded
        public bool sortBySlot;                              // stash order
        public float gameSpeed = 1f;                         // 1.0 to 4.0
        public bool autoRoll;
        public string activeClass;                           // used by the next run
        public List<ResearchRecord> research = new List<ResearchRecord>();
        public ResearchSlot[] researchSlots = new ResearchSlot[0];
        public int essenceCarry;
        public int smithingStoneCarry;
        public long lastSeenUtcTicks;
        public bool researchCoachShown;
    }

    // The current run. Enough to resume exactly where the player left off.
    [Serializable]
    public class RunData
    {
        public bool active;
        public string classId;   // fixed when the run starts
        public int seed;
        public int turn;
        public int lap = 1;
        public int position;
        public int gold;
        public bool shopPending;
        public bool boostPending;   // waiting for the lap reward choice
        public bool bossRewardPending; // waiting for the boss skill-or-gear choice
        public List<string> bossSkillOffers = new List<string>(); // generated once on boss victory
        public int stepsLeft;       // rest of a move that was paused at Start
        public HeroStats hero = new HeroStats();
        public string[] gear = new string[6];   // what this run's stats include
        public int[] gearLevels = new int[6];   // item level of each
        public int[] slotLevels = new int[6];   // copied at run start, so stats stay consistent
        public List<ShopOffer> shopOffers = new List<ShopOffer>();
        public string shopNote;
        public bool potionSold;
        public bool blackMarket;
        public int blackMarketMarkup;
        public int shopStat;     // stat on sale: 0 = max HP, 1 = attack, 2 = defense
        public int shopBoosts;   // how many of it were bought this visit
        public int shopRerolls;  // rerolls taken this visit, so the next one costs more
        public bool shopCommitted; // gear or training bought this visit, so no more rerolls
        public string soulboundId;                       // soulbound item on this run
        public List<string> loot = new List<string>();    // gear picked up this run
        public List<int> lootLevels = new List<int>();   // item level of each, same order
        public bool keepPending;                         // defeated, choosing what to keep
        public int level = 1;
        public int xp;
        public int xpCarry;                              // hundredths of XP carried between gains
        public int levelsPending;                        // level-up choices still to make
        public List<SkillLevel> skills = new List<SkillLevel>();
        public List<string> skillOffers = new List<string>();   // the choices on screen
        public string pendingEvent = "";                 // chance event waiting for an answer
        public string rewardItem = "";                   // item won, waiting to be worn or sold
        public int rewardLevel;                          // and its item level
        public List<int> diceOptions = new List<int>();  // rolls offered by Loaded Dice
        public int nextRoll;                             // loaded roll, 0 = normal dice
        public int[] bonusStats = new int[Equipment.StatCount]; // tenths of a percentage point, indexed by Stat
        public int idolBattles;                          // battles left under the idol's curse
        public List<int> boosted = new List<int>();      // spaces an event turned into boosts
        public RunResearchState research = new RunResearchState();
    }

    [Serializable]
    public class SaveData
    {
        public MetaData meta = new MetaData();
        public RunData run = new RunData();
    }
}
