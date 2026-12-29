namespace RogueBoard
{
    // All world phase and zone state is derived from the saved lap.
    public static class WorldRules
    {
        public struct ZoneDef
        {
            public readonly string id, name;
            public ZoneDef(string id, string name) { this.id = id; this.name = name; }
        }

        static readonly ZoneDef[] Zones =
        {
            new ZoneDef("forest", "Forest"),
            new ZoneDef("rocky_outcrop", "Rocky Outcrop")
        };

        public const int DayLaps = 4, NightLaps = 3, CycleLength = 7;
        public const int CyclesPerZone = 3, LapsPerZone = CycleLength * CyclesPerZone;

        public static int LapInCycle(int lap) => ((SafeLap(lap) - 1) % CycleLength) + 1;
        public static bool IsNight(int lap) => LapInCycle(lap) > DayLaps;
        public static int CycleInZone(int lap) => ((SafeLap(lap) - 1) % LapsPerZone) / CycleLength + 1;
        public static int ZoneIndex(int lap) => (SafeLap(lap) - 1) / LapsPerZone + 1;
        public static int ZoneId(int lap) => (SafeLap(lap) - 1) / LapsPerZone;
        public static int LapInZone(int lap) => (SafeLap(lap) - 1) % LapsPerZone + 1;
        public static int PhaseStep(int lap) => IsNight(lap) ? LapInCycle(lap) - DayLaps : LapInCycle(lap);
        public static int PhaseLength(int lap) => IsNight(lap) ? NightLaps : DayLaps;
        public static string PhaseLabel(int lap) => IsNight(lap) ? "Night" : "Day";
        public static string ZoneName(int lap)
        {
            int zone = ZoneId(lap);
            return zone < Zones.Length ? Zones[zone].name : "Zone " + ZoneIndex(lap);
        }
        public static string EnterZoneLine(int lap) => ZoneId(lap) == 1 ? "You enter the Rocky Outcrop." : "You enter Zone " + ZoneIndex(lap) + ".";
        public static int NightBattleXp(RunData run, int amount) => IsNight(run?.lap ?? 1) ? (int)System.Math.Round(amount * 1.33, System.MidpointRounding.AwayFromZero) : amount;
        public static int NightGold(RunData run, int amount) => IsNight(run?.lap ?? 1) ? (int)System.Math.Round(amount * 1.20, System.MidpointRounding.AwayFromZero) : amount;
        static int SafeLap(int lap) => System.Math.Max(1, lap);
    }
}
