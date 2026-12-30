using System;
using System.Collections.Generic;

namespace RogueBoard
{
    [Serializable]
    public class SkillLevel
    {
        public string id;
        public int level;
    }

    public class SkillDef
    {
        public string id, name, classId;
        public int[] first, second, third;   // the numbers, one entry per level
        public int tier = 1;
        public string[] requiresMaxed;
        public string text;                  // {0} {1} {2} are replaced with them
        public string[] requires;            // only offered once one of these is owned
        public string modifies;              // base skill name, for modifiers
        public string[] needs;               // only offered once all of these are owned
        public int trigger = -1;             // which number is a trigger chance: 0, 1 or 2; -1 none

        // Text colors for trigger chances and capped values.
        public const string BaseColor = "#B8B8C4", BonusColor = "#FFE45C";
        public const int MaxTrigger = 100;

        public static string Highlight(string words) => $"<color={BonusColor}>{words}</color>";

        public int MaxLevel => first.Length;

        // bonus is the hero's trigger chance bonus; it only changes a skill with a trigger chance.
        // The result uses rich text.
        public string Describe(int level, int bonus = 0)
        {
            var numbers = new object[] { At(first, level), At(second, level), At(third, level) };
            string template = text;
            if (trigger >= 0)
            {
                // The chance brings its own percent sign, so take the one in the text away.
                template = template.Replace("{" + trigger + "}%", "{" + trigger + "}");
                numbers[trigger] = Chance((int)numbers[trigger], bonus);
            }
            return string.Format(template, numbers).Replace(" (+0% damage)", "");
        }

        static string Chance(int chance, int bonus)
        {
            int total = Math.Min(MaxTrigger, chance + bonus);
            string shown = total >= MaxTrigger ? Highlight($"{total}%") : $"{total}%";
            if (bonus <= 0) return shown;
            return $"{shown} (<color={BaseColor}>{chance}%</color> + {Highlight($"{bonus}%")})";
        }

        public static int At(int[] values, int level) => values == null ? 0 : values[level - 1];
    }

    // Every class skill, plus the rules for learning them. Numbers live here.
    public static class Skills
    {
        public const string Afterimage = "afterimage", Opportunity = "opportunity", Backstab = "backstab",
            Vanish = "vanish", ShadowStep = "shadow_step", Poison = "poison_blade", Instinct = "instinct",
            Smoke = "smoke_bomb", Evasion = "evasion", DeathMark = "death_mark";

        // Modifiers: each one changes a base skill and needs it first.
        public const string PhantomForm = "phantom_form", MirrorStrike = "mirror_strike",
            VenomousEdge = "venomous_edge", Hemorrhage = "hemorrhage", Precision = "precision",
            ShadowPiercer = "shadow_piercer", EvasionBurst = "evasion_burst", GhostStep = "ghost_step",
            SilentStrike = "silent_strike", ToxicMastery = "toxic_mastery", CorrosiveVenom = "corrosive_venom",
            TargetWeakness = "target_weakness", SmokeMastery = "smoke_mastery", PerfectDodge = "perfect_dodge",
            ChainAssassination = "chain_assassination", CascadingDeath = "cascading_death";

        // Spellweaver
        public const string Buildup = "buildup", ChainLightning = "chain_lightning", FrostNova = "frost_nova",
            Overcharge = "overcharge", ArcaneShield = "arcane_shield", Fireball = "fireball",
            ManaSiphon = "mana_siphon", Intelligence = "intelligence", Telekinesis = "telekinesis",
            ElementalSurge = "elemental_surge";
        public const string ManaSurge = "mana_surge", ArcaneMastery = "arcane_mastery",
            Electrocute = "electrocute", LightningStorm = "lightning_storm", Permafrost = "permafrost",
            PowerSurge = "surge", CriticalOverload = "critical_overload", ReinforcedShield = "reinforced_shield",
            Inferno = "inferno", FlameMastery = "flame_mastery", VampiricTouch = "vampiric_touch",
            Resonance = "resonance", GravityWell = "gravity_well", ForceField = "force_field",
            ElementalMastery = "elemental_mastery", Prismatic = "prismatic";

        // Paladin
        public const string SacredShield = "sacred_shield", LayOnHands = "lay_on_hands",
            CrusaderSmite = "crusaders_smite", Consecration = "consecration", AegisFaith = "aegis_of_faith",
            Retribution = "retribution", DevoutStrike = "devout_strike", RadiantWard = "radiant_ward",
            Judgment = "judgment", AvatarLight = "avatar_of_light";
        public const string Sanctuary = "sanctuary", FaithfulAegis = "faithful_aegis",
            DivineGrace = "divine_grace", TenderMercy = "tender_mercy", Zealotry = "zealotry",
            RadiantEdge = "radiant_edge", HallowedGround = "hallowed_ground", SacredRenewal = "sacred_renewal",
            Steadfast = "steadfast", VengefulLight = "vengeful_light", WrathfulShield = "wrathful_shield",
            Fervor = "fervor", BlessedVigor = "blessed_vigor", BrilliantWard = "brilliant_ward",
            FinalVerdict = "final_verdict", WeightOfLaw = "weight_of_law",
            Dawnbringer = "dawnbringer", SecondDawn = "second_dawn";

        static readonly string[] DodgeSources = { Afterimage, Vanish };

        // Each row of numbers is one value across the levels.
        // PLACEHOLDER: where the chart only gave rank 1 (Afterimage, Backstab, Vanish, Death Mark and
        // the two-rank modifiers), the later ranks are stand-ins.
        public static readonly SkillDef[] All =
        {
            Skill(Afterimage, "Afterimage", "{0}% to dodge, then counter for {1}% damage", null,
                new[] { 28, 38 }, new[] { 120, 140 }),
            Trigger(Skill(Opportunity, "Opportunity Strike", "{0}% to Bleed: {1}% of attack per turn, 3 turns", null,
                new[] { 30, 35, 40, 45 }, new[] { 10, 12, 14, 16 }), 0),
            Skill(Backstab, "Backstab", "First attack each turn: {0}% to crit for {1}% damage", null,
                new[] { 80, 90, 100 }, new[] { 275, 275, 275 }),
            Skill(Vanish, "Vanish", "Below {0}% HP: dodge the next {1} attacks, once per battle", null,
                new[] { 60, 60 }, new[] { 2, 3 }),
            Skill(ShadowStep, "Shadow Step", "After a dodge, next attack deals +{0}%", DodgeSources,
                new[] { 35, 50, 70, 90 }),
            Trigger(Skill(Poison, "Poison Blade", "{0}% to poison: {1}% of max HP per turn, {2} turns", null,
                new[] { 30, 35, 40, 50 }, new[] { 12, 14, 16, 18 }, new[] { 2, 3, 3, 3 }), 0),
            Skill(Instinct, "Assassin's Instinct", "Enemies below {0}% HP take {1}% more damage", null,
                new[] { 60, 60, 60 }, new[] { 40, 55, 75 }),
            Trigger(Skill(Smoke, "Smoke Bomb", "{0}% to blind all enemies (50% miss) for 1 turn", null,
                new[] { 20, 28, 35 }), 0),
            Skill(Evasion, "Evasion Mastery", "Each dodge: +{0}% dodge for the fight, max +{1}%", DodgeSources,
                new[] { 4, 5, 7 }, new[] { 15, 18, 22 }),
            Skill(DeathMark, "Death Mark", "Kills splash {0}% of attack to another enemy, up to the killing blow", null,
                new[] { 125, 175 }),

            Mod(PhantomForm, "Phantom Form", Afterimage, "+{0}% dodge while below 50% HP", new[] { 8, 12 }),
            Mod(MirrorStrike, "Mirror Strike", Afterimage, "Counter damage also applies to your next attack", new[] { 1 }),
            Mod(VenomousEdge, "Venomous Edge", Opportunity, "Bleeding enemies heal {0}% less", new[] { 30 }),
            Mod(Hemorrhage, "Hemorrhage", Opportunity, "Bleed deals +{0}% to poisoned enemies", new[] { 50, 75 }),
            Mod(Precision, "Assassin's Precision", Backstab, "Backstab ignores enemy defense", new[] { 1 }),
            Mod(ShadowPiercer, "Shadow Piercer", Backstab, "Backstab crits deal {0}% damage", new[] { 325, 375 }),
            Mod(EvasionBurst, "Evasion Burst", Vanish, "+{0}% damage while Vanish dodges remain", new[] { 25 }),
            Mod(GhostStep, "Ghost Step", Vanish, "Each Vanish dodge: +{0}% dodge for the fight", new[] { 3, 5 }),
            Mod(SilentStrike, "Silent Strike", ShadowStep, "Shadow Step hit: target loses its next attack", new[] { 1 }),
            Mod(ToxicMastery, "Toxic Mastery", Poison, "Poison now stacks", new[] { 1 }),
            Mod(CorrosiveVenom, "Corrosive Venom", Poison, "Poisoned enemies take +{0}% damage", new[] { 10, 15 }),
            Mod(TargetWeakness, "Target Weakness", Instinct, "+{0}% crit chance against weakened enemies", new[] { 10 }),
            Mod(SmokeMastery, "Smoke Mastery", Smoke, "Blinded enemies take +{0}% damage", new[] { 15 }),
            Mod(PerfectDodge, "Perfect Dodge", Evasion, "At max bonus: a sure dodge and {0}% counter, once a fight", new[] { 200 }),
            Mod(ChainAssassination, "Chain Assassination", DeathMark, "Death Mark splash also causes Bleed", new[] { 1 }),
            Mod(CascadingDeath, "Cascading Death", DeathMark, "Splash chains to a third enemy at {0}%", new[] { 50, 75 }),

            // ----- Spellweaver -----
            Spell(Buildup, "Arcane Buildup", "Each attack adds a stack: +{0}% damage each, max {1}",
                new[] { 8, 10 }, new[] { 12, 15 }),
            Trigger(Spell(ChainLightning, "Chain Lightning", "{0}% to hit all enemies for {1}%",
                new[] { 35, 40, 45, 55 }, new[] { 80, 90, 100, 110 }), 0),
            Trigger(Spell(FrostNova, "Frost Nova", "On a kill, {0}% to freeze enemies for {1} turn(s)",
                new[] { 100, 80, 100 }, new[] { 1, 2, 2 }), 0),
            Trigger(Spell(Overcharge, "Overcharge", "{0}% for an attack to deal double damage", new[] { 20, 24, 28, 33 }), 0),
            Needs(Spell(ArcaneShield, "Arcane Shield", "At {0} stacks, gain a shield equal to {1}% of max HP; shields absorb 75% of incoming damage and 25% still hits health",
                new[] { 4, 3, 2 }, new[] { 15, 18, 22 }), Buildup),
            Trigger(Spell(Fireball, "Fireball", "{0}% to hit the target again for {1}%",
                new[] { 30, 35, 40, 50 }, new[] { 150, 160, 175, 190 }), 0),
            Spell(ManaSiphon, "Mana Siphon", "Heal {0}% of max HP whenever a skill triggers", new[] { 5, 7, 10, 14 }),
            Needs(Spell(Intelligence, "Arcane Intelligence", "Every {0} stacks: +10% Overcharge, max +{1}%",
                new[] { 5, 4, 3 }, new[] { 25, 30, 35 }), Buildup, Overcharge),
            Trigger(Spell(Telekinesis, "Telekinesis", "Deals {0}% enemy HP as damage: {1}% to stun for 1 turn",
                new[] { 10, 8, 5 }, new[] { 40, 50, 60 }), 1),
            Needs(Spell(ElementalSurge, "Elemental Surge", "At {0} stacks, lightning hits twice (+{1}% damage)",
                new[] { 8, 6 }, new[] { 0, 50 }), Buildup, ChainLightning),

            SpellMod(ManaSurge, "Mana Surge", Buildup, "Arcane Buildup",
                "Each stack: +{0}% crit. Rank 2 keeps spent stacks a turn", new[] { 1, 2 }),
            SpellMod(ArcaneMastery, "Arcane Mastery", Buildup, "Arcane Buildup",
                "+1 stack per attack and +1 each turn", new[] { 1 }),
            Trigger(SpellMod(Electrocute, "Electrocute", ChainLightning, "Chain Lightning",
                "{0}% to stun the first target for 1 turn", new[] { 25 }), 0),
            SpellMod(LightningStorm, "Lightning Storm", ChainLightning, "Chain Lightning",
                "Lightning bounces {0} more time", new[] { 1 }),
            SpellMod(Permafrost, "Permafrost", FrostNova, "Frost Nova", "Frozen enemies take +{0}% damage", new[] { 10 }),
            SpellMod(PowerSurge, "Surge", Overcharge, "Overcharge", "Overcharged attacks add a stack", new[] { 1 }),
            SpellMod(CriticalOverload, "Critical Overload", Overcharge, "Overcharge",
                "Crits and overcharged hits deal +{0}% damage", new[] { 50 }),
            SpellMod(ReinforcedShield, "Reinforced Shield", ArcaneShield, "Arcane Shield",
                "Arcane Shield gains +{0}% of max HP; shields absorb 75% of incoming damage and 25% still hits health", new[] { 5 }),
            SpellMod(Inferno, "Burning Inferno", Fireball, "Fireball", "Fireball burns: {0}% max HP for 2 turns", new[] { 5 }),
            SpellMod(FlameMastery, "Flame Mastery", Fireball, "Fireball", "Fireball deals {0}%", new[] { 200 }),
            SpellMod(VampiricTouch, "Vampiric Touch", ManaSiphon, "Mana Siphon",
                "All damage you deal heals {0}% of max HP", new[] { 3 }),
            SpellMod(Resonance, "Arcane Resonance", Intelligence, "Arcane Intelligence",
                "Each stack: +{0}% max HP, up to +15%", new[] { 5 }),
            // PLACEHOLDER: the table gave no amount for the pull.
            SpellMod(GravityWell, "Gravity Well", Telekinesis, "Telekinesis",
                "Telekinesis drags other enemies in for {0}% of attack", new[] { 25 }),
            SpellMod(ForceField, "Force Field", Telekinesis, "Telekinesis", "Telekinesis grants a shield equal to {0}% of max HP; shields absorb 75% of incoming damage and 25% still hits health", new[] { 10 }),
            SpellMod(ElementalMastery, "Elemental Mastery", ElementalSurge, "Elemental Surge",
                "Skill triggers have +{0}% chance", new[] { 10 }),
            SpellMod(Prismatic, "Prismatic Surge", ElementalSurge, "Elemental Surge",
                "Lightning bounces deal +{0}% damage", new[] { 25 }),

            // ----- Paladin -----
            Paladin(SacredShield, "Sacred Barrier", "At battle start, gain a barrier equal to {0}% of max HP; it absorbs 75% of incoming damage and 25% still hits health", new[] { 10, 14, 18 }),
            Paladin(LayOnHands, "Lay on Hands", "Once per battle below {0}% HP, heal {1}% of max HP", new[] { 50, 50, 50 }, new[] { 12, 16, 20 }),
            Trigger(Paladin(CrusaderSmite, "Crusader's Smite", "Attacks have a {0}% chance to deal +{1}% damage and grant a barrier equal to {2}% of max HP; barriers absorb 75% of incoming damage and 25% still hits health", new[] { 20, 25, 30 }, new[] { 30, 40, 50 }, new[] { 3, 4, 5 }), 0),
            Paladin(Consecration, "Consecration", "At round start while your barrier is active, deal {0}% attack plus 150% defense, split across enemies", new[] { 40, 55, 70 }),
            Paladin(AegisFaith, "Aegis of Faith", "While your barrier is active, take {0}% less damage", new[] { 8, 12, 16 }),
            Paladin(Retribution, "Retribution", "When your barrier absorbs damage, deal {0}% attack to the attacker", new[] { 35, 50, 65 }),
            Paladin(DevoutStrike, "Devout Strike", "Every {0} landed attacks, heal {1}% of max HP", new[] { 4, 3, 2 }, new[] { 4, 5, 6 }),
            Paladin(RadiantWard, "Radiant Ward", "In battle, healing also grants a barrier equal to {0}% of the HP restored; barriers absorb 75% of incoming damage and 25% still hits health", new[] { 25, 35, 45 }),
            Paladin(Judgment, "Judgment", "Every {0} landed attacks deal +{1}% damage and stun the target", new[] { 5, 4 }, new[] { 60, 90 }),
            Paladin(AvatarLight, "Avatar of Light", "While your barrier is active, attacks deal +{0}% damage; it absorbs 75% of incoming damage and 25% still hits health; once per battle when it breaks, heal {1}% and gain a new barrier equal to {2}% of max HP", new[] { 20, 30 }, new[] { 10, 15 }, new[] { 15, 20 }),

            PaladinMod(Sanctuary, "Sanctuary", SacredShield, "Sacred Barrier grants +{0}% max HP more barrier", new[] { 3, 5 }),
            PaladinMod(FaithfulAegis, "Faithful Aegis", SacredShield, "While your barrier is active, take {0}% less damage", new[] { 3, 5 }),
            PaladinMod(DivineGrace, "Divine Grace", LayOnHands, "Lay on Hands threshold becomes {0}% HP", new[] { 60 }),
            PaladinMod(TenderMercy, "Tender Mercy", LayOnHands, "Lay on Hands heals +{0}% max HP", new[] { 4, 6 }),
            PaladinMod(Zealotry, "Zealotry", CrusaderSmite, "Crusader's Smite chance +{0}%", new[] { 8, 12 }),
            PaladinMod(RadiantEdge, "Radiant Edge", CrusaderSmite, "Smite bonus damage +{0}%", new[] { 15, 25 }),
            PaladinMod(HallowedGround, "Hallowed Ground", Consecration, "Consecration damage +{0}%", new[] { 25, 40 }),
            PaladinMod(SacredRenewal, "Sacred Renewal", Consecration, "Consecration heals 1% max HP per enemy hit, once per cast", new[] { 1 }),
            PaladinMod(Steadfast, "Steadfast", AegisFaith, "Aegis reduction +{0}%", new[] { 4, 6 }),
            PaladinMod(VengefulLight, "Vengeful Light", Retribution, "Retribution damage +{0}%", new[] { 15, 25 }),
            PaladinMod(WrathfulShield, "Wrathful Barrier", Retribution, "Retribution also deals 25% damage to other enemies", new[] { 1 }),
            PaladinMod(Fervor, "Fervor", DevoutStrike, "Devout Strike requires {0} fewer attacks", new[] { 1, 2 }),
            PaladinMod(BlessedVigor, "Blessed Vigor", DevoutStrike, "Devout Strike heal +{0}% max HP", new[] { 2, 3 }),
            PaladinMod(BrilliantWard, "Brilliant Ward", RadiantWard, "Radiant Ward conversion +{0}%", new[] { 10, 15 }),
            PaladinMod(FinalVerdict, "Final Verdict", Judgment, "Judgment requires {0} fewer attacks", new[] { 1, 2 }),
            PaladinMod(WeightOfLaw, "Weight of Law", Judgment, "Judgment bonus damage +{0}%", new[] { 30 }),
            PaladinMod(Dawnbringer, "Dawnbringer", AvatarLight, "Avatar damage bonus while your barrier is active +{0}%", new[] { 10, 15 }),
            PaladinMod(SecondDawn, "Second Dawn", AvatarLight, "Avatar barrier-break trigger can happen twice per battle", new[] { 1 })
        };

        static SkillDef Paladin(string id, string name, string text, int[] first, int[] second = null, int[] third = null)
        {
            var skill = Skill(id, name, text, null, first, second, third);
            skill.classId = "paladin";
            return skill;
        }

        static SkillDef PaladinMod(string id, string name, string baseId, string text, int[] values)
        {
            var skill = Paladin(id, name, text, values);
            skill.requires = new[] { baseId };
            switch (baseId)
            {
                case SacredShield: skill.modifies = "Sacred Barrier"; break;
                case LayOnHands: skill.modifies = "Lay on Hands"; break;
                case CrusaderSmite: skill.modifies = "Crusader's Smite"; break;
                case Consecration: skill.modifies = "Consecration"; break;
                case AegisFaith: skill.modifies = "Aegis of Faith"; break;
                case Retribution: skill.modifies = "Retribution"; break;
                case DevoutStrike: skill.modifies = "Devout Strike"; break;
                case RadiantWard: skill.modifies = "Radiant Ward"; break;
                case Judgment: skill.modifies = "Judgment"; break;
                case AvatarLight: skill.modifies = "Avatar of Light"; break;
            }
            return skill;
        }

        static SkillDef Spell(string id, string name, string text, int[] first, int[] second = null)
        {
            var skill = Skill(id, name, text, null, first, second);
            skill.classId = "spellweaver";
            return skill;
        }

        static SkillDef SpellMod(string id, string name, string baseId, string baseName, string text, int[] values)
        {
            var skill = Spell(id, name, text, values);
            skill.requires = new[] { baseId };
            skill.modifies = baseName;
            return skill;
        }

        static SkillDef Trigger(SkillDef skill, int number)
        {
            skill.trigger = number;
            return skill;
        }

        static SkillDef Needs(SkillDef skill, params string[] all)
        {
            skill.needs = all;
            return skill;
        }

        static SkillDef Mod(string id, string name, string baseId, string text, int[] values)
        {
            string baseName = null;
            switch (baseId)
            {
                case Afterimage: baseName = "Afterimage"; break;
                case Opportunity: baseName = "Opportunity Strike"; break;
                case Backstab: baseName = "Backstab"; break;
                case Vanish: baseName = "Vanish"; break;
                case ShadowStep: baseName = "Shadow Step"; break;
                case Poison: baseName = "Poison Blade"; break;
                case Instinct: baseName = "Assassin's Instinct"; break;
                case Smoke: baseName = "Smoke Bomb"; break;
                case Evasion: baseName = "Evasion Mastery"; break;
                case DeathMark: baseName = "Death Mark"; break;
            }
            var skill = Skill(id, name, text, new[] { baseId }, values);
            skill.modifies = baseName;
            return skill;
        }

        static SkillDef Skill(string id, string name, string text, string[] requires, int[] first,
            int[] second = null, int[] third = null) =>
            new SkillDef
            {
                id = id, name = name, classId = "shadowblade", text = text, requires = requires,
                first = first, second = second, third = third
            };

        public static bool IsModifier(SkillDef skill) => skill != null && skill.modifies != null;

        // Definition-order list of modifiers attached to a base skill.
        public static List<SkillDef> ModifiersFor(string baseId)
        {
            var result = new List<SkillDef>();
            foreach (var skill in All)
                if (IsModifier(skill) && skill.requires != null && Array.Exists(skill.requires, id => id == baseId))
                    result.Add(skill);
            return result;
        }

        static bool BaseAndModifiersMaxed(RunData run, SkillDef baseSkill)
        {
            if (baseSkill == null || IsModifier(baseSkill) || Level(run, baseSkill.id) < baseSkill.MaxLevel) return false;
            foreach (var modifier in ModifiersFor(baseSkill.id))
                if (Level(run, modifier.id) < 1) return false;
            return true;
        }

        public static bool CanLearn(RunData run, SkillDef skill)
        {
            if (run == null || skill == null || skill.classId != Classes.OrDefault(run.classId).id) return false;
            if (skill.requires != null && !Array.Exists(skill.requires, id => Level(run, id) > 0)) return false;
            if (skill.needs != null && !Array.TrueForAll(skill.needs, id => Level(run, id) > 0)) return false;
            if (skill.requiresMaxed != null && skill.requiresMaxed.Length > 0)
            {
                foreach (var id in skill.requiresMaxed)
                    if (!BaseAndModifiersMaxed(run, Find(id))) return false;
            }
            else if (!IsModifier(skill) && skill.tier > 1)
            {
                bool unlocked = false;
                foreach (var candidate in All)
                    if (candidate.classId == skill.classId && candidate.tier == skill.tier - 1 &&
                        BaseAndModifiersMaxed(run, candidate)) { unlocked = true; break; }
                if (!unlocked) return false;
            }
            return true;
        }

        public static string LockReason(RunData run, string id)
        {
            var skill = Find(id);
            if (skill == null) return "Unknown skill";
            if (skill.requires != null && !Array.Exists(skill.requires, required => Level(run, required) > 0))
            {
                if (skill.requires.Length == 0) return "Requires a prerequisite skill";
                var required = Find(skill.requires[0]);
                return "Requires " + (required != null ? required.name : skill.requires[0]);
            }
            if (skill.needs != null)
                foreach (var requiredId in skill.needs)
                    if (Level(run, requiredId) <= 0)
                    {
                        var required = Find(requiredId);
                        return "Requires " + (required != null ? required.name : requiredId);
                    }
            if (skill.requiresMaxed != null)
                foreach (var requiredId in skill.requiresMaxed)
                    if (!BaseAndModifiersMaxed(run, Find(requiredId)))
                    {
                        var required = Find(requiredId);
                        return "Requires " + (required != null ? required.name : requiredId) + " at max rank and all upgrades";
                    }
            if (skill.tier > 1 && (skill.requiresMaxed == null || skill.requiresMaxed.Length == 0) && !CanLearnIgnoringTier(run, skill))
                return $"Requires a maxed Tier {skill.tier - 1} skill and all upgrades";
            return "";
        }

        static bool CanLearnIgnoringTier(RunData run, SkillDef skill)
        {
            if (skill.requires != null && !Array.Exists(skill.requires, id => Level(run, id) > 0)) return false;
            if (skill.needs != null && !Array.TrueForAll(skill.needs, id => Level(run, id) > 0)) return false;
            foreach (var candidate in All)
                if (candidate.classId == skill.classId && candidate.tier == skill.tier - 1 &&
                    BaseAndModifiersMaxed(run, candidate)) return true;
            return false;
        }

        public static SkillDef Find(string id)
        {
            foreach (var skill in All)
                if (skill.id == id) return skill;
            return null;
        }

        public static int Level(RunData run, string id)
        {
            foreach (var owned in run.skills)
                if (owned.id == id) return owned.level;
            return 0;
        }

        // One of the skill's current numbers, or 0 if it isn't owned. which: 0, 1 or 2.
        public static int Value(RunData run, string id, int which = 0)
        {
            int level = Level(run, id);
            if (level == 0) return 0;
            var skill = Find(id);
            return SkillDef.At(which == 0 ? skill.first : which == 1 ? skill.second : skill.third, level);
        }

        public static void Learn(RunData run, string id)
        {
            foreach (var owned in run.skills)
                if (owned.id == id)
                {
                    owned.level = Math.Min(Find(id).MaxLevel, owned.level + 1);
                    return;
                }
            run.skills.Add(new SkillLevel { id = id, level = 1 });
        }

        // Owned skills that still have a level to gain.
        public static List<SkillDef> Upgradable(RunData run)
        {
            var list = new List<SkillDef>();
            foreach (var skill in All)
            {
                int level = Level(run, skill.id);
                if (skill.classId == Classes.OrDefault(run.classId).id && level > 0 && level < skill.MaxLevel)
                    list.Add(skill);
            }
            return list;
        }

        // Skills of this run's class that could be learned for the first time.
        static List<SkillDef> Unlearned(RunData run)
        {
            var list = new List<SkillDef>();
            string classId = Classes.OrDefault(run.classId).id;
            foreach (var skill in All)
            {
                if (skill.classId == classId && Level(run, skill.id) == 0 && CanLearn(run, skill)) list.Add(skill);
            }
            return list;
        }

        public static List<string> OrderByTier(List<string> ids)
        {
            var result = new List<string>(ids ?? new List<string>());
            // Stable insertion sort: equal-tier offers retain their original order.
            for (int i = 1; i < result.Count; i++)
            {
                string value = result[i];
                var definition = Find(value);
                int tier = definition != null ? definition.tier : int.MaxValue;
                int j = i - 1;
                while (j >= 0)
                {
                    var prior = Find(result[j]);
                    int priorTier = prior != null ? prior.tier : int.MaxValue;
                    if (priorTier <= tier) break;
                    result[j + 1] = result[j];
                    j--;
                }
                result[j + 1] = value;
            }
            return result;
        }

        // Boss rewards prioritize every eligible new class skill before offering upgrades.
        public static List<string> RollBossOffers(RunData run, Random rng)
        {
            var fresh = Unlearned(run);
            var upgrades = new List<SkillDef>();
            string classId = Classes.OrDefault(run.classId).id;
            foreach (var skill in All)
                if (skill.classId == classId && Level(run, skill.id) > 0 && Level(run, skill.id) < skill.MaxLevel)
                    upgrades.Add(skill);

            var offers = new List<string>();
            while (offers.Count < 3 && fresh.Count > 0) Take(fresh, offers, rng);
            while (offers.Count < 3 && upgrades.Count > 0) Take(upgrades, offers, rng);
            return offers;
        }

        // Fills holes left when another reward masters a skill that was already offered
        // for a level-up. Existing choices stay in place and the pending level is untouched.
        public static void RefillOffers(RunData run, List<string> offers, Random rng)
        {
            if (offers == null) return;
            var fresh = Unlearned(run);
            fresh.RemoveAll(skill => offers.Contains(skill.id));
            var upgrades = Upgradable(run);
            string classId = Classes.OrDefault(run.classId).id;
            upgrades.RemoveAll(skill => skill.classId != classId || offers.Contains(skill.id));

            if (upgrades.Count > 0 && rng.Next(2) == 0 && offers.Count < 3) Take(upgrades, offers, rng);
            while (offers.Count < 3 && fresh.Count > 0) Take(fresh, offers, rng);
            while (offers.Count < 3 && upgrades.Count > 0) Take(upgrades, offers, rng);
        }

        // A persisted offer is valid only while it belongs to this class and can still
        // be learned/upgraded. Fresh skills must also retain their prerequisite state.
        public static bool IsOfferEligible(RunData run, string id)
        {
            var skill = Find(id);
            if (skill == null || skill.classId != Classes.OrDefault(run.classId).id) return false;
            int level = Level(run, id);
            if (level > 0) return level < skill.MaxLevel;
            return CanLearn(run, skill);
        }

        // Up to three choices for a level up. Half the time one of them is an upgrade;
        // more only when there aren't enough new skills left.
        public static List<string> RollOffers(RunData run, Random rng)
        {
            var fresh = Unlearned(run);
            var upgrades = Upgradable(run);
            var offers = new List<string>();

            if (upgrades.Count > 0 && rng.Next(2) == 0) Take(upgrades, offers, rng);
            while (offers.Count < 3 && fresh.Count > 0) Take(fresh, offers, rng);
            while (offers.Count < 3 && upgrades.Count > 0) Take(upgrades, offers, rng);
            return offers;
        }

        // Up to three owned skills to pick from as a lap reward.
        public static List<string> RollUpgrades(RunData run, Random rng)
        {
            var pool = Upgradable(run);
            var offers = new List<string>();
            while (offers.Count < 3 && pool.Count > 0) Take(pool, offers, rng);
            return offers;
        }

        static void Take(List<SkillDef> pool, List<string> offers, Random rng)
        {
            int index = rng.Next(pool.Count);
            offers.Add(pool[index].id);
            pool.RemoveAt(index);
        }
    }
}
