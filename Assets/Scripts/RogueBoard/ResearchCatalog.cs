using System;
using System.Collections.Generic;

namespace RogueBoard
{
    public enum ResearchCategory { Essential, Power, Prosperity, Trials }
    public enum ResearchCurveKind { Standard, Tutorial100, NonTutorial100 }

    public sealed class ResearchDef
    {
        public readonly string id;
        public readonly string name;
        public readonly ResearchCategory category;
        public readonly string summary;
        public readonly int unlockLap;
        public readonly int maxLevel;
        public readonly double baseCost;
        public readonly double baseMinutes;
        public readonly double costGrowth;
        public readonly double timeGrowth;
        public readonly ResearchCurveKind curveKind;
        public readonly string[] prerequisiteIds;
        public readonly int prerequisiteLevel;

        public ResearchDef(string id, string name, ResearchCategory category, string summary,
            int unlockLap, int maxLevel, double baseCost, double baseMinutes,
            double costGrowth, double timeGrowth,
            ResearchCurveKind curveKind = ResearchCurveKind.Standard,
            string[] prerequisiteIds = null, int prerequisiteLevel = 0)
        {
            this.id = id;
            this.name = name;
            this.category = category;
            this.summary = summary;
            this.unlockLap = unlockLap;
            this.maxLevel = maxLevel;
            this.baseCost = baseCost;
            this.baseMinutes = baseMinutes;
            this.costGrowth = costGrowth;
            this.timeGrowth = timeGrowth;
            this.curveKind = curveKind;
            this.prerequisiteIds = prerequisiteIds ?? Array.Empty<string>();
            this.prerequisiteLevel = prerequisiteLevel;
        }
    }

    public static class ResearchCatalog
    {
        public const string Scholarship = "scholarship";
        public const string FrugalMethods = "frugal_methods";
        public const string Vitality = "vitality";
        public const string Might = "might";
        public const string Fortitude = "fortitude";
        public const string Ascendance = "ascendance";
        public const string EssenceAffinity = "essence_affinity";
        public const string XpGain = "xp_gain";
        public const string EfficientHp = "efficient_hp";
        public const string EfficientAtk = "efficient_atk";
        public const string EfficientDef = "efficient_def";
        public const string SmithingYield = "smithing_yield";
        public const string SmithingCost = "smithing_cost";
        public const string BossStudy = "boss_study";
        public const string BossSlayer = "boss_slayer";

        public const double Growth100Cost = 1.2526344597;
        public const double Growth100Time = 1.1664600183;

        static readonly string[] CorePowerIds = { Vitality, Might, Fortitude };

        public static readonly IReadOnlyList<ResearchDef> All = new[]
        {
            // Essential
            new ResearchDef(Scholarship, "Scholarship", ResearchCategory.Essential,
                "+1% research speed", 21, 100, 20, 5, Growth100Cost, Growth100Time, ResearchCurveKind.NonTutorial100),
            new ResearchDef(FrugalMethods, "Frugal Methods", ResearchCategory.Essential,
                "-1% research essence cost", 21, 50, 80, 24, 1.05, 1.05),

            // Power
            new ResearchDef(Vitality, "Vitality", ResearchCategory.Power,
                "+0.5% total HP", 7, 100, 10, 5, Growth100Cost, Growth100Time, ResearchCurveKind.Tutorial100),
            new ResearchDef(Might, "Might", ResearchCategory.Power,
                "+0.5% total ATK", 7, 100, 10, 5, Growth100Cost, Growth100Time, ResearchCurveKind.Tutorial100),
            new ResearchDef(Fortitude, "Fortitude", ResearchCategory.Power,
                "+0.5% total DEF", 7, 100, 10, 5, Growth100Cost, Growth100Time, ResearchCurveKind.Tutorial100),
            new ResearchDef(Ascendance, "Ascendance", ResearchCategory.Power,
                "+2% to all three essence stat bonuses", 420, 10, 50000, 4 * 1440 + 18 * 60, 1.50, 1.25,
                ResearchCurveKind.Standard, CorePowerIds, 5),

            // Prosperity
            new ResearchDef(EssenceAffinity, "Essence Affinity", ResearchCategory.Prosperity,
                "+2% essence from all sources", 21, 25, 250, 44, 1.10, 1.10),
            new ResearchDef(XpGain, "XP Gain", ResearchCategory.Prosperity,
                "+1% XP gained", 21, 100, 20, 5, Growth100Cost, Growth100Time, ResearchCurveKind.NonTutorial100),
            new ResearchDef(SmithingYield, "Smithing Yield", ResearchCategory.Prosperity,
                "+2.5% Smithing Stones from break-down", 35, 100, 20, 5, Growth100Cost, Growth100Time, ResearchCurveKind.NonTutorial100),
            new ResearchDef(SmithingCost, "Smithing Cost", ResearchCategory.Prosperity,
                "-0.5% Smithing Stone slot-upgrade cost", 35, 100, 20, 5, Growth100Cost, Growth100Time, ResearchCurveKind.NonTutorial100),
            new ResearchDef(EfficientHp, "Efficient HP Training", ResearchCategory.Prosperity,
                "-0.5% HP essence-upgrade cost", 63, 100, 20, 5, Growth100Cost, Growth100Time, ResearchCurveKind.NonTutorial100),
            new ResearchDef(EfficientAtk, "Efficient Attack Training", ResearchCategory.Prosperity,
                "-0.5% ATK essence-upgrade cost", 63, 100, 20, 5, Growth100Cost, Growth100Time, ResearchCurveKind.NonTutorial100),
            new ResearchDef(EfficientDef, "Efficient Defense Training", ResearchCategory.Prosperity,
                "-0.5% DEF essence-upgrade cost", 63, 100, 20, 5, Growth100Cost, Growth100Time, ResearchCurveKind.NonTutorial100),

            // Trials
            new ResearchDef(BossStudy, "Boss Study", ResearchCategory.Trials,
                "Boss -2% HP and -1% ATK", 84, 10, 5000, 24 * 60 + 29, 1.50, 1.40),
            new ResearchDef(BossSlayer, "Boss Slayer", ResearchCategory.Trials,
                "+1% damage to bosses", 210, 25, 700, 102, 1.10, 1.10)
        };

        public static ResearchDef Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < All.Count; i++)
                if (All[i].id == id) return All[i];
            return null;
        }

        public static double TaperedGrowth(double baseGrowth, int level)
        {
            int tier = Math.Max(0, (level - 1) / 10);
            return 1.0 + (baseGrowth - 1.0) * Math.Pow(0.6, tier);
        }

        static readonly double[] TutorialCosts = { 10, 20, 35, 60, 90 };
        static readonly double[] TutorialSeconds = { 300, 480, 720, 1020, 1500 };

        static readonly double[] NonTutorialCosts = { 20.0, 33.3, 53.25, 86.5, 126.4 };
        static readonly double[] NonTutorialSeconds = { 300.0, 539.0, 859.0, 1258.0, 1896.0 };

        public static void RawLevelValues(ResearchDef def, int level, out double rawCost, out double rawSeconds)
        {
            int n = Math.Max(1, level);
            if (def.curveKind == ResearchCurveKind.Tutorial100)
            {
                Compute100Curve(n, TutorialCosts, TutorialSeconds, 30.0, 480.0, out rawCost, out rawSeconds);
                return;
            }
            if (def.curveKind == ResearchCurveKind.NonTutorial100)
            {
                Compute100Curve(n, NonTutorialCosts, NonTutorialSeconds, 39.9, 638.4, out rawCost, out rawSeconds);
                return;
            }

            double cost = def.baseCost;
            double secs = def.baseMinutes * 60.0;
            if (n == 1)
            {
                rawCost = cost;
                rawSeconds = secs;
                return;
            }

            double cInc = def.baseCost * (def.costGrowth - 1.0);
            double tInc = def.baseMinutes * 60.0 * (def.timeGrowth - 1.0);
            cost += cInc;
            secs += tInc;

            for (int step = 3; step <= n; step++)
            {
                cInc *= TaperedGrowth(def.costGrowth, step);
                tInc *= TaperedGrowth(def.timeGrowth, step);
                cost += cInc;
                secs += tInc;
            }

            rawCost = cost;
            rawSeconds = secs;
        }

        static void Compute100Curve(int n, double[] costs, double[] secs,
            double incCostAt5, double incSecAt5, out double rawCost, out double rawSeconds)
        {
            if (n <= 5)
            {
                rawCost = costs[n - 1];
                rawSeconds = secs[n - 1];
                return;
            }

            double c = costs[4];
            double s = secs[4];
            double cInc = incCostAt5;
            double sInc = incSecAt5;

            for (int step = 6; step <= n; step++)
            {
                cInc *= TaperedGrowth(Growth100Cost, step);
                sInc *= TaperedGrowth(Growth100Time, step);
                c += cInc;
                s += sInc;
            }

            rawCost = c;
            rawSeconds = s;
        }
    }
}
