namespace RogueBoard
{
    public class ClassDef
    {
        public string id, name, description;
        public Affinity affinity;
        public bool canShield;   // which item pool the class can use
    }

    // All playable classes. The active class will decide which skills a run can offer.
    // Skills for each class are listed in Skills.cs.
    public static class Classes
    {
        public static readonly ClassDef[] All =
        {
            new ClassDef { id = "shadowblade", name = "Shadowblade (Rogue)", affinity = Affinity.Agility,
                description = "Dodges, counters, bleeds, poisons and backstabs." },
            new ClassDef { id = "spellweaver", name = "Spellweaver", affinity = Affinity.Intellect, canShield = true,
                description = "Builds arcane stacks and unleashes lightning, fire and frost." },
            new ClassDef { id = "paladin", name = "Paladin (Strength)", affinity = Affinity.Strength, canShield = true,
                description = "Shields, holy fire and self-healing; turns defense and blocked blows into damage." },
            new ClassDef { id = "blade_charmer", name = "Blade Charmer", affinity = Affinity.Intellect, canShield = true,
                description = "Alternates conjured daggers and greataxe swings while orbiting blades strike." },
            new ClassDef { id = "duelist", name = "Duelist", affinity = Affinity.Agility, canShield = true,
                description = "Builds Focus, chains strikes and ripostes without an off-hand item." },
            new ClassDef { id = "summoner", name = "Summoner", affinity = Affinity.Intellect, canShield = true,
                description = "Commands spirit wolves and totems instead of attacking directly." }
        };

        public static bool CanShield(string classId) => Find(classId)?.canShield ?? false;

        public static string NormalizeId(string id) => id == "class_3" ? "paladin" : id;

        public static ClassDef Find(string id)
        {
            id = NormalizeId(id);
            foreach (var entry in All)
                if (entry.id == id) return entry;
            return null;
        }

        // The class for this id, or the first one if the id is missing or no longer exists.
        public static ClassDef OrDefault(string id) => Find(id) ?? All[0];
    }
}
