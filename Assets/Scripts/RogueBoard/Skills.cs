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
        public int[] first, second, third, fourth, fifth, sixth, seventh, eighth; // per-rank values
        public int tier = 1;
        public string[] requiresMaxed;
        public string[] excludes;              // mutually exclusive choice-node partners
        public string text;                  // numeric placeholders are replaced with per-rank values
        public string[] rankText;             // optional complete descriptions for qualitative rank differences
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
            if (rankText != null && rankText.Length >= level) return rankText[level - 1];
            var numbers = new object[] { At(first, level), At(second, level), At(third, level),
                At(fourth, level), At(fifth, level), At(sixth, level), At(seventh, level), At(eighth, level) };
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
        static readonly SkillDef[] Tier1 =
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

        public static readonly SkillDef[] All = BuildAll();

        static SkillDef[] BuildAll()
        {
            var all = new List<SkillDef>(Tier1);
            all.AddRange(Tier23Definitions());
            return all.ToArray();
        }

        // Stable IDs for the complete Tier 2 / Tier 3 skill slate.
        public const string Exsanguinate = "exsanguinate";
        public const string WitheringMiasma = "withering_miasma";
        public const string TwinFang = "twin_fang";
        public const string AcrobaticAssault = "acrobatic_assault";
        public const string Blindspot = "blindspot";
        public const string ReapersDue = "reapers_due";
        public const string BloodOath = "blood_oath";
        public const string VanishingAct = "vanishing_act";
        public const string Momentum = "momentum";
        public const string GracefulLethality = "graceful_lethality";
        public const string UmbralEcho = "umbral_echo";
        public const string MarkedForDeath = "marked_for_death";
        public const string ToxicBloom = "toxic_bloom";
        public const string SanguineTonic = "sanguine_tonic";
        public const string Caltrops = "caltrops";
        public const string LaceratingStrikes = "lacerating_strikes";
        public const string ToxicReflex = "toxic_reflex";
        public const string CruelIntent = "cruel_intent";
        public const string MiasmicVeil = "miasmic_veil";
        public const string FanOfKnives = "fan_of_knives";
        public const string CrimsonTide = "crimson_tide";
        public const string CourtOfShadows = "court_of_shadows";
        public const string DeathIncarnate = "death_incarnate";
        public const string Nightfall = "nightfall";
        public const string DeathsEncore = "deaths_encore";
        public const string Plaguefather = "plaguefather";
        public const string Shatterpoint = "shatterpoint";
        public const string ShadowTwin = "shadow_twin";
        public const string AssassinsContract = "assassins_contract";
        public const string PerfectForm = "perfect_form";
        public const string Conflagration = "conflagration";
        public const string Icicle = "icicle";
        public const string Flashpoint = "flashpoint";
        public const string Hypothermia = "hypothermia";
        public const string ArcaneRitual = "arcane_ritual";
        public const string Simulacrum = "simulacrum";
        public const string ManaBurn = "mana_burn";
        public const string FocusedCasting = "focused_casting";
        public const string EventHorizon = "event_horizon";
        public const string Spellbreak = "spellbreak";
        public const string SpellEcho = "spell_echo";
        public const string Stormwell = "stormwell";
        public const string ReactiveWard = "reactive_ward";
        public const string ExplosiveRune = "explosive_rune";
        public const string PrismaticInfusion = "prismatic_infusion";
        public const string ElementalAttunement = "elemental_attunement";
        public const string GlacialAegis = "glacial_aegis";
        public const string BloodOfTheArcane = "blood_of_the_arcane";
        public const string Aetherflow = "aetherflow";
        public const string TimeSlip = "time_slip";
        public const string ArcaneSingularity = "arcane_singularity";
        public const string Cinderstorm = "cinderstorm";
        public const string AbsoluteZero = "absolute_zero";
        public const string FrostboundHeart = "frostbound_heart";
        public const string MeteorFall = "meteor_fall";
        public const string ManaFont = "mana_font";
        public const string LivingSpellbook = "living_spellbook";
        public const string ElementalHarmony = "elemental_harmony";
        public const string PhoenixRebirth = "phoenix_rebirth";
        public const string TimeStop = "time_stop";
        public const string Mimicry = "mimicry";
        public const string MartyrsVow = "martyrs_vow";
        public const string UnburdenedFaith = "unburdened_faith";
        public const string SwordOfFaith = "sword_of_faith";
        public const string SanctifiedStrikes = "sanctified_strikes";
        public const string VerdictOfTheJust = "verdict_of_the_just";
        public const string RighteousFury = "righteous_fury";
        public const string SanctifiedFlame = "sanctified_flame";
        public const string DawnfireBrand = "dawnfire_brand";
        public const string ChargedFaith = "charged_faith";
        public const string BattleTrance = "battle_trance";
        public const string ChainsOfLight = "chains_of_light";
        public const string PenitentsFury = "penitents_fury";
        public const string StandardOfDawn = "standard_of_dawn";
        public const string WrathfulReckoning = "wrathful_reckoning";
        public const string VengefulMark = "vengeful_mark";
        public const string AegisPulse = "aegis_pulse";
        public const string StalwartHeart = "stalwart_heart";
        public const string HolyCharge = "holy_charge";
        public const string ShieldBash = "shield_bash";
        public const string RelicOfTheDawn = "relic_of_the_dawn";
        public const string UnbrokenOath = "unbroken_oath";
        public const string RadiantParagon = "radiant_paragon";
        public const string EternalSanctum = "eternal_sanctum";
        public const string CrusadersAscension = "crusaders_ascension";
        public const string HostOfLight = "host_of_light";
        public const string EverlastingSanctuary = "everlasting_sanctuary";
        public const string GuiltyVerdict = "guilty_verdict";
        public const string FinalJudgment = "final_judgment";
        public const string SunforgedAvatar = "sunforged_avatar";
        public const string ChoirOfDawn = "choir_of_dawn";
        public const string AvatarOfRetribution = "avatar_of_retribution";

        static SkillDef[] Tier23Definitions()
        {
            return new SkillDef[]
            {
            new SkillDef { id = "exsanguinate", name = "Exsanguinate", classId = "shadowblade", tier = 2, text = @"Whenever you would add a Bleed stack to a target already at max Bleed stacks, rupture the oldest stack for {0}% attack before adding the new stack.", first = new[] { 80, 120 }, requiresMaxed = new[] { "opportunity" }, excludes = new[] { "withering_miasma" } },
            new SkillDef { id = "withering_miasma", name = "Withering Miasma", classId = "shadowblade", tier = 2, text = @"Poisoned enemies deal {0}% less damage per Poison stack, up to {1}%.", first = new[] { 2, 3 }, second = new[] { 12, 20 }, requiresMaxed = new[] { "poison_blade" }, excludes = new[] { "exsanguinate" } },
            new SkillDef { id = "twin_fang", name = "Twin Fang", classId = "shadowblade", tier = 2, text = @"Off-hand second hits and extra attacks can trigger Backstab at {0} Backstab chance.", first = new[] { 25, 0 }, requiresMaxed = new[] { "backstab" }, excludes = new[] { "acrobatic_assault" }, rankText = new[] { @"Off-hand second hits and extra attacks can trigger Backstab at -25 percentage points Backstab chance.", @"Off-hand second hits and extra attacks can trigger Backstab at full Backstab chance." } },
            new SkillDef { id = "acrobatic_assault", name = "Acrobatic Assault", classId = "shadowblade", tier = 2, text = @"Counterattacks also deal {0}% of their damage to all other enemies.", first = new[] { 35, 50 }, requiresMaxed = new[] { "afterimage" }, excludes = new[] { "twin_fang" } },
            new SkillDef { id = "blindspot", name = "Blindspot", classId = "shadowblade", tier = 2, text = @"Attacks against Blinded enemies are guaranteed critical hits; critical damage bonus {0}%.", first = new[] { 0, 25 }, requiresMaxed = new[] { "smoke_bomb" }, excludes = new[] { "reapers_due" }, rankText = new[] { @"Attacks against Blinded enemies are guaranteed critical hits.", @"Attacks against Blinded enemies are guaranteed critical hits and deal +25% critical damage." } },
            new SkillDef { id = "reapers_due", name = "Reaper's Due", classId = "shadowblade", tier = 2, text = @"Once per battle, the first enemy to fall below {0}% HP is marked. Your next landed hit executes a non-boss enemy; against a boss it deals +{1}% bonus damage instead.", first = new[] { 25, 35 }, second = new[] { 60, 100 }, requiresMaxed = new[] { "instinct" }, excludes = new[] { "blindspot" } },
            new SkillDef { id = "blood_oath", name = "Blood Oath", classId = "shadowblade", tier = 2, text = @"At battle start, lose {0}% max HP (cannot drop below 1 HP) to gain +{1}% Extra Attack chance and +{2}% lifesteal for the fight.", first = new[] { 12, 8 }, second = new[] { 25, 35 }, third = new[] { 8, 12 }, requiresMaxed = new[] { "vanish" }, excludes = new[] { "vanishing_act" } },
            new SkillDef { id = "vanishing_act", name = "Vanishing Act", classId = "shadowblade", tier = 2, text = @"When Vanish triggers, all enemies are Blinded for their next attack and you gain +{0}% crit chance while any Vanish dodge remains.", first = new[] { 15, 25 }, requiresMaxed = new[] { "vanish" }, excludes = new[] { "blood_oath" } },
            new SkillDef { id = "momentum", name = "Momentum", classId = "shadowblade", tier = 2, text = @"Each dodge grants 1 Momentum stack (max {0}): +{1}% attack and +{2}% crit chance per stack. Stacks last {3} turns and refresh on dodge.", first = new[] { 3, 5 }, second = new[] { 5, 6 }, third = new[] { 2, 3 }, fourth = new[] { 3, 4 }, requiresMaxed = new[] { "afterimage" }, excludes = new[] { "graceful_lethality" } },
            new SkillDef { id = "graceful_lethality", name = "Graceful Lethality", classId = "shadowblade", tier = 2, text = @"Dodge chance above {0}% converts 1:1 into bonus crit chance, up to +{1}% at 90% dodge.", first = new[] { 75, 65 }, second = new[] { 15, 25 }, requiresMaxed = new[] { "evasion" }, excludes = new[] { "momentum" } },
            new SkillDef { id = "umbral_echo", name = "Umbral Echo", classId = "shadowblade", tier = 2, text = @"Each dodge stores an echo (max {0}). Your next main attack releases all stored echoes as hits for {1}% attack each.", first = new[] { 3, 4 }, second = new[] { 45, 65 }, requiresMaxed = new[] { "afterimage" } },
            new SkillDef { id = "marked_for_death", name = "Marked for Death", classId = "shadowblade", tier = 2, text = @"Mark the healthiest enemy at battle start; it takes +{0}% damage from you. On its death, the mark passes to the healthiest remaining enemy.", first = new[] { 12, 20 }, requiresMaxed = new[] { "death_mark" } },
            new SkillDef { id = "toxic_bloom", name = "Toxic Bloom", classId = "shadowblade", tier = 2, text = @"When a poisoned enemy dies, its Poison stacks spread to all other enemies, capped at {0} stacks each.", first = new[] { 2, 4 }, requiresMaxed = new[] { "poison_blade" } },
            new SkillDef { id = "sanguine_tonic", name = "Sanguine Tonic", classId = "shadowblade", tier = 2, text = @"{0}% of Bleed and Poison damage you deal heals you.", first = new[] { 15, 25 }, requiresMaxed = new[] { "poison_blade" } },
            new SkillDef { id = "caltrops", name = "Caltrops", classId = "shadowblade", tier = 2, text = @"When an enemy misses you or you dodge its attack, it takes {0}% attack and is Blinded for its next attack.", first = new[] { 40, 70 }, requiresMaxed = new[] { "smoke_bomb" } },
            new SkillDef { id = "lacerating_strikes", name = "Lacerating Strikes", classId = "shadowblade", tier = 2, text = @"Each Bleed stack on an enemy reduces its defense by {0}%, up to {1}%.", first = new[] { 2, 3 }, second = new[] { 10, 15 }, requiresMaxed = new[] { "opportunity" } },
            new SkillDef { id = "toxic_reflex", name = "Toxic Reflex", classId = "shadowblade", tier = 2, text = @"Dodging an attack applies {0} Poison stacks to the attacker for {1} turns.", first = new[] { 1, 2 }, second = new[] { 2, 3 }, requiresMaxed = new[] { "poison_blade" } },
            new SkillDef { id = "cruel_intent", name = "Cruel Intent", classId = "shadowblade", tier = 2, text = @"Your Bleed and Poison damage deal +{0}% against enemies below 50% HP.", first = new[] { 25, 40 }, requiresMaxed = new[] { "instinct" } },
            new SkillDef { id = "miasmic_veil", name = "Miasmic Veil", classId = "shadowblade", tier = 2, text = @"When Smoke Bomb blinds enemies, also apply {0} Bleed stacks and {1} Poison stacks to each enemy affected.", first = new[] { 1, 2 }, second = new[] { 1, 2 }, requiresMaxed = new[] { "smoke_bomb" } },
            new SkillDef { id = "fan_of_knives", name = "Fan of Knives", classId = "shadowblade", tier = 2, text = @"Every {0} landed turn attacks throw knives at all other enemies for {1}% attack, applying 1 Bleed stack and 1 Poison stack to each.", first = new[] { 3, 2 }, second = new[] { 50, 70 }, requiresMaxed = new[] { "opportunity" } },
            new SkillDef { id = "crimson_tide", name = "Crimson Tide", classId = "shadowblade", tier = 3, text = @"Bleed tick damage also splashes {0}% to all other enemies. When a bleeding enemy dies, its remaining Bleed stacks transfer to the nearest living enemy; when Exsanguinate ruptures a stack, copy 1 Bleed stack to the nearest other enemy.", first = new[] { 35, 50 } },
            new SkillDef { id = "court_of_shadows", name = "Court of Shadows", classId = "shadowblade", tier = 3, text = @"Every 2 dodges summons a shadow (max {0} shadows). At end of round, each shadow strikes the lowest-HP living enemy for {1}% attack.", first = new[] { 2, 3 }, second = new[] { 35, 50 }, requiresMaxed = new[] { "umbral_echo" } },
            new SkillDef { id = "death_incarnate", name = "Death Incarnate", classId = "shadowblade", tier = 3, text = @"Executions grant one extra attack this turn and +{0}% crit chance for the fight (max {1} stacks). Against bosses, the bonus triggers every {2} landed attacks instead.", first = new[] { 8, 12 }, second = new[] { 3, 5 }, third = new[] { 4, 3 } },
            new SkillDef { id = "nightfall", name = "Nightfall", classId = "shadowblade", tier = 3, text = @"If you dodged at least once last round, all enemies are Blinded at round start. Blinded enemies that miss you take {0}% attack.", first = new[] { 100, 150 }, requiresMaxed = new[] { "caltrops" } },
            new SkillDef { id = "deaths_encore", name = "Death's Encore", classId = "shadowblade", tier = 3, text = @"Critical kills grant one extra attack this turn and reset Backstab for your next attack. Critical hits on bosses below 15% HP deal +{0}% bonus damage instead of executing.", first = new[] { 200, 300 }, requiresMaxed = new[] { "twin_fang" } },
            new SkillDef { id = "plaguefather", name = "Plaguefather", classId = "shadowblade", tier = 3, text = @"Once per round, enemies suffering both Bleed and Poison take an extra tick of each at {0}% power. When a poisoned enemy dies, spread {1} Poison stacks and {2} Bleed stacks to all other enemies.", first = new[] { 50, 75 }, second = new[] { 2, 3 }, third = new[] { 1, 2 } },
            new SkillDef { id = "shatterpoint", name = "Shatterpoint", classId = "shadowblade", tier = 3, text = @"Counterattacks and Backstabs reduce the target's defense by {0}% for the fight, up to {1}%. Counterattacks can now crit.", first = new[] { 4, 6 }, second = new[] { 30, 45 } },
            new SkillDef { id = "shadow_twin", name = "Shadow Twin", classId = "shadowblade", tier = 3, text = @"Every {0} landed turn attacks, your shadow strikes the same target for {1}% attack. If the target is Bleeding, the strike spreads up to {2} Bleed stacks to each other enemy.", first = new[] { 3, 2 }, second = new[] { 110, 160 }, third = new[] { 1, 2 }, requiresMaxed = new[] { "fan_of_knives" } },
            new SkillDef { id = "assassins_contract", name = "Assassin's Contract", classId = "shadowblade", tier = 3, text = @"At battle start, mark the highest-max-HP enemy as your Contract. Killing it resets Vanish's once-per-battle use (and Perfect Dodge if owned) and grants an extra attack; at R2 it also grants +20% crit chance for 3 turns. Against a boss, the Contract completes when the boss first falls below {0}% HP instead.", first = new[] { 30, 40 }, requiresMaxed = new[] { "vanishing_act" } },
            new SkillDef { id = "perfect_form", name = "Perfect Form", classId = "shadowblade", tier = 3, text = @"Momentum stacks no longer expire and the cap becomes {0}. At max stacks, attacks against enemies below 50% HP deal +{1}% damage, and critical hits refresh your Bleed and Poison on the target by {2} turns.", first = new[] { 6, 8 }, second = new[] { 20, 30 }, third = new[] { 1, 2 }, requiresMaxed = new[] { "momentum" } },
            new SkillDef { id = "conflagration", name = "Conflagration", classId = "spellweaver", tier = 2, text = @"Burning enemies take +{0}% damage from you. When a Burning enemy dies, it explodes for {1}% of its max HP to all other enemies and ignites them for 1 turn.", first = new[] { 10, 18 }, second = new[] { 12, 20 }, requiresMaxed = new[] { "fireball" }, excludes = new[] { "icicle" } },
            new SkillDef { id = "icicle", name = "Icicle", classId = "spellweaver", tier = 2, text = @"Every {0} landed attacks hurl an icicle at the target for {1}% attack and Chills it for 2 turns.", first = new[] { 3, 2 }, second = new[] { 70, 100 }, requiresMaxed = new[] { "frost_nova" }, excludes = new[] { "conflagration" } },
            new SkillDef { id = "flashpoint", name = "Flashpoint", classId = "spellweaver", tier = 2, text = @"When Fireball hits a Burning enemy, consume its remaining Burn and deal all remaining Burn damage instantly plus {0}% attack as Fire damage. If this kills, spread Burn to {1} other enemies for 2 turns.", first = new[] { 40, 70 }, second = new[] { 1, 2 }, requiresMaxed = new[] { "fireball" }, excludes = new[] { "hypothermia" } },
            new SkillDef { id = "hypothermia", name = "Hypothermia", classId = "spellweaver", tier = 2, text = @"Enemies that were Frozen, Stunned, or Pushed deal {0}% less damage for 2 turns after that control ends.", first = new[] { 25, 35 }, requiresMaxed = new[] { "frost_nova" }, excludes = new[] { "flashpoint" } },
            new SkillDef { id = "arcane_ritual", name = "Arcane Ritual", classId = "spellweaver", tier = 2, text = @"At round start every {0} rounds, cast your learned Fireball and Chain Lightning at {1}% power, regardless of trigger rolls.", first = new[] { 3, 2 }, second = new[] { 50, 75 }, requiresMaxed = new[] { "buildup" }, excludes = new[] { "simulacrum" } },
            new SkillDef { id = "simulacrum", name = "Simulacrum", classId = "spellweaver", tier = 2, text = @"The first successful Fireball, Chain Lightning, or Frost Nova trigger each round repeats at {0}% power.", first = new[] { 50, 75 }, requiresMaxed = new[] { "buildup" }, excludes = new[] { "arcane_ritual" } },
            new SkillDef { id = "mana_burn", name = "Mana Burn", classId = "spellweaver", tier = 2, text = @"Overcharged attacks apply Mana Burn for {0} turns: the target takes +{1}% spell damage and deals {2}% less damage.", first = new[] { 2, 3 }, second = new[] { 10, 15 }, third = new[] { 10, 15 }, requiresMaxed = new[] { "overcharge" }, excludes = new[] { "focused_casting" } },
            new SkillDef { id = "focused_casting", name = "Focused Casting", classId = "spellweaver", tier = 2, text = @"If you took no health damage from enemies last round, your attacks and spells deal +{0}% this round.", first = new[] { 20, 30 }, requiresMaxed = new[] { "mana_siphon" }, excludes = new[] { "mana_burn" } },
            new SkillDef { id = "event_horizon", name = "Event Horizon", classId = "spellweaver", tier = 2, text = @"Frozen, Stunned, or Pushed enemies take +{0}% damage from you. When that control ends, deal {1}% attack to the enemy and gain {2} Arcane stacks.", first = new[] { 15, 25 }, second = new[] { 60, 100 }, third = new[] { 1, 2 }, requiresMaxed = new[] { "telekinesis" }, excludes = new[] { "spellbreak" } },
            new SkillDef { id = "spellbreak", name = "Spellbreak", classId = "spellweaver", tier = 2, text = @"Every {0} landed attacks Silence the target for 1 turn; Silenced enemies take +{1}% spell damage.", first = new[] { 4, 3 }, second = new[] { 10, 15 }, requiresMaxed = new[] { "telekinesis" }, excludes = new[] { "event_horizon" } },
            new SkillDef { id = "spell_echo", name = "Spell Echo", classId = "spellweaver", tier = 2, text = @"Each successful skill trigger roll grants 1 Arcane stack and +{0}% damage this round (max 3 triggers: +{1}%).", first = new[] { 6, 9 }, second = new[] { 18, 27 }, requiresMaxed = new[] { "buildup" } },
            new SkillDef { id = "stormwell", name = "Stormwell", classId = "spellweaver", tier = 2, text = @"Chain Lightning grants a shield equal to {0}% max HP per enemy struck and 1 Arcane stack per enemy struck, once per trigger.", first = new[] { 2, 3 }, requiresMaxed = new[] { "chain_lightning" } },
            new SkillDef { id = "reactive_ward", name = "Reactive Ward", classId = "spellweaver", tier = 2, text = @"When your shield absorbs damage from a hit, gain 1 Arcane stack and deal {0}% attack to the attacker.", first = new[] { 25, 40 }, requiresMaxed = new[] { "arcane_shield" } },
            new SkillDef { id = "explosive_rune", name = "Explosive Rune", classId = "spellweaver", tier = 2, text = @"Fireball brands its target with Explosive Rune for 2 turns. When the brand expires or the target dies, it detonates for {0}% attack to all other enemies and burns them for {1} turns.", first = new[] { 70, 100 }, second = new[] { 1, 2 }, requiresMaxed = new[] { "fireball" } },
            new SkillDef { id = "prismatic_infusion", name = "Prismatic Infusion", classId = "spellweaver", tier = 2, text = @"Every {0} landed attacks apply a random Elemental Mark to the target for {1} turns: Fire (Burning), Frost (Chilled), or Lightning (Shocked).", first = new[] { 3, 2 }, second = new[] { 2, 3 }, requiresMaxed = new[] { "elemental_surge" } },
            new SkillDef { id = "elemental_attunement", name = "Elemental Attunement", classId = "spellweaver", tier = 2, text = @"The first spell you cast each round deals +{0}% damage and applies its matching Elemental Mark for 2 turns (Fireball → Burning, Chain Lightning → Shocked, Frost Nova/Icicle → Chilled).", first = new[] { 30, 50 }, requiresMaxed = new[] { "buildup" } },
            new SkillDef { id = "glacial_aegis", name = "Glacial Aegis", classId = "spellweaver", tier = 2, text = @"When your shield absorbs damage from a hit, Chill the attacker for 2 turns; at R2 the Chill lasts 3 turns. Chilled enemies deal {0}% less damage and take +{1}% from Frost effects.", first = new[] { 20, 30 }, second = new[] { 10, 15 }, requiresMaxed = new[] { "arcane_shield" } },
            new SkillDef { id = "blood_of_the_arcane", name = "Blood of the Arcane", classId = "spellweaver", tier = 2, text = @"The first spell you cast each round costs {0}% max HP (cannot drop below 1 HP) and grants {1} Arcane stacks.", first = new[] { 3, 2 }, second = new[] { 2, 3 }, requiresMaxed = new[] { "buildup" } },
            new SkillDef { id = "aetherflow", name = "Aetherflow", classId = "spellweaver", tier = 2, text = @"Healing you receive grants {0} Arcane stacks (once per round), and overheal becomes a shield equal to {1}% of the excess, capped at {2}% max HP per round.", first = new[] { 1, 2 }, second = new[] { 40, 60 }, third = new[] { 5, 8 }, requiresMaxed = new[] { "mana_siphon" } },
            new SkillDef { id = "time_slip", name = "Time Slip", classId = "spellweaver", tier = 2, text = @"Every {0} rounds, at round start gain one extra attack this round and {1} Arcane stacks.", first = new[] { 3, 2 }, second = new[] { 1, 2 }, requiresMaxed = new[] { "overcharge" } },
            new SkillDef { id = "arcane_singularity", name = "Arcane Singularity", classId = "spellweaver", tier = 3, text = @"Every {0} rounds, when you reach max Arcane stacks, your next landed attack discharges all stacks: the discharge creates a pool of {1}% attack per stack, split evenly across all living enemies, then you regain half the stacks (rounded down).", first = new[] { 3, 2 }, second = new[] { 20, 30 } },
            new SkillDef { id = "cinderstorm", name = "Cinderstorm", classId = "spellweaver", tier = 3, text = @"Fireball also hits all other enemies for {0}% of its damage and ignites them for {1} turns; all Burn damage you deal is increased by +{2}%.", first = new[] { 40, 60 }, second = new[] { 1, 2 }, third = new[] { 25, 40 }, requiresMaxed = new[] { "conflagration" } },
            new SkillDef { id = "absolute_zero", name = "Absolute Zero", classId = "spellweaver", tier = 3, text = @"Control effects (Freeze, Stun, Push) last +1 turn (boss immunity still applies). Controlling at least one enemy grants a {0}% max HP shield once per round. Controlled enemies that die shatter for {1}% attack to all other enemies.", first = new[] { 3, 5 }, second = new[] { 40, 60 } },
            new SkillDef { id = "frostbound_heart", name = "Frostbound Heart", classId = "spellweaver", tier = 3, text = @"At round start, if no enemy is Frozen, Freeze the fastest enemy for 1 turn (bosses at most once every {0} rounds). Frozen enemies take +{1}% damage from you and shatter for {2}% of max HP on death to all other enemies.", first = new[] { 3, 2 }, second = new[] { 25, 40 }, third = new[] { 30, 50 } },
            new SkillDef { id = "meteor_fall", name = "Meteor Fall", classId = "spellweaver", tier = 3, text = @"Every {0} rounds, a meteor hits all enemies for {1}% attack and burns them for 2 turns. If Fireball is owned, instead trigger Fireball on all enemies at {2}% power.", first = new[] { 4, 3 }, second = new[] { 80, 120 }, third = new[] { 50, 75 }, requiresMaxed = new[] { "flashpoint" } },
            new SkillDef { id = "mana_font", name = "Mana Font", classId = "spellweaver", tier = 3, text = @"Arcane stack cap +{0}; gain 2 Arcane stacks at round start; when stacks are spent, keep {1} stacks.", first = new[] { 5, 8 }, second = new[] { 2, 3 } },
            new SkillDef { id = "living_spellbook", name = "Living Spellbook", classId = "spellweaver", tier = 3, text = @"Summon an arcane familiar at battle start. It casts a learned Fireball or Chain Lightning every {0} rounds at {1}% power.", first = new[] { 3, 2 }, second = new[] { 50, 75 } },
            new SkillDef { id = "elemental_harmony", name = "Elemental Harmony", classId = "spellweaver", tier = 3, text = @"While at least one living enemy is Burning, one is Chilled or Frozen, and one is Shocked, your spells repeat at {0}% power and each spell cast grants 1 Harmony stack (max {1}) for the fight: +{2}% spell damage per stack.", first = new[] { 40, 60 }, second = new[] { 3, 4 }, third = new[] { 5, 8 }, requiresMaxed = new[] { "prismatic_infusion" } },
            new SkillDef { id = "phoenix_rebirth", name = "Phoenix Rebirth", classId = "spellweaver", tier = 3, text = @"Once per battle, when lethal damage would kill you, survive at {0}% max HP, clear Bleed/Poison/Burn on yourself, gain {1} Arcane stacks, and trigger Fireball on all enemies at {2}% power if Fireball is owned (otherwise deal {3}% attack Fire damage to all enemies).", first = new[] { 20, 30 }, second = new[] { 5, 8 }, third = new[] { 50, 75 }, fourth = new[] { 80, 120 } },
            new SkillDef { id = "time_stop", name = "Time Stop", classId = "spellweaver", tier = 3, text = @"The first time you start a round below {0}% max HP, all living enemies skip their next action and your next {1} landed attacks deal +{2}% damage. Once per battle.", first = new[] { 35, 45 }, second = new[] { 2, 3 }, third = new[] { 25, 40 } },
            new SkillDef { id = "mimicry", name = "Mimicry", classId = "spellweaver", tier = 3, text = @"At battle start, copy one trait from the strongest enemy. Boss: +{0}% damage vs bosses and gain {1} Arcane stacks; Multi-hit: first spell repeats at {2}% power; Regeneration: heal {3}% max HP at round start; Pierce: spells ignore {4}% defense; Default: +{5}% crit chance.", first = new[] { 8, 12 }, second = new[] { 1, 2 }, third = new[] { 35, 50 }, fourth = new[] { 1, 2 }, fifth = new[] { 15, 25 }, sixth = new[] { 10, 15 }, requiresMaxed = new[] { "simulacrum" } },
            new SkillDef { id = "martyrs_vow", name = "Martyr's Vow", classId = "paladin", tier = 2, text = @"Barrier absorption stores {0}% of absorbed damage as Zeal (cap {1}% max HP). Consecration consumes all Zeal and adds 100% of the stored amount to its total damage (split normally). If your barrier breaks, stored Zeal is released as damage to all enemies equal to the stored amount, then Zeal resets.", first = new[] { 35, 50 }, second = new[] { 10, 16 }, requiresMaxed = new[] { "sacred_shield" }, excludes = new[] { "unburdened_faith" } },
            new SkillDef { id = "unburdened_faith", name = "Unburdened Faith", classId = "paladin", tier = 2, text = @"You cannot gain a barrier. Any attempted barrier gain instead heals you for {0}% of that amount (overheal is lost) and does not count as a barrier gain for Aegis Pulse or Radiance. While you have no barrier, take {1}% less damage; if Retribution is owned, it triggers on every enemy hit even when no barrier absorbs damage.", first = new[] { 50, 75 }, second = new[] { 6, 10 }, requiresMaxed = new[] { "aegis_of_faith" }, excludes = new[] { "martyrs_vow" } },
            new SkillDef { id = "sword_of_faith", name = "Sword of Faith", classId = "paladin", tier = 2, text = @"Your attacks add bonus damage equal to {0}% of your defense.", first = new[] { 30, 50 }, requiresMaxed = new[] { "crusaders_smite" }, excludes = new[] { "sanctified_strikes" } },
            new SkillDef { id = "sanctified_strikes", name = "Sanctified Strikes", classId = "paladin", tier = 2, text = @"Every {0} landed turn attacks while your barrier is active casts a focused Consecration on the target at {1}% of normal Consecration damage.", first = new[] { 3, 2 }, second = new[] { 45, 65 }, requiresMaxed = new[] { "consecration" }, excludes = new[] { "sword_of_faith" } },
            new SkillDef { id = "verdict_of_the_just", name = "Verdict of the Just", classId = "paladin", tier = 2, text = @"When Judgment's stun is blocked by boss immunity, instead deal +{0}% attack bonus damage and grant a barrier equal to {1}% max HP. Stunned enemies take +{2}% damage from you.", first = new[] { 50, 80 }, second = new[] { 4, 6 }, third = new[] { 15, 25 }, requiresMaxed = new[] { "judgment" }, excludes = new[] { "righteous_fury" } },
            new SkillDef { id = "righteous_fury", name = "Righteous Fury", classId = "paladin", tier = 2, text = @"Each critical hit counts as {0} extra landed attacks toward your next Judgment and grants a barrier equal to {1}% max HP.", first = new[] { 1, 2 }, second = new[] { 2, 3 }, requiresMaxed = new[] { "judgment" }, excludes = new[] { "verdict_of_the_just" } },
            new SkillDef { id = "sanctified_flame", name = "Sanctified Flame", classId = "paladin", tier = 2, text = @"Battle healing deals {0}% of actual HP restored as damage split across all enemies. Once per round, overheal becomes a barrier equal to {1}% of the excess.", first = new[] { 60, 90 }, second = new[] { 25, 40 }, requiresMaxed = new[] { "radiant_ward" }, excludes = new[] { "dawnfire_brand" } },
            new SkillDef { id = "dawnfire_brand", name = "Dawnfire Brand", classId = "paladin", tier = 2, text = @"The first landed attack each round while your barrier is active applies Dawnburn to the target for 2 turns ({0}% max HP per turn). Enemies burning from Dawnburn take +{1}% damage from Smite and Consecration.", first = new[] { 3, 5 }, second = new[] { 10, 15 }, requiresMaxed = new[] { "consecration" }, excludes = new[] { "sanctified_flame" } },
            new SkillDef { id = "charged_faith", name = "Charged Faith", classId = "paladin", tier = 2, text = @"Gaining a barrier or being healed grants 1 Charge (max {0}; once per barrier gain/heal event). At max Charges, your next Consecration triggers twice; the second cast deals {1}% power, then Charges reset.", first = new[] { 3, 2 }, second = new[] { 75, 100 }, requiresMaxed = new[] { "consecration" }, excludes = new[] { "battle_trance" } },
            new SkillDef { id = "battle_trance", name = "Battle Trance", classId = "paladin", tier = 2, text = @"Each landed turn attack grants 1 Trance stack (max {0}): +{1}% attack per stack for the fight; at max stacks also gain +{2}% crit chance.", first = new[] { 4, 6 }, second = new[] { 4, 6 }, third = new[] { 10, 15 }, requiresMaxed = new[] { "devout_strike" }, excludes = new[] { "charged_faith" } },
            new SkillDef { id = "chains_of_light", name = "Chains of Light", classId = "paladin", tier = 2, text = @"When Judgment triggers, its stun also chains to one other enemy for 1 turn if stoppable. Stunned enemies take +{0}% damage from Consecration.", first = new[] { 10, 15 }, requiresMaxed = new[] { "judgment" } },
            new SkillDef { id = "penitents_fury", name = "Penitent's Fury", classId = "paladin", tier = 2, text = @"Taking health damage grants 1 Penance stack (max {0}): +{1}% attack and +{2}% damage reduction per stack for the fight.", first = new[] { 5, 7 }, second = new[] { 4, 6 }, third = new[] { 2, 3 }, requiresMaxed = new[] { "retribution" } },
            new SkillDef { id = "standard_of_dawn", name = "Standard of Dawn", classId = "paladin", tier = 2, text = @"At battle start, plant a banner for {0} rounds: Consecration, Retribution, and Smite deal +{1}% damage. When the banner expires, heal {2}% max HP.", first = new[] { 4, 5 }, second = new[] { 20, 30 }, third = new[] { 5, 8 }, requiresMaxed = new[] { "consecration" } },
            new SkillDef { id = "wrathful_reckoning", name = "Wrathful Reckoning", classId = "paladin", tier = 2, text = @"When your barrier breaks, your next {0} attacks deal +{1}% damage and cannot miss.", first = new[] { 2, 3 }, second = new[] { 30, 50 }, requiresMaxed = new[] { "radiant_ward" } },
            new SkillDef { id = "vengeful_mark", name = "Vengeful Mark", classId = "paladin", tier = 2, text = @"An enemy that hits you becomes Vengeful for 2 turns. Your next attack against a Vengeful enemy cannot miss and deals +{0}% damage, consuming the mark.", first = new[] { 30, 50 }, requiresMaxed = new[] { "retribution" } },
            new SkillDef { id = "aegis_pulse", name = "Aegis Pulse", classId = "paladin", tier = 2, text = @"Gaining a barrier deals {0}% attack + {1}% defense to all enemies, once per round.", first = new[] { 25, 40 }, second = new[] { 25, 40 }, requiresMaxed = new[] { "sacred_shield" } },
            new SkillDef { id = "stalwart_heart", name = "Stalwart Heart", classId = "paladin", tier = 2, text = @"Once per battle when you fall below 40% HP, take {0}% less damage for 2 rounds and heal {1}% max HP at the start of each of those 2 rounds.", first = new[] { 20, 30 }, second = new[] { 5, 8 }, requiresMaxed = new[] { "lay_on_hands" } },
            new SkillDef { id = "holy_charge", name = "Holy Charge", classId = "paladin", tier = 2, text = @"Your first attack each battle deals +{0}% damage, cannot miss, and grants a barrier equal to {1}% max HP. If it kills, gain an extra attack.", first = new[] { 50, 80 }, second = new[] { 5, 8 }, requiresMaxed = new[] { "crusaders_smite" } },
            new SkillDef { id = "shield_bash", name = "Shield Bash", classId = "paladin", tier = 2, text = @"Every {0} barrier absorptions stun the attacker for 1 turn and deal {1}% attack + {2}% defense damage to it.", first = new[] { 3, 2 }, second = new[] { 40, 60 }, third = new[] { 80, 120 }, requiresMaxed = new[] { "aegis_of_faith" } },
            new SkillDef { id = "relic_of_the_dawn", name = "Relic of the Dawn", classId = "paladin", tier = 2, text = @"At battle start, gain one random Dawn Blessing: Blade +{0}% attack; Wall +{1}% defense; Mending +{2}% healing received; Ward +{3}% barrier strength.", first = new[] { 15, 25 }, second = new[] { 15, 25 }, third = new[] { 20, 30 }, fourth = new[] { 15, 25 }, requiresMaxed = new[] { "sacred_shield" } },
            new SkillDef { id = "unbroken_oath", name = "Unbroken Oath", classId = "paladin", tier = 3, text = @"Once per battle, lethal damage instead leaves you at 1 HP. Your barrier bursts, dealing stored Zeal + {0}% defense damage to all enemies, and you heal {1}% max HP.", first = new[] { 80, 120 }, second = new[] { 10, 15 }, requiresMaxed = new[] { "martyrs_vow" } },
            new SkillDef { id = "radiant_paragon", name = "Radiant Paragon", classId = "paladin", tier = 3, text = @"Healing, barrier absorption, and stunning each grant 1 Radiance (max {0}; barrier absorption max once per enemy turn). At max Radiance, your next landed attack is a guaranteed Judgment critical hit and heals {1}% max HP, then Radiance resets.", first = new[] { 6, 5 }, second = new[] { 6, 8 } },
            new SkillDef { id = "eternal_sanctum", name = "Eternal Sanctum", classId = "paladin", tier = 3, text = @"Consecration also triggers at round start without an active barrier at {0}% power (if barrier is active, only the normal full Consecration triggers). Each heal grants 1 Sanctum stack (max 3): your next Consecration deals +{1}% damage per stack, then stacks reset.", first = new[] { 50, 75 }, second = new[] { 10, 15 } },
            new SkillDef { id = "crusaders_ascension", name = "Crusader's Ascension", classId = "paladin", tier = 3, text = @"Smite and Judgment each grant 1 Crusade stack (max {0}): +{1}% attack and +{2}% defense per stack for the fight. At max stacks, every 3rd landed attack triggers both Smite and Judgment together.", first = new[] { 6, 4 }, second = new[] { 4, 6 }, third = new[] { 2, 3 } },
            new SkillDef { id = "host_of_light", name = "Host of Light", classId = "paladin", tier = 3, text = @"Every 3rd round, a Spirit Paladin fights for 2 rounds. It attacks for {0}% attack + defense and casts Consecration at 50% power.", first = new[] { 50, 75 }, requiresMaxed = new[] { "relic_of_the_dawn" } },
            new SkillDef { id = "everlasting_sanctuary", name = "Everlasting Sanctuary", classId = "paladin", tier = 3, text = @"At round start, if your barrier is below {0}% max HP, restore it to that amount.", first = new[] { 4, 6 } },
            new SkillDef { id = "guilty_verdict", name = "Guilty Verdict", classId = "paladin", tier = 3, text = @"Enemies stunned or hit by Judgment become Guilty for {0} turns: they take +{1}% damage from you and cannot regenerate. On death, Guilt spreads to the nearest living enemy with refreshed duration.", first = new[] { 2, 3 }, second = new[] { 20, 30 }, requiresMaxed = new[] { "chains_of_light" } },
            new SkillDef { id = "final_judgment", name = "Final Judgment", classId = "paladin", tier = 3, text = @"Judgment counts each landed attack twice toward its trigger, doubling its trigger rate. Judgment bonus damage ignores {0}% of target defense and gains +{1}% bonus damage.", first = new[] { 50, 75 }, second = new[] { 25, 40 }, requiresMaxed = new[] { "chains_of_light" } },
            new SkillDef { id = "sunforged_avatar", name = "Sunforged Avatar", classId = "paladin", tier = 3, text = @"While your barrier is active, attacks and Consecration gain bonus damage equal to {0}% defense. Once per round when your barrier breaks, deal {1}% defense damage to all enemies and gain a barrier equal to {2}% max HP.", first = new[] { 35, 50 }, second = new[] { 80, 120 }, third = new[] { 8, 12 } },
            new SkillDef { id = "choir_of_dawn", name = "Choir of Dawn", classId = "paladin", tier = 3, text = @"Every heal triggers a free Consecration at {0}% power even without a barrier (once per round), and healing you receive is increased by +{1}%.", first = new[] { 40, 60 }, second = new[] { 15, 25 }, requiresMaxed = new[] { "sanctified_flame" } },
            new SkillDef { id = "avatar_of_retribution", name = "Avatar of Retribution", classId = "paladin", tier = 3, text = @"Retribution triggers once on every enemy hit, whether or not your barrier absorbed damage, and gains bonus damage equal to {0}% defense; each Retribution splashes {1}% of its damage to all other enemies.", first = new[] { 100, 150 }, second = new[] { 40, 60 } }
            };
        }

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

        static bool IsExcludedByOwnedSkill(RunData run, SkillDef skill)
        {
            if (run == null || skill == null || skill.excludes == null) return false;
            foreach (var excludedId in skill.excludes)
                if (Level(run, excludedId) > 0) return true;
            return false;
        }

        public static string ExcludedByName(RunData run, SkillDef skill)
        {
            if (run == null || skill == null || skill.excludes == null) return "";
            foreach (var excludedId in skill.excludes)
                if (Level(run, excludedId) > 0)
                {
                    var chosen = Find(excludedId);
                    return chosen != null ? chosen.name : excludedId;
                }
            return "";
        }

        // Remove stale choices after a skill is learned, then refill using normal offer rules.
        public static void CleanOffers(RunData run, List<string> offers, Random rng)
        {
            if (run == null || offers == null) return;
            offers.RemoveAll(id => !IsOfferEligible(run, id));
            RefillOffers(run, offers, rng);
        }

        public static bool CanLearn(RunData run, SkillDef skill)
        {
            if (run == null || skill == null || skill.classId != Classes.OrDefault(run.classId).id) return false;
            if (IsExcludedByOwnedSkill(run, skill)) return false;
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
            if (run == null) return "No active run";
            string excludedBy = ExcludedByName(run, skill);
            if (!string.IsNullOrEmpty(excludedBy)) return "Excluded by " + excludedBy;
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
                        string branchBlock = ExcludedByName(run, required);
                        if (!string.IsNullOrEmpty(branchBlock)) return "Excluded by " + branchBlock;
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
            if (run == null || run.skills == null) return 0;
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
            int[] values = which == 0 ? skill.first : which == 1 ? skill.second : which == 2 ? skill.third
                : which == 3 ? skill.fourth : which == 4 ? skill.fifth : which == 5 ? skill.sixth
                : which == 6 ? skill.seventh : skill.eighth;
            return SkillDef.At(values, level);
        }

        public static void Learn(RunData run, string id)
        {
            if (run == null || Find(id) == null) return;
            if (run.skills == null) run.skills = new List<SkillLevel>();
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
            if (run == null) return list;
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
            if (run == null) return list;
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
            if (offers == null || run == null) return;
            offers.RemoveAll(id => !IsOfferEligible(run, id));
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
            if (run == null) return false;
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
