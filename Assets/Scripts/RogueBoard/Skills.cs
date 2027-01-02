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
        public int[] first, second, third, fourth, fifth, sixth, seventh, eighth;
        public int tier = 1;
        public string[] requiresMaxed;
        public string[] excludes;
        public string text;
        public string[] rankText;
        public string[] requires;
        public string modifies;
        public string[] needs;
        public int trigger = -1;

        public const string BaseColor = "#B8B8C4", BonusColor = "#FFE45C";
        public const int MaxTrigger = 100;

        public static string Highlight(string words) => $"<color={BonusColor}>{words}</color>";

        public int MaxLevel => first.Length;

        public string Describe(int level, int bonus = 0)
        {
            if (rankText != null && rankText.Length >= level) return rankText[level - 1];
            var numbers = new object[] { At(first, level), At(second, level), At(third, level),
                At(fourth, level), At(fifth, level), At(sixth, level), At(seventh, level), At(eighth, level) };
            string template = text;
            if (trigger >= 0)
            {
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

    public static class Skills
    {
        // Shadowblade
        public const string Afterimage = "afterimage", Opportunity = "opportunity", Backstab = "backstab",
            Vanish = "vanish", ShadowStep = "shadow_step", Poison = "poison_blade", Instinct = "instinct",
            Smoke = "smoke_bomb", Evasion = "evasion", DeathMark = "death_mark";
        public const string PhantomForm = "phantom_form", MirrorStrike = "mirror_strike",
            VenomousEdge = "venomous_edge", Hemorrhage = "hemorrhage", Precision = "precision",
            ShadowPiercer = "shadow_piercer", EvasionBurst = "evasion_burst", GhostStep = "ghost_step",
            SilentStrike = "silent_strike", ToxicMastery = "toxic_mastery", CorrosiveVenom = "corrosive_venom",
            TargetWeakness = "target_weakness", SmokeMastery = "smoke_mastery", PerfectDodge = "perfect_dodge",
            ChainAssassination = "chain_assassination", CascadingDeath = "cascading_death";
        // Shadowblade Tier 2/3 skills
        public const string Exsanguinate = "exsanguinate", WitheringMiasma = "withering_miasma",
            TwinFang = "twin_fang", AcrobaticAssault = "acrobatic_assault",
            Blindspot = "blindspot", ReapersDue = "reapers_due",
            BloodOath = "blood_oath", VanishingAct = "vanishing_act",
            Momentum = "momentum", GracefulLethality = "graceful_lethality",
            UmbralEcho = "umbral_echo", MarkedForDeath = "marked_for_death",
            ToxicBloom = "toxic_bloom", SanguineTonic = "sanguine_tonic",
            Caltrops = "caltrops", LaceratingStrikes = "lacerating_strikes",
            ToxicReflex = "toxic_reflex", CruelIntent = "cruel_intent",
            MiasmicVeil = "miasmic_veil", FanOfKnives = "fan_of_knives";
        public const string CrimsonTide = "crimson_tide", CourtOfShadows = "court_of_shadows",
            DeathIncarnate = "death_incarnate", Nightfall = "nightfall",
            DeathsEncore = "deaths_encore", Plaguefather = "plaguefather",
            Shatterpoint = "shatterpoint", ShadowTwin = "shadow_twin",
            AssassinsContract = "assassins_contract", PerfectForm = "perfect_form";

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
        // Spellweaver Tier 2/3 skills
        public const string AbsoluteZero = "absolute_zero", Aetherflow = "aetherflow",
            ArcaneRitual = "arcane_ritual", ArcaneSingularity = "arcane_singularity",
            BloodOfTheArcane = "blood_of_the_arcane", Cinderstorm = "cinderstorm",
            Conflagration = "conflagration", ElementalAttunement = "elemental_attunement",
            ElementalHarmony = "elemental_harmony", EventHorizon = "event_horizon",
            ExplosiveRune = "explosive_rune", Flashpoint = "flashpoint",
            FocusedCasting = "focused_casting", FrostboundHeart = "frostbound_heart",
            GlacialAegis = "glacial_aegis", Hypothermia = "hypothermia",
            Icicle = "icicle", LivingSpellbook = "living_spellbook",
            ManaBurn = "mana_burn", ManaFont = "mana_font",
            MeteorFall = "meteor_fall", Mimicry = "mimicry",
            PhoenixRebirth = "phoenix_rebirth", PrismaticInfusion = "prismatic_infusion",
            ReactiveWard = "reactive_ward", Simulacrum = "simulacrum",
            SpellEcho = "spell_echo", Spellbreak = "spellbreak", Stormwell = "stormwell",
            TimeSlip = "time_slip", TimeStop = "time_stop";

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
        // Paladin Tier 2/3 skills
        public const string AegisPulse = "aegis_pulse", BattleTrance = "battle_trance",
            ChainsOfLight = "chains_of_light", ChargedFaith = "charged_faith",
            ChoirOfDawn = "choir_of_dawn", CrusadersAscension = "crusaders_ascension",
            DawnfireBrand = "dawnfire_brand", EternalSanctum = "eternal_sanctum",
            EverlastingSanctuary = "everlasting_sanctuary", FinalJudgment = "final_judgment",
            GuiltyVerdict = "guilty_verdict", HolyCharge = "holy_charge",
            HostOfLight = "host_of_light", MartyrsVow = "martyrs_vow",
            PenitentsFury = "penitents_fury", RadiantParagon = "radiant_paragon",
            RelicOfTheDawn = "relic_of_the_dawn", RighteousFury = "righteous_fury",
            SanctifiedFlame = "sanctified_flame", SanctifiedStrikes = "sanctified_strikes",
            ShieldBash = "shield_bash", StalwartHeart = "stalwart_heart",
            StandardOfDawn = "standard_of_dawn", SunforgedAvatar = "sunforged_avatar",
            SwordOfFaith = "sword_of_faith", UnbrokenOath = "unbroken_oath",
            UnburdenedFaith = "unburdened_faith", VengefulMark = "vengeful_mark",
            VerdictOfTheJust = "verdict_of_the_just", WrathfulReckoning = "wrathful_reckoning",
            AvatarOfRetribution = "avatar_of_retribution";

        // Blade Charmer (Tier 1)
        public const string DaggerFan = "dagger_fan", ConjureGreataxe = "conjure_greataxe",
            WhirlingBlades = "whirling_blades", BladeWard = "blade_ward", BladeCommand = "blade_command",
            ArcaneEdge = "arcane_edge", HailOfKnives = "hail_of_knives", MirrorWard = "mirror_ward",
            TitansSwing = "titans_swing", GrandArmory = "grand_armory";
        public const string Hailstorm = "hailstorm", SerratedVolley = "serrated_volley",
            CleavingArc = "cleaving_arc", ExecutionersArc = "executioners_arc", Everblade = "everblade",
            RazorOrbit = "razor_orbit", GuardingOrbit = "guarding_orbit", ShatterGuard = "shatter_guard",
            FocusedBarrage = "focused_barrage", VolleyReturn = "volley_return", ResonantEdge = "resonant_edge",
            BladeEcho = "blade_echo", PiercingKnives = "piercing_knives", RainingSteel = "raining_steel",
            ShatteredReprise = "shattered_reprise", MirrorEdge = "mirror_edge", Earthshaker = "earthshaker",
            BladeForge = "blade_forge", MyriadBlades = "myriad_blades", MasterConductor = "master_conductor";

        // Duelist (Tier 1)
        public const string DuelistPrecision = "duelist_precision", Parry = "parry",
            FocusedStrike = "focused_strike", BladeDance = "blade_dance", Flurry = "flurry",
            Disarm = "disarm", Feint = "feint", VitalPoint = "vital_point",
            LastStand = "last_stand", DuelistsPledge = "duelists_pledge";
        public const string LethalPrecision = "lethal_precision", CriticalMastery = "critical_mastery",
            RiposteMastery = "riposte_mastery", DefensiveRiposte = "defensive_riposte",
            Concentration = "concentration", FocusedMind = "focused_mind", WhirlingBlade = "whirling_blade",
            BladeDanceMastery = "blade_dance_mastery", BladeStorm = "blade_storm", EndlessBlades = "endless_blades",
            SilencingFlourish = "silencing_flourish", RuthlessDisarm = "ruthless_disarm",
            Misdirection = "misdirection", FeintMastery = "feint_mastery", Executioner = "executioner",
            VitalMastery = "vital_mastery", LastBreath = "last_breath", UndyingEdge = "undying_edge",
            DuelistsHonor = "duelists_honor", PledgeMastery = "pledge_mastery";

        // Summoner (Tier 1)
        public const string CallSpiritWolf = "call_spirit_wolf", SparkWisp = "spark_wisp",
            HealingTotem = "healing_totem", StoneTotem = "stone_totem", FeralBond = "feral_bond",
            TotemMastery = "totem_mastery", SpiritFeast = "spirit_feast", RiteOfTheHunt = "rite_of_the_hunt",
            AncestralGuard = "ancestral_guard", AvatarOfTheWild = "avatar_of_the_wild";
        public const string AlphaWolf = "alpha_wolf", TwinHowl = "twin_howl", BlazingWisp = "blazing_wisp",
            EchoingSpark = "echoing_spark", SoothingTotem = "soothing_totem", RenewingTotem = "renewing_totem",
            ReinforcedStone = "reinforced_stone", SturdyTotem = "sturdy_totem", PackLeader = "pack_leader",
            SpiritLink = "spirit_link", EndlessHunger = "endless_hunger", SpiritBurst = "spirit_burst",
            HuntersRhythm = "hunters_rhythm", FeralHunt = "feral_hunt", ElderWard = "elder_ward",
            SpiritAegis = "spirit_aegis", PrimalFury = "primal_fury", EnduringWilds = "enduring_wilds";

        static readonly string[] DodgeSources = { Afterimage, Vanish };

        static readonly SkillDef[] Tier1 =
        {
            Skill(Afterimage, "Afterimage", "{0}% to dodge, then counter for {1}% damage", null,
                new[] { 28, 38 }, new[] { 120, 140 }),
            Trigger(Skill(Opportunity, "Opportunity Strike", "{0}% to Bleed: {1}% of max HP per stack, per turn, 3 turns. Bled enemies take 10% less defense per stack", null,
                new[] { 30, 35, 40, 45, 50 }, new[] { 4, 5, 6, 7, 8 }), 0),
            Skill(Backstab, "Backstab", "First attack each turn: {0}% to crit for {1}% damage", null,
                new[] { 80, 90, 100 }, new[] { 275, 275, 275 }),
            Skill(Vanish, "Vanish", "Below {0}% HP: dodge the next {1} attacks, once per battle", null,
                new[] { 60, 60 }, new[] { 2, 3 }),
            Skill(ShadowStep, "Shadow Step", "After a dodge, next attack deals +{0}%", DodgeSources,
                new[] { 35, 50, 70, 90 }),
            Trigger(Skill(Poison, "Poison Blade", "{0}% to poison: {1}% of max HP plus {3}% of attack per stack, per turn, {2} turns", null,
                new[] { 30, 35, 40, 50 }, new[] { 2, 2, 2, 3 }, new[] { 2, 3, 3, 3 }, new[] { 5, 10, 15, 20 }), 0),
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
            Mod(SilentStrike, "Silent Strike", ShadowStep, "Shadow Step hit: the target's next attack has +{0}% chance to miss", new[] { 35 }),
            Mod(ToxicMastery, "Toxic Mastery", Poison, "Poison now stacks", new[] { 1 }),
            Mod(CorrosiveVenom, "Corrosive Venom", Poison, "Poisoned enemies take +{0}% damage", new[] { 10, 15 }),
            Mod(TargetWeakness, "Target Weakness", Instinct, "+{0}% crit chance against weakened enemies", new[] { 10 }),
            Mod(SmokeMastery, "Smoke Mastery", Smoke, "Blinded enemies take +{0}% damage", new[] { 15 }),
            Mod(PerfectDodge, "Perfect Dodge", Evasion, "At max bonus: a sure dodge and {0}% counter, once a fight", new[] { 200 }),
            Mod(ChainAssassination, "Chain Assassination", DeathMark, "Death Mark splash also causes Bleed", new[] { 1 }),
            Mod(CascadingDeath, "Cascading Death", DeathMark, "Splash chains to a third enemy at {0}%", new[] { 50, 75 }),

            Spell(Buildup, "Arcane Buildup", "Each attack adds a stack: +{0}% damage each, max {1}",
                new[] { 8, 10 }, new[] { 12, 15 }),
            Trigger(Spell(ChainLightning, "Chain Lightning", "{0}% per attack: lightning jumps to {2} more enemies, each jump deals {1}% of the last hit",
                new[] { 15, 20, 25, 30 }, new[] { 80, 90, 100, 110 }, new[] { 1, 2, 2, 3 }), 0),
            Trigger(Spell(FrostNova, "Frost Nova", "On a kill, {0}% to give all enemies Frostbite for {1} round(s): {2}% of attack each round, and +20% chance to miss",
                new[] { 100, 80, 100 }, new[] { 1, 2, 2 }, new[] { 40, 40, 40 }), 0),
            Trigger(Spell(Overcharge, "Overcharge", "{0}% for an attack to deal double damage", new[] { 20, 24, 28, 33 }), 0),
            Needs(Spell(ArcaneShield, "Arcane Shield", "At {0} stacks, gain a shield equal to {1}% of max HP; shields absorb 75% of incoming damage and 25% still hits health",
                new[] { 4, 3, 2 }, new[] { 15, 18, 22 }), Buildup),
            Trigger(Spell(Fireball, "Fireball", "{0}% to hit the target again for {1}%",
                new[] { 30, 35, 40, 50 }, new[] { 150, 160, 175, 190 }), 0),
            Spell(ManaSiphon, "Mana Siphon", "Heal {0}% of max HP whenever a skill triggers", new[] { 2, 4, 6, 8 }),
            Needs(Spell(Intelligence, "Arcane Intelligence", "Every {0} stacks: +10% Overcharge, max +{1}%",
                new[] { 5, 4, 3 }, new[] { 25, 30, 35 }), Buildup, Overcharge),
            Trigger(Spell(Telekinesis, "Telekinesis",
                "{0}% when your attack lands to throw a rock: {1}% attack as damage, and the enemy deals {2}% less damage for {3} rounds",
                new[] { 20, 20, 20 }, new[] { 150, 150, 150 }, new[] { 35, 35, 35 }, new[] { 2, 2, 2 }), 0),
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
            SpellMod(GravityWell, "Gravity Well", Telekinesis, "Telekinesis",
                "Telekinesis drags other enemies in for {0}% of attack", new[] { 25 }),
            SpellMod(ForceField, "Force Field", Telekinesis, "Telekinesis", "Telekinesis grants a shield equal to {0}% of max HP; shields absorb 75% of incoming damage and 25% still hits health", new[] { 10 }),
            SpellMod(ElementalMastery, "Elemental Mastery", ElementalSurge, "Elemental Surge",
                "Skill triggers have +{0}% chance", new[] { 10 }),
            SpellMod(Prismatic, "Prismatic Surge", ElementalSurge, "Elemental Surge",
                "Lightning bounces deal +{0}% damage", new[] { 25 }),

            // Spellweaver T2
            new SkillDef { id = Conflagration, name = "Conflagration", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Fireball }, excludes = new[] { Icicle }, first = new[] { 10, 18 }, second = new[] { 12, 20 }, text = "Burning enemies take +{0}% damage from you. When a Burning enemy dies, it explodes for {1}% of its max HP to all other enemies and ignites them for 1 turn." },
            new SkillDef { id = Icicle, name = "Icicle", classId = "spellweaver", tier = 2, requiresMaxed = new[] { FrostNova }, excludes = new[] { Conflagration }, first = new[] { 3, 2 }, second = new[] { 70, 100 }, text = "Every {0}th landed attack hurls an icicle for {1}% attack and Chills the target for 2 turns." },
            new SkillDef { id = Flashpoint, name = "Flashpoint", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Fireball }, excludes = new[] { Hypothermia }, first = new[] { 40, 70 }, second = new[] { 1, 2 }, text = "When Fireball hits a Burning enemy, consume its Burn and deal remaining Burn damage plus {0}% attack. If this kills, spread Burn to {1} other enemies for 2 turns." },
            new SkillDef { id = Hypothermia, name = "Hypothermia", classId = "spellweaver", tier = 2, requiresMaxed = new[] { FrostNova }, excludes = new[] { Flashpoint }, first = new[] { 25, 35 }, text = "Enemies that were Frozen, Stunned, or Pushed deal {0}% less damage for 2 turns after that control ends." },
            new SkillDef { id = ArcaneRitual, name = "Arcane Ritual", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Buildup }, excludes = new[] { Simulacrum }, first = new[] { 3, 2 }, second = new[] { 50, 75 }, text = "At round start every {0}th round, cast your learned Fireball and Chain Lightning at {1}% power." },
            new SkillDef { id = Simulacrum, name = "Simulacrum", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Buildup }, excludes = new[] { ArcaneRitual }, first = new[] { 50, 75 }, text = "The first successful Fireball, Chain Lightning, or Frost Nova trigger each round repeats at {0}% power." },
            new SkillDef { id = ManaBurn, name = "Mana Burn", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Overcharge }, excludes = new[] { FocusedCasting }, first = new[] { 2, 3 }, second = new[] { 10, 15 }, third = new[] { 10, 15 }, text = "Overcharged attacks apply Mana Burn for {0} turns: the target takes +{1}% spell damage and deals {2}% less damage." },
            new SkillDef { id = FocusedCasting, name = "Focused Casting", classId = "spellweaver", tier = 2, requiresMaxed = new[] { ManaSiphon }, excludes = new[] { ManaBurn }, first = new[] { 20, 30 }, text = "If you took no health damage from enemies last round, your attacks and spells deal +{0}% this round." },
            new SkillDef { id = EventHorizon, name = "Event Horizon", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Telekinesis }, excludes = new[] { Spellbreak }, first = new[] { 15, 25 }, second = new[] { 60, 100 }, third = new[] { 1, 2 }, text = "Frozen, Stunned, or Pushed enemies take +{0}% damage from you. When that control ends, deal {1}% attack and gain {2} Arcane stacks." },
            new SkillDef { id = Spellbreak, name = "Spellbreak", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Telekinesis }, excludes = new[] { EventHorizon }, first = new[] { 4, 3 }, second = new[] { 10, 15 }, text = "Every {0}th landed attack Silences the target for 1 turn; Silenced enemies take +{1}% spell damage." },
            new SkillDef { id = SpellEcho, name = "Spell Echo", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Buildup }, first = new[] { 6, 9 }, second = new[] { 18, 27 }, text = "Each successful skill trigger grants 1 Arcane stack and +{0}% damage this round (max 3 triggers: +{1}%)." },
            new SkillDef { id = Stormwell, name = "Stormwell", classId = "spellweaver", tier = 2, requiresMaxed = new[] { ChainLightning }, first = new[] { 2, 3 }, text = "Chain Lightning grants a shield equal to {0}% max HP per enemy struck and 1 Arcane stack per enemy struck, once per trigger." },
            new SkillDef { id = ReactiveWard, name = "Reactive Ward", classId = "spellweaver", tier = 2, requiresMaxed = new[] { ArcaneShield }, first = new[] { 25, 40 }, text = "When your shield absorbs damage from a hit, gain 1 Arcane stack and deal {0}% attack to the attacker." },
            new SkillDef { id = ExplosiveRune, name = "Explosive Rune", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Fireball }, first = new[] { 70, 100 }, second = new[] { 1, 2 }, text = "Fireball brands its target with Explosive Rune for 2 turns. When the brand expires or the target dies, it detonates for {0}% attack to all other enemies and burns them for {1} turns." },
            new SkillDef { id = PrismaticInfusion, name = "Prismatic Infusion", classId = "spellweaver", tier = 2, requiresMaxed = new[] { ElementalSurge }, first = new[] { 3, 2 }, second = new[] { 2, 3 }, text = "Every {0}th landed attack applies a random Elemental Mark for {1} turns: Fire (Burning), Frost (Chilled), or Lightning (Shocked)." },
            new SkillDef { id = ElementalAttunement, name = "Elemental Attunement", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Buildup }, first = new[] { 30, 50 }, text = "The first spell you cast each round deals +{0}% damage and applies its matching Elemental Mark for 2 turns." },
            new SkillDef { id = GlacialAegis, name = "Glacial Aegis", classId = "spellweaver", tier = 2, requiresMaxed = new[] { ArcaneShield }, first = new[] { 20, 30 }, second = new[] { 10, 15 }, third = new[] { 2, 3 }, text = "When your shield absorbs damage from a hit, Chill the attacker for {3} turns; Chilled enemies deal {0}% less damage and take +{1}% from Frost effects." },
            new SkillDef { id = BloodOfTheArcane, name = "Blood of the Arcane", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Buildup }, first = new[] { 3, 2 }, second = new[] { 2, 3 }, text = "The first spell you cast each round costs {0}% max HP and grants {1} Arcane stacks." },
            new SkillDef { id = Aetherflow, name = "Aetherflow", classId = "spellweaver", tier = 2, requiresMaxed = new[] { ManaSiphon }, first = new[] { 1, 2 }, second = new[] { 40, 60 }, third = new[] { 5, 8 }, text = "Healing grants {0} Arcane stacks (once per round); overheal becomes a shield equal to {1}% of excess, capped at {2}% max HP per round." },
            new SkillDef { id = TimeSlip, name = "Time Slip", classId = "spellweaver", tier = 2, requiresMaxed = new[] { Overcharge }, first = new[] { 3, 2 }, second = new[] { 1, 2 }, text = "Every {0}th round, at round start gain one extra attack and {1} Arcane stacks." },

            // Spellweaver T3
            new SkillDef { id = ArcaneSingularity, name = "Arcane Singularity", classId = "spellweaver", tier = 3, first = new[] { 3, 2 }, second = new[] { 20, 30 }, text = "Every {0}th round, when you reach max Arcane stacks, your next landed attack discharges all stacks for {1}% attack per stack to all enemies, then you regain half the stacks." },
            new SkillDef { id = Cinderstorm, name = "Cinderstorm", classId = "spellweaver", tier = 3, requiresMaxed = new[] { Conflagration }, first = new[] { 40, 60 }, second = new[] { 1, 2 }, third = new[] { 25, 40 }, text = "Fireball also hits all other enemies for {0}% of its damage and ignites them for {1} turns; all Burn damage you deal is increased by +{2}%." },
            new SkillDef { id = AbsoluteZero, name = "Absolute Zero", classId = "spellweaver", tier = 3, first = new[] { 3, 5 }, second = new[] { 40, 60 }, text = "Control effects last +1 turn. Controlling at least one enemy grants a {0}% max HP shield once per round. Controlled enemies that die shatter for {1}% attack to all other enemies." },
            new SkillDef { id = FrostboundHeart, name = "Frostbound Heart", classId = "spellweaver", tier = 3, first = new[] { 3, 2 }, second = new[] { 25, 40 }, third = new[] { 30, 50 }, text = "At round start, if no enemy is Frozen, Freeze the fastest enemy for 1 turn (bosses at most once every {0} rounds). Frozen enemies take +{1}% damage and shatter for {2}% of max HP on death." },
            new SkillDef { id = MeteorFall, name = "Meteor Fall", classId = "spellweaver", tier = 3, requiresMaxed = new[] { Flashpoint }, first = new[] { 4, 3 }, second = new[] { 80, 120 }, third = new[] { 50, 75 }, text = "Every {0}th round, a meteor hits all enemies for {1}% attack and burns them for 2 turns. If Fireball is owned, instead trigger Fireball on all enemies at {2}% power." },
            new SkillDef { id = ManaFont, name = "Mana Font", classId = "spellweaver", tier = 3, first = new[] { 5, 8 }, second = new[] { 2, 3 }, text = "Arcane stack cap +{0}; gain 2 Arcane stacks at round start; when stacks are spent, keep {1} stacks." },
            new SkillDef { id = LivingSpellbook, name = "Living Spellbook", classId = "spellweaver", tier = 3, first = new[] { 3, 2 }, second = new[] { 50, 75 }, text = "Summon an arcane familiar at battle start. It casts Fireball or Chain Lightning every {0}th round at {1}% power." },
            new SkillDef { id = ElementalHarmony, name = "Elemental Harmony", classId = "spellweaver", tier = 3, requiresMaxed = new[] { PrismaticInfusion }, first = new[] { 40, 60 }, second = new[] { 3, 4 }, third = new[] { 5, 8 }, text = "While Burning, Chilled/Frozen, and Shocked enemies exist, your spells repeat at {0}% power and each spell cast grants 1 Harmony stack (max {1}): +{2}% spell damage per stack." },
            new SkillDef { id = PhoenixRebirth, name = "Phoenix Rebirth", classId = "spellweaver", tier = 3, first = new[] { 20, 30 }, second = new[] { 5, 8 }, third = new[] { 50, 75 }, fourth = new[] { 80, 120 }, text = "Once per battle, survive lethal damage at {0}% max HP, clear Bleed/Poison/Burn, gain {1} Arcane stacks, and trigger Fireball on all enemies at {2}% power (or deal {3}% attack Fire damage)." },
            new SkillDef { id = TimeStop, name = "Time Stop", classId = "spellweaver", tier = 3, first = new[] { 35, 45 }, second = new[] { 2, 3 }, third = new[] { 25, 40 }, text = "The first time you start a round below {0}% max HP, all living enemies skip their next action and your next {1} landed attacks deal +{2}% damage." },
            new SkillDef { id = Mimicry, name = "Mimicry", classId = "spellweaver", tier = 3, requiresMaxed = new[] { Simulacrum }, first = new[] { 8, 12 }, second = new[] { 35, 50 }, third = new[] { 1, 2 }, fourth = new[] { 15, 25 }, fifth = new[] { 10, 15 }, text = "At battle start, copy one trait from the strongest enemy for the battle: Boss (+{0}% damage), Multi-hit (spell repeats at {1}% power), Regeneration (heal {2}% max HP/round), Pierce (ignore {3}% defense), or Default (+{4}% crit)." },

            Paladin(SacredShield, "Sacred Barrier", "At battle start, gain a barrier equal to {0}% of max HP; it absorbs 75% of incoming damage and 25% still hits health", new[] { 10, 14, 18 }),
            Paladin(LayOnHands, "Lay on Hands", "Once per battle below {0}% HP, heal {1}% of max HP", new[] { 50, 50, 50 }, new[] { 12, 16, 20 }),
            Trigger(Paladin(CrusaderSmite, "Crusader's Smite", "Attacks have a {0}% chance to deal +{1}% damage and grant a barrier equal to {2}% of max HP; barriers absorb 75% of incoming damage and 25% still hits health", new[] { 20, 25, 30 }, new[] { 30, 40, 50 }, new[] { 3, 4, 5 }), 0),
            Paladin(Consecration, "Consecration", "At round start while your barrier is active, deal {0}% attack plus 150% defense, split across enemies", new[] { 40, 55, 70 }),
            Paladin(AegisFaith, "Aegis of Faith", "While your barrier is active, take {0}% less damage", new[] { 8, 12, 16 }),
            Paladin(Retribution, "Retribution", "When your barrier absorbs damage, deal {0}% attack to the attacker", new[] { 35, 50, 65 }),
            Paladin(DevoutStrike, "Devout Strike", "Every {0} landed attacks, heal {1}% of max HP", new[] { 4, 3, 2 }, new[] { 4, 5, 6 }),
            Paladin(RadiantWard, "Radiant Ward", "In battle, healing also grants a barrier equal to {0}% of the HP restored; barriers absorb 75% of incoming damage and 25% still hits health", new[] { 25, 35, 45 }),
            Paladin(Judgment, "Judgment", "Every {0} landed attacks deal +{1}% damage and make the target take 20% more damage for 1 round", new[] { 5, 4 }, new[] { 60, 90 }),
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
            PaladinMod(SecondDawn, "Second Dawn", AvatarLight, "Avatar barrier-break trigger can happen twice per battle", new[] { 1 }),

            // Blade Charmer (Tier 1)
            BladeCharmer(DaggerFan, "Dagger Fan", "Dagger Hail conjures +{0} extra dagger(s) (each 35% attack)", new[] { 1, 2, 3 }),
            BladeCharmer(ConjureGreataxe, "Conjure Greataxe", "Greataxe deals {0}% attack (base 140%) and ignores {1}% defense", new[] { 150, 180, 210 }, new[] { 15, 25, 35 }),
            BladeCharmer(WhirlingBlades, "Whirling Blades", "Battle start: conjure 1 orbiting blade. End of round: each blade strikes the first living enemy for {0}% attack. Max 4 blades", new[] { 25, 35, 45 }),
            Trigger(BladeCharmer(BladeWard, "Blade Ward", "While you have 1+ orbiting blades, take {1}% less damage. When hit, {0}% chance to shatter 1 blade and reduce that hit by 50%", new[] { 20, 30, 40 }, new[] { 6, 9, 12 }), 0),
            BladeCharmer(BladeCommand, "Blade Command", "Every {0} attack(s), all orbiting blades launch at the primary target for {1}% attack each and shatter", new[] { 3, 2, 1 }, new[] { 50, 70, 90 }),
            BladeCharmer(ArcaneEdge, "Arcane Edge", "Weapon attacks gain +{0}% crit chance. The first weapon crit each turn conjures 1 orbiting blade", new[] { 6, 9, 12 }),
            Trigger(BladeCharmer(HailOfKnives, "Hail of Knives", "Attacks have {0}% chance to fling a spectral knife at every enemy for {1}% attack; if it hits 2+ enemies, conjure 1 blade", new[] { 25, 35, 45 }, new[] { 30, 40, 50 }), 0),
            BladeCharmer(MirrorWard, "Mirror Ward", "Once per battle, when you would fall below 1 HP while you have 1+ blade, survive at 1 HP, shatter all blades, gain a shield equal to {0}% max HP per blade shattered, then conjure 1 blade", new[] { 10, 16 }),
            BladeCharmer(TitansSwing, "Titan's Swing", "Greataxe consumes 1 orbiting blade to deal +{0}% damage; a kill refunds that blade", new[] { 30, 50, 70 }),
            BladeCharmer(GrandArmory, "Grand Armory", "Battle start: conjure {0} blades. Whenever you would conjure a blade at max (4), it launches at the primary target for {1}% attack instead (cannot chain)", new[] { 2, 3 }, new[] { 60, 90 }),

            BladeCharmerMod(Hailstorm, "Hailstorm", DaggerFan, "Dagger Hail also sends {0} dagger(s) at every other enemy (35% each)", new[] { 1, 2 }),
            BladeCharmerMod(SerratedVolley, "Serrated Volley", DaggerFan, "Dagger Hail crits conjure 1 blade (once per turn); daggers gain +{0}% crit chance", new[] { 8, 14 }),
            BladeCharmerMod(CleavingArc, "Cleaving Arc", ConjureGreataxe, "Greataxe also cleaves other enemies for 50% of its damage; with no others, +{0}% to primary", new[] { 15 }),
            BladeCharmerMod(ExecutionersArc, "Executioner's Arc", ConjureGreataxe, "Greataxe deals +{0}% damage to enemies below 50% HP; a kill conjures 1 blade", new[] { 20, 35 }),
            BladeCharmerMod(Everblade, "Everblade", WhirlingBlades, "Battle start conjures +{0} additional blade(s)", new[] { 1, 2 }),
            BladeCharmerMod(RazorOrbit, "Razor Orbit", WhirlingBlades, "Orbiting blades deal +{0}% damage and ignore {1}% defense", new[] { 20, 35 }, new[] { 10, 20 }),
            BladeCharmerMod(GuardingOrbit, "Guarding Orbit", BladeWard, "Blade Ward interception reduces the hit by {0}% and the shattered blade deals {1}% attack to the attacker", new[] { 60, 70 }, new[] { 30, 50 }),
            BladeCharmerMod(ShatterGuard, "Shatter Guard", BladeWard, "Whenever an orbiting blade shatters or is consumed, gain a shield equal to {0}% max HP", new[] { 6 }),
            BladeCharmerMod(FocusedBarrage, "Focused Barrage", BladeCommand, "Blade Command launches deal +{0}% damage and ignore {1}% defense", new[] { 20, 35 }, new[] { 15, 25 }),
            BladeCharmerMod(VolleyReturn, "Volley Return", BladeCommand, "After Blade Command launches, conjure {0} blade", new[] { 1 }),
            BladeCharmerMod(ResonantEdge, "Resonant Edge", ArcaneEdge, "Weapon crits deal +{0}% crit damage and ignore {1}% defense", new[] { 15, 25 }, new[] { 10, 15 }),
            BladeCharmerMod(BladeEcho, "Blade Echo", ArcaneEdge, "Weapon crits conjure {0} additional blade each turn (max 2 crit blades per turn total)", new[] { 1 }),
            BladeCharmerMod(PiercingKnives, "Piercing Knives", HailOfKnives, "Knives deal +{0}% damage and ignore {1}% defense", new[] { 20, 35 }, new[] { 20, 35 }),
            BladeCharmerMod(RainingSteel, "Raining Steel", HailOfKnives, "Hail of Knives also conjures {0} blade on a single target and may trigger twice per round", new[] { 1 }),
            BladeCharmerMod(ShatteredReprise, "Shattered Reprise", MirrorWard, "Mirror Ward's shatter deals {0}% attack to all enemies per blade shattered and grants +{1} blade(s) after", new[] { 35, 55 }, new[] { 1, 2 }),
            BladeCharmerMod(MirrorEdge, "Mirror Edge", MirrorWard, "After Mirror Ward triggers, your next attack is a guaranteed crit dealing +{0}% damage", new[] { 50 }),
            BladeCharmerMod(Earthshaker, "Earthshaker", TitansSwing, "Titan's Swing also deals {0}% of its damage to all other enemies (Area applies)", new[] { 25, 40 }),
            BladeCharmerMod(BladeForge, "Blade-Forge", TitansSwing, "Titan's Swing kills conjure {0} blades instead of refunding 1", new[] { 2 }),
            BladeCharmerMod(MyriadBlades, "Myriad Blades", GrandArmory, "Max orbiting blades +{0}; overflow launches deal +{1}% damage", new[] { 1, 2 }, new[] { 20, 35 }),
            BladeCharmerMod(MasterConductor, "Master Conductor", GrandArmory, "Overflow launches also hit all other enemies for {0}% of their damage", new[] { 40 }),

            // Duelist (Tier 1)
            Duelist(DuelistPrecision, "Precision", "Attacks have +{0}% crit chance and crits deal +{1}% damage", new[] { 8, 12, 16 }, new[] { 20, 35, 50 }),
            Trigger(Duelist(Parry, "Parry", "When hit, {0}% chance to parry: negate the hit and riposte for {1}% attack. Ripostes are attacks: they can crit and trigger on-attack effects", new[] { 15, 20, 25 }, new[] { 120, 150, 180 }), 0),
            Duelist(FocusedStrike, "Focused Strike", "Parries also grant 1 Focus (crits already grant 1). Each Focus grants +{0}% crit chance and +{0}% crit damage", new[] { 3, 4, 5 }),
            Trigger(Duelist(BladeDance, "Blade Dance", "Every attack has {0}% chance to strike an extra time for {1}% damage", new[] { 25, 35, 45 }, new[] { 60, 70, 80 }), 0),
            Trigger(Duelist(Flurry, "Flurry", "Crits have {0}% chance to trigger an extra attack for {1}% damage. Max 3 extra attacks per turn; Flurry attacks can crit and trigger Flurry", new[] { 35, 45, 55 }, new[] { 60, 70, 80 }), 0),
            Trigger(Duelist(Disarm, "Disarm", "Attacks have {0}% chance to stagger the target for 1 turn (it skips its next attack). Staggered enemies take extra damage from Ruthless Disarm", new[] { 18, 25, 32 }), 0),
            Trigger(Duelist(Feint, "Feint", "Attacks have {0}% chance to blind the target for 1 turn (50% miss). Attacks against blinded enemies have +{1}% crit chance", new[] { 18, 25, 32 }, new[] { 12, 18, 24 }), 0),
            Duelist(VitalPoint, "Vital Point", "Against enemies below 60% HP, crit chance +{0}% and crits heal {1}% max HP", new[] { 20, 30, 40 }, new[] { 5, 7, 9 }),
            Duelist(LastStand, "Last Stand", "Once per battle, when you would fall below 1 HP, drop to {0}% HP, gain {1} Focus, and your next attack is a guaranteed crit dealing +{2}% damage", new[] { 25, 40 }, new[] { 3, 4 }, new[] { 100, 150 }),
            Duelist(DuelistsPledge, "Duelist's Pledge", "At the start of your turn with {0}+ Focus, your next attack becomes a Perfect Strike: it consumes all Focus, is a guaranteed crit, and deals +{1}% damage per Focus spent. A Perfect Strike counts as a crit for Flurry", new[] { 4, 3 }, new[] { 12, 16 }),

            DuelistMod(LethalPrecision, "Lethal Precision", DuelistPrecision, "Precision crit chance +{0}%; crits ignore {1}% of enemy defense", new[] { 4, 8 }, new[] { 25, 40 }),
            DuelistMod(CriticalMastery, "Critical Mastery", DuelistPrecision, "Each crit grants +{0}% damage for the fight (max +30%)", new[] { 3 }),
            DuelistMod(RiposteMastery, "Riposte Mastery", Parry, "Ripostes deal +{0}% damage and have +{1}% crit chance", new[] { 20, 35 }, new[] { 15, 25 }),
            DuelistMod(DefensiveRiposte, "Defensive Riposte", Parry, "Each parry grants 1 Focus and a shield for {0}% max HP", new[] { 8 }),
            DuelistMod(Concentration, "Concentration", FocusedStrike, "Focus cap +{0}; each Focus also grants +{1}% damage", new[] { 1, 2 }, new[] { 1, 2 }),
            DuelistMod(FocusedMind, "Focused Mind", FocusedStrike, "Each time you gain Focus, heal {0}% max HP (at most once per hit)", new[] { 2 }),
            DuelistMod(WhirlingBlade, "Whirling Blade", BladeDance, "Blade Dance extra hits deal +{0}% damage and each extra hit grants 1 Focus", new[] { 20, 35 }),
            DuelistMod(BladeDanceMastery, "Blade Dance Mastery", BladeDance, "Blade Dance chance +{0}%; extra hits can trigger Blade Dance again (max 3 extra hits per turn)", new[] { 10 }),
            DuelistMod(BladeStorm, "Blade Storm", Flurry, "Flurry extra attacks deal +{0}% damage and gain +{1}% crit chance", new[] { 15, 30 }, new[] { 10, 20 }),
            DuelistMod(EndlessBlades, "Endless Blades", Flurry, "Flurry's per-turn limit rises from 3 to 5 extra attacks; each Flurry attack grants 1 Focus", new[] { 1 }),
            DuelistMod(SilencingFlourish, "Silencing Flourish", Disarm, "When Disarm triggers, gain 1 Focus and your next attack has +{0}% crit chance", new[] { 25 }),
            DuelistMod(RuthlessDisarm, "Ruthless Disarm", Disarm, "Disarm chance +{0}%; staggered enemies take +{1}% damage from you", new[] { 5, 10 }, new[] { 10, 18 }),
            DuelistMod(Misdirection, "Misdirection", Feint, "Attacks against blinded enemies cannot miss and deal +{0}% damage", new[] { 12 }),
            DuelistMod(FeintMastery, "Feint Mastery", Feint, "Feint chance +{0}%; blinded enemies take +{1}% damage from crits", new[] { 6, 12 }, new[] { 8, 15 }),
            DuelistMod(Executioner, "Executioner", VitalPoint, "Vital Point applies below 75% HP and grants +{0}% damage against enemies below the threshold", new[] { 10 }),
            DuelistMod(VitalMastery, "Vital Mastery", VitalPoint, "Vital Point crit bonus +{0}%; crits against enemies below the threshold heal an extra {1}% max HP", new[] { 10, 15 }, new[] { 3, 5 }),
            DuelistMod(LastBreath, "Last Breath", LastStand, "When Last Stand triggers, deal {0}% of your attack to all enemies and gain 1 extra Focus", new[] { 100 }),
            DuelistMod(UndyingEdge, "Undying Edge", LastStand, "When Last Stand triggers, gain {0}% damage reduction for 2 turns and heal {1}% max HP each turn for 2 turns", new[] { 20, 30 }, new[] { 5, 8 }),
            DuelistMod(DuelistsHonor, "Duelist's Honor", DuelistsPledge, "Perfect Strike also strikes an extra time for {0}% damage and grants a shield for {1}% max HP", new[] { 50, 70 }, new[] { 10, 15 }),
            DuelistMod(PledgeMastery, "Pledge Mastery", DuelistsPledge, "Perfect Strike consumes only half your Focus (rounded down) and deals +{0}% damage per Focus spent", new[] { 15 }),

            // Summoner (Tier 1)
            Summoner(CallSpiritWolf, "Call Spirit Wolf", "Adds Spirit Wolf to the rotation (4 rounds). Each Summon Phase it strikes the first living enemy for {0}% attack. Fallback wolf: 35% attack, 3 rounds", new[] { 55, 70, 85 }),
            Summoner(SparkWisp, "Spark Wisp", "Adds Spark Wisp to the rotation (3 rounds). Each Summon Phase it deals {0}% attack to all enemies", new[] { 35, 45, 55 }),
            Summoner(HealingTotem, "Healing Totem", "Adds Healing Totem to the rotation (4 rounds). Each Summon Phase it heals you for {0}% attack", new[] { 25, 35, 45 }),
            Summoner(StoneTotem, "Stone Totem", "Adds Stone Totem to the rotation (4 rounds). Each Summon Phase it grants a shield equal to {0}% attack", new[] { 30, 40, 50 }),
            Summoner(FeralBond, "Feral Bond", "Your minions deal +{0}% damage", new[] { 15, 22, 30 }),
            Summoner(TotemMastery, "Totem Mastery", "Your totem effects are +{0}% stronger", new[] { 15, 22, 30 }),
            Summoner(SpiritFeast, "Spirit Feast", "When one of your summons fades, heal {0}% attack", new[] { 20, 30, 40 }),
            Summoner(RiteOfTheHunt, "Rite of the Hunt", "Every {0} Summon actions, also summon a Rite Spirit Wolf for 3 rounds that strikes for {1}% attack each Summon Phase", new[] { 4, 3, 2 }, new[] { 50, 65, 80 }),
            Summoner(AncestralGuard, "Ancestral Guard", "While you have at least one active summon, take {0}% less damage (pre-shield, combined cap 40%)", new[] { 6, 9, 12 }),
            Summoner(AvatarOfTheWild, "Avatar of the Wild", "Adds Avatar of the Wild totem to the rotation (5 rounds). Each Summon Phase it deals {0}% attack to all enemies and grants a shield equal to {1}% attack", new[] { 90, 120 }, new[] { 40, 55 }),

            SummonerMod(AlphaWolf, "Alpha Wolf", CallSpiritWolf, "Spirit Wolf deals +{0}% damage", new[] { 15, 25 }),
            SummonerMod(TwinHowl, "Twin Howl", CallSpiritWolf, "Spirit Wolf deals +{0}% damage to enemies below 50% HP", new[] { 25 }),
            SummonerMod(BlazingWisp, "Blazing Wisp", SparkWisp, "Spark Wisp pulse damage +{0}%", new[] { 15, 25 }),
            SummonerMod(EchoingSpark, "Echoing Spark", SparkWisp, "Spark Wisp applies Spark Mark for {0} additional turn(s)", new[] { 1, 2 }),
            SummonerMod(SoothingTotem, "Soothing Totem", HealingTotem, "Healing Totem restores +{0}% HP", new[] { 15, 25 }),
            SummonerMod(RenewingTotem, "Renewing Totem", HealingTotem, "Healing Totem grants a shield equal to {0}% of HP restored", new[] { 30 }),
            SummonerMod(ReinforcedStone, "Reinforced Stone", StoneTotem, "Stone Totem shield strength +{0}%", new[] { 15, 25 }),
            SummonerMod(SturdyTotem, "Sturdy Totem", StoneTotem, "Stone Totem lasts {0} additional round(s)", new[] { 1 }),
            SummonerMod(PackLeader, "Pack Leader", FeralBond, "Wolf damage against enemies below 50% HP +{0}%", new[] { 25 }),
            SummonerMod(SpiritLink, "Spirit Link", TotemMastery, "When a totem is summoned, other active totems gain +{0}% power for their next action", new[] { 20 }),
            SummonerMod(EndlessHunger, "Endless Hunger", SpiritFeast, "New summons enter with +{0}% power", new[] { 15, 25 }),
            SummonerMod(SpiritBurst, "Spirit Burst", SpiritFeast, "When a summon fades, it releases a burst dealing {0}% attack to all enemies", new[] { 35 }),
            SummonerMod(HuntersRhythm, "Hunter's Rhythm", RiteOfTheHunt, "Rite of the Hunt requires {0} fewer Summon action(s) (minimum 1)", new[] { 1, 2 }),
            SummonerMod(FeralHunt, "Feral Hunt", RiteOfTheHunt, "Rite Spirit Wolf damage +{0}%", new[] { 20, 35 }),
            SummonerMod(ElderWard, "Elder Ward", AncestralGuard, "When Ancestral Guard reduces a hit, gain a shield equal to {0}% of attack", new[] { 20 }),
            SummonerMod(SpiritAegis, "Spirit Aegis", AncestralGuard, "When a summon fades, the oldest remaining summon gains +{0}% power for its next action", new[] { 25 }),
            SummonerMod(PrimalFury, "Primal Fury", AvatarOfTheWild, "Avatar of the Wild damage and shield strength +{0}%", new[] { 15, 25 }),
            SummonerMod(EnduringWilds, "Enduring Wilds", AvatarOfTheWild, "Avatar of the Wild lasts {0} additional round(s)", new[] { 1 })
        };

        public static readonly SkillDef[] All = BuildAll();

        static SkillDef[] BuildAll()
        {
            var all = new List<SkillDef>(Tier1);
            all.AddRange(Tier23Definitions());
            return all.ToArray();
        }

        // Blade Charmer Tier 2/3 IDs
        public const string DaggerStorm = "dagger_storm", GreataxeTyrant = "greataxe_tyrant",
            OrbitEngine = "orbit_engine", BladeNova = "blade_nova", WardingCadence = "warding_cadence",
            KnifeFanatic = "knife_fanatic", TitansBargain = "titans_bargain", ArcaneTempo = "arcane_tempo",
            MirrorSentinel = "mirror_sentinel", GrandConductor = "grand_conductor",
            CadenceMastery = "cadence_mastery", RunicEdge = "runic_edge", SpinningEdge = "spinning_edge",
            BladeReservoir = "blade_reservoir", BladeBulwark = "blade_bulwark", Encore = "encore",
            Ricochet = "ricochet", MomentumSwing = "momentum_swing", ShatterRhythm = "shatter_rhythm",
            RuneOfTheKnife = "rune_of_the_knife",
            TempestOfDaggers = "tempest_of_daggers", Worldsplitter = "worldsplitter",
            BladeConstellation = "blade_constellation", Supernova = "supernova",
            KnifeApocalypse = "knife_apocalypse", TitansRequiem = "titans_requiem",
            UnbreakableMirror = "unbreakable_mirror", GrandArmada = "grand_armada",
            ArmoryAscendant = "armory_ascendant", ArcaneGrandmaster = "arcane_grandmaster",
            FinalEncore = "final_encore";

        // Duelist Tier 2/3 IDs
        public const string FlowingSteel = "flowing_steel", FocusedDuelist = "focused_duelist",
            RiposteCascade = "riposte_cascade", RelentlessAdvance = "relentless_advance",
            SunderingBlades = "sundering_blades", PerfectRiposte = "perfect_riposte",
            CoupDeGrace = "coup_de_grace", CorneredBeast = "cornered_beast",
            BladeCyclone = "blade_cyclone", PiercingThrust = "piercing_thrust",
            ReflexiveControl = "reflexive_control", BlindingDance = "blinding_dance",
            RelentlessPursuit = "relentless_pursuit", OpeningGambit = "opening_gambit",
            VitalFlow = "vital_flow", GatheringSteel = "gathering_steel", PerfectClarity = "perfect_clarity",
            DuelistsPoise = "duelists_poise", LoneDuel = "lone_duel", StaggeringBlow = "staggering_blow",
            EndlessTempest = "endless_tempest", PerfectDuelist = "perfect_duelist",
            MirrorOfSteel = "mirror_of_steel", DuelistsVerdict = "duelists_verdict",
            LastArgument = "last_argument", Heartseeker = "heartseeker",
            ThousandBladeHurricane = "thousand_blade_hurricane", GrandmastersPoise = "grandmasters_poise",
            FlawlessGuard = "flawless_guard", DuelistsCrown = "duelists_crown",
            PiercingCrescendo = "piercing_crescendo";

        // Summoner Tier 2/3 IDs
        public const string HuntingPack = "hunting_pack", HarmonicCircle = "harmonic_circle",
            FuneralRites = "funeral_rites", EternalVigils = "eternal_vigil",
            Sparkweave = "sparkweave", PrimalVessel = "primal_vessel",
            LivingBulwark = "living_bulwark", BloodrootBloom = "bloodroot_bloom",
            AncestralVengeance = "ancestral_vengeance", GuidingSpirits = "guiding_spirits",
            FirstHowl = "first_howl", SmolderingSpark = "smoldering_spark", ShatterWard = "shatter_ward",
            SoothingAura = "soothing_aura", FeralChorus = "feral_chorus", TotemConduit = "totem_conduit",
            BloodRite = "blood_rite", SpiritLegacy = "spirit_legacy", Worldheart = "worldheart",
            Deathwatch = "deathwatch",
            ApexPredator = "apex_predator", GrandChorus = "grand_chorus", EternalWake = "eternal_wake",
            UnbrokenCircle = "unbroken_circle", WorldTitan = "world_titan",
            VerdantOvergrowth = "verdant_overgrowth", SpiritSovereign = "spirit_sovereign",
            CallOfTheAncients = "call_of_the_ancients", PrimalConvergence = "primal_convergence",
            ReapingTide = "reaping_tide";

        static SkillDef[] Tier23Definitions()
        {
            return new SkillDef[]
            {
                // Blade Charmer T2
                new SkillDef { id = DaggerStorm, name = "Dagger Storm", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { DaggerFan }, excludes = new[] { GreataxeTyrant }, first = new[] { 15, 25 }, second = new[] { 1, 2 }, text = "Each Dagger Hail dagger hitting the same target as the previous dagger deals +{0}% damage. Dagger Hail crits conjure 1 blade (max {1}/turn)." },
                new SkillDef { id = GreataxeTyrant, name = "Greataxe Tyrant", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { ConjureGreataxe }, excludes = new[] { DaggerStorm }, first = new[] { 8, 12 }, second = new[] { 32, 48 }, third = new[] { 50, 80 }, text = "Greataxe deals +{0}% damage per orbiting blade (max +{1}%). Greataxe crits shatter 1 blade for {2}% attack AoE." },
                new SkillDef { id = OrbitEngine, name = "Orbit Engine", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { WhirlingBlades }, excludes = new[] { BladeNova }, first = new[] { 40, 60 }, second = new[] { 15, 25 }, text = "Orbiting blades strike twice at end of round (2nd hit {0}%). {1}% chance to conjure 1 blade (1/round)." },
                new SkillDef { id = BladeNova, name = "Blade Nova", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { BladeCommand }, excludes = new[] { OrbitEngine }, first = new[] { 35, 55 }, second = new[] { 20, 35 }, text = "Shattering/consuming a blade deals {0}% attack AoE. Blade Command launches deal +{1}% damage." },
                new SkillDef { id = WardingCadence, name = "Warding Cadence", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { BladeWard }, excludes = new[] { KnifeFanatic }, first = new[] { 55, 70 }, second = new[] { 70, 80 }, third = new[] { 4, 6 }, fourth = new[] { 6, 10 }, fifth = new[] { 2, 3 }, text = "Blade Ward chance {0}%, reduction {1}%. Shatter grants {2}% max HP shield and +{3}% DR (max {4} stacks)." },
                new SkillDef { id = KnifeFanatic, name = "Knife Fanatic", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { HailOfKnives }, excludes = new[] { WardingCadence }, first = new[] { 3, 2 }, second = new[] { 20, 35 }, text = "Every {0} attacks triggers Hail of Knives; knives deal +{1}% damage, 3+ hits conjure 2 blades." },
                new SkillDef { id = TitansBargain, name = "Titan's Bargain", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { TitansSwing }, excludes = new[] { ArcaneTempo }, first = new[] { 2, 3 }, second = new[] { 25, 40 }, text = "Titan's Swing consumes up to {0} blades for +{1}% damage each; kills conjure blades+1." },
                new SkillDef { id = ArcaneTempo, name = "Arcane Tempo", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { ArcaneEdge }, excludes = new[] { TitansBargain }, first = new[] { 3, 5 }, second = new[] { 5, 8 }, text = "Weapon crits reduce Blade Command count by 1 and grant +{0}% attack (max {1} stacks); 1st crit conjures +1 blade." },
                new SkillDef { id = MirrorSentinel, name = "Mirror Sentinel", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { MirrorWard }, excludes = new[] { GrandConductor }, first = new[] { 20, 30 }, second = new[] { 40, 60 }, text = "Triggers at 0 blades (conjure 2). After trigger: {0}% DR for 2 turns, next attack guaranteed crit +{1}%." },
                new SkillDef { id = GrandConductor, name = "Grand Conductor", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { GrandArmory }, excludes = new[] { MirrorSentinel }, first = new[] { 25, 40 }, second = new[] { 35, 50 }, text = "Overflow launches +{0}% damage and fire knives at others ({1}%). Double overflow launches twice." },
                new SkillDef { id = CadenceMastery, name = "Cadence Mastery", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { ConjureGreataxe }, first = new[] { 2, 3 }, second = new[] { 15, 25 }, third = new[] { 30, 45 }, text = "Dagger Hail grants 1 Tempo (max {0}); Greataxe consumes for +{1}%/stack and {2}% AoE at 2+." },
                new SkillDef { id = RunicEdge, name = "Runic Edge", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { ArcaneEdge }, first = new[] { 8, 12 }, text = "Weapon hits apply Rune (2 turns): +{0}% conjured blade damage." },
                new SkillDef { id = SpinningEdge, name = "Spinning Edge", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { WhirlingBlades }, first = new[] { 2, 3 }, second = new[] { 15, 25 }, text = "Orbit strikes reduce target defense by {0}% for the fight (max {1}%)." },
                new SkillDef { id = BladeReservoir, name = "Blade Reservoir", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { GrandArmory }, first = new[] { 1, 2 }, text = "Max orbiting blades +{0}; battle start conjures +{0} blade(s)." },
                new SkillDef { id = BladeBulwark, name = "Blade Bulwark", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { BladeWard }, first = new[] { 5, 8 }, text = "Round start with 4+ blades grants {0}% max HP shield." },
                new SkillDef { id = Encore, name = "Encore", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { ConjureGreataxe }, first = new[] { 4, 3 }, second = new[] { 50, 70 }, text = "Every {0} attacks, repeat previous weapon form at {1}% power." },
                new SkillDef { id = Ricochet, name = "Ricochet", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { DaggerFan }, first = new[] { 50, 75 }, text = "Dagger Hail daggers ricochet to a second enemy for {0}% damage." },
                new SkillDef { id = MomentumSwing, name = "Momentum Swing", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { ConjureGreataxe }, first = new[] { 3, 5 }, second = new[] { 5, 7 }, text = "Greataxe kills grant Momentum (max {0}): +{1}% attack and refund 1 blade." },
                new SkillDef { id = ShatterRhythm, name = "Shatter Rhythm", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { BladeCommand }, first = new[] { 25, 40 }, text = "Blade Command blades have a {0}% chance to return to orbit instead of shattering." },
                new SkillDef { id = RuneOfTheKnife, name = "Rune of the Knife", classId = "blade_charmer", tier = 2, requiresMaxed = new[] { HailOfKnives }, first = new[] { 10, 16 }, text = "Hail of Knives marks targets (2 turns): +{0}% Dagger Hail and Blade Command damage." },

                // Blade Charmer T3
                new SkillDef { id = TempestOfDaggers, name = "Tempest of Daggers", classId = "blade_charmer", tier = 3, requiresMaxed = new[] { DaggerStorm }, first = new[] { 25, 35 }, second = new[] { 3, 4 }, text = "Dagger Storm bonus {0}%; kills conjure 2 blades + 2 daggers; crits up to {1}/turn." },
                new SkillDef { id = Worldsplitter, name = "Worldsplitter", classId = "blade_charmer", tier = 3, requiresMaxed = new[] { GreataxeTyrant }, first = new[] { 15, 22 }, second = new[] { 3, 2 }, third = new[] { 50, 70 }, text = "Greataxe Tyrant +{0}%/blade; every {1}th Greataxe ignores all defense and deals {2}% AoE." },
                new SkillDef { id = BladeConstellation, name = "Blade Constellation", classId = "blade_charmer", tier = 3, requiresMaxed = new[] { OrbitEngine }, first = new[] { 50, 75 }, second = new[] { 30, 45 }, text = "Orbit strikes a 3rd time at {0}%; conjure chance {1}%; crits at 4+ blades." },
                new SkillDef { id = Supernova, name = "Supernova", classId = "blade_charmer", tier = 3, requiresMaxed = new[] { BladeNova }, first = new[] { 70, 100 }, second = new[] { 4, 6 }, text = "Blade Nova {0}% AoE + {1}% max HP shield/blade; kills conjure 2 blades." },
                new SkillDef { id = KnifeApocalypse, name = "Knife Apocalypse", classId = "blade_charmer", tier = 3, requiresMaxed = new[] { KnifeFanatic }, first = new[] { 2, 1 }, second = new[] { 30, 45 }, text = "Every {0} attacks; +{1}% damage, ignore defense, <35% HP repeats 50%." },
                new SkillDef { id = TitansRequiem, name = "Titan's Requiem", classId = "blade_charmer", tier = 3, requiresMaxed = new[] { TitansBargain }, first = new[] { 4, 5 }, second = new[] { 35, 50 }, third = new[] { 80, 120 }, text = "Consume up to {0} blades (+{1}% each); 3+ blades consumed and a kill deal {2}% AoE and refund 2 blades." },
                new SkillDef { id = UnbreakableMirror, name = "Unbreakable Mirror", classId = "blade_charmer", tier = 3, requiresMaxed = new[] { MirrorSentinel }, first = new[] { 70, 100 }, text = "2 triggers/battle; conjure 3 blades, free Blade Command at {0}% power, 3 turns DR." },
                new SkillDef { id = GrandArmada, name = "Grand Armada", classId = "blade_charmer", tier = 3, requiresMaxed = new[] { GrandConductor }, first = new[] { 50, 75 }, second = new[] { 5, 8 }, third = new[] { 3, 5 }, text = "Overflow +{0}% damage, reduces Blade Command count, +{2}% attack (max {1} stacks)." },
                new SkillDef { id = ArmoryAscendant, name = "Armory Ascendant", classId = "blade_charmer", tier = 3, first = new[] { 2, 3 }, second = new[] { 10, 15 }, text = "Battle start +2 blades; conjuring grants +{0}% damage (max {1} stacks)." },
                new SkillDef { id = ArcaneGrandmaster, name = "Arcane Grandmaster", classId = "blade_charmer", tier = 3, first = new[] { 15, 25 }, second = new[] { 3, 2 }, text = "+{0}% crit damage; every {1}th crit reduces skill counters; +1 blade at start." },
                new SkillDef { id = FinalEncore, name = "Final Encore", classId = "blade_charmer", tier = 3, first = new[] { 100, 150 }, text = "Once/battle lethal survival: 4 blades + free Dagger Hail & Greataxe at {0}%." },

                // Duelist T2
                new SkillDef { id = FlowingSteel, name = "Flowing Steel", classId = "duelist", tier = 2, requiresMaxed = new[] { Flurry }, excludes = new[] { FocusedDuelist }, first = new[] { 5, 7 }, second = new[] { 2, 3 }, third = new[] { 1, 2 }, text = "Extra hits/attacks grant Flow (max {0}): +{1}% crit chance, +{2}% crit damage." },
                new SkillDef { id = FocusedDuelist, name = "Focused Duelist", classId = "duelist", tier = 2, requiresMaxed = new[] { FocusedStrike }, excludes = new[] { FlowingSteel }, first = new[] { 1, 2 }, second = new[] { 4, 6 }, third = new[] { 10, 15 }, text = "Focus grants +{0}% DR; spending Focus grants {1}% max HP shield; 4+/3+ Focus +{2}% damage & no miss." },
                new SkillDef { id = RiposteCascade, name = "Riposte Cascade", classId = "duelist", tier = 2, requiresMaxed = new[] { Parry }, excludes = new[] { RelentlessAdvance }, first = new[] { 55, 75 }, second = new[] { 10, 15 }, text = "Parry performs a 2nd riposte at {0}%; crits grant +1 Focus and +{1}% crit." },
                new SkillDef { id = RelentlessAdvance, name = "Relentless Advance", classId = "duelist", tier = 2, requiresMaxed = new[] { Disarm }, excludes = new[] { RiposteCascade }, first = new[] { 15, 25 }, second = new[] { 10, 18 }, text = "Vs staggered/blinded: +{0}% crit, ignore {1}% defense; applying grants +1 Focus." },
                new SkillDef { id = SunderingBlades, name = "Sundering Blades", classId = "duelist", tier = 2, requiresMaxed = new[] { BladeDance }, excludes = new[] { PerfectRiposte }, first = new[] { 2, 3 }, second = new[] { 18, 28 }, text = "Extra hits/attacks shred {0}% defense (max {1}%; doubled vs staggered)." },
                new SkillDef { id = PerfectRiposte, name = "Perfect Riposte", classId = "duelist", tier = 2, requiresMaxed = new[] { Parry }, excludes = new[] { SunderingBlades }, first = new[] { 20, 35 }, second = new[] { 5, 8 }, text = "Ripostes vs blinded/staggered are guaranteed crits (+{0}% crit damage); kills guarantee next crit." },
                new SkillDef { id = CoupDeGrace, name = "Coup de Grace", classId = "duelist", tier = 2, requiresMaxed = new[] { VitalPoint }, excludes = new[] { CorneredBeast }, first = new[] { 40, 50 }, second = new[] { 20, 35 }, third = new[] { 3, 5 }, text = "Crits below {0}% HP deal +{1}% damage and heal {2}% max HP." },
                new SkillDef { id = CorneredBeast, name = "Cornered Beast", classId = "duelist", tier = 2, requiresMaxed = new[] { LastStand }, excludes = new[] { CoupDeGrace }, first = new[] { 50, 60 }, second = new[] { 10, 16 }, third = new[] { 12, 20 }, fourth = new[] { 2, 3 }, text = "Below {0}% HP: +{1}% parry, +{2}% damage; parries heal {3}% max HP & grant 1 Focus." },
                new SkillDef { id = BladeCyclone, name = "Blade Cyclone", classId = "duelist", tier = 2, requiresMaxed = new[] { BladeDance }, excludes = new[] { PiercingThrust }, first = new[] { 3, 2 }, second = new[] { 45, 65 }, third = new[] { 25, 40 }, text = "Every {0}th extra hit strikes others for {1}% (or {2}% solo)." },
                new SkillDef { id = PiercingThrust, name = "Piercing Thrust", classId = "duelist", tier = 2, requiresMaxed = new[] { DuelistPrecision }, excludes = new[] { BladeCyclone }, first = new[] { 15, 25 }, second = new[] { 10, 15 }, text = "Ignore {0}% defense; solo targets +{1}% damage and +10% crit def-ignore." },
                new SkillDef { id = ReflexiveControl, name = "Reflexive Control", classId = "duelist", tier = 2, requiresMaxed = new[] { Parry }, first = new[] { 50, 75 }, text = "Ripostes roll Disarm/Feint at {0}% of their normal chance; success grants 1 Focus." },
                new SkillDef { id = BlindingDance, name = "Blinding Dance", classId = "duelist", tier = 2, requiresMaxed = new[] { Feint }, first = new[] { 15, 25 }, second = new[] { 2, 3 }, text = "Blinded miss grants 1 Focus and +{0}% crit (max {1} stacks)." },
                new SkillDef { id = RelentlessPursuit, name = "Relentless Pursuit", classId = "duelist", tier = 2, requiresMaxed = new[] { Disarm }, first = new[] { 8, 12 }, second = new[] { 15, 25 }, text = "Staggered take +{0}% damage; stagger expiry grants +{1}% crit." },
                new SkillDef { id = OpeningGambit, name = "Opening Gambit", classId = "duelist", tier = 2, requiresMaxed = new[] { DuelistPrecision }, first = new[] { 40, 60 }, second = new[] { 3, 2 }, third = new[] { 15, 20 }, text = "First attack guaranteed crit +{0}%; every {1}th turn its first attack gains +{2}% crit." },
                new SkillDef { id = VitalFlow, name = "Vital Flow", classId = "duelist", tier = 2, requiresMaxed = new[] { VitalPoint }, first = new[] { 2, 3 }, text = "First crit each turn heals {0}% max HP." },
                new SkillDef { id = GatheringSteel, name = "Gathering Steel", classId = "duelist", tier = 2, requiresMaxed = new[] { BladeDance }, first = new[] { 3, 2 }, second = new[] { 10, 15 }, third = new[] { 2, 3 }, text = "Every {0}th extra hit grants 1 Focus and +{1}% main attack damage (stacks up to {2})." },
                new SkillDef { id = PerfectClarity, name = "Perfect Clarity", classId = "duelist", tier = 2, requiresMaxed = new[] { FocusedStrike }, first = new[] { 8, 12 }, second = new[] { 2, 3 }, text = "Focus at cap grants next-attack +{0}% crit damage (max {1} stacks)." },
                new SkillDef { id = DuelistsPoise, name = "Duelist's Poise", classId = "duelist", tier = 2, requiresMaxed = new[] { Parry }, first = new[] { 5, 8 }, text = "High Focus grants +{0}% parry and stagger/blind immunity." },
                new SkillDef { id = LoneDuel, name = "Lone Duel", classId = "duelist", tier = 2, requiresMaxed = new[] { DuelistPrecision }, first = new[] { 8, 14 }, second = new[] { 10, 16 }, text = "Solo enemy: +{0}% parry and +{1}% crit damage." },
                new SkillDef { id = StaggeringBlow, name = "Staggering Blow", classId = "duelist", tier = 2, requiresMaxed = new[] { Disarm }, first = new[] { 3, 2 }, second = new[] { 80, 120 }, text = "Every {0}th attack vs staggered triggers a {1}% riposte." },

                // Duelist T3
                new SkillDef { id = EndlessTempest, name = "Endless Tempest", classId = "duelist", tier = 3, requiresMaxed = new[] { FlowingSteel }, first = new[] { 9, 12 }, second = new[] { 25, 40 }, third = new[] { 5, 4 }, text = "Flow cap {0}; high Flow grants no miss and +{1}% damage; every {2}th extra hit triggers a free Blade Dance hit." },
                new SkillDef { id = PerfectDuelist, name = "Perfect Duelist", classId = "duelist", tier = 3, requiresMaxed = new[] { FocusedDuelist }, first = new[] { 20, 30 }, second = new[] { 50, 75 }, text = "High Focus +{0}% damage, +1 crit Focus/turn, shields +{1}%." },
                new SkillDef { id = MirrorOfSteel, name = "Mirror of Steel", classId = "duelist", tier = 3, requiresMaxed = new[] { RiposteCascade }, first = new[] { 100, 125 }, second = new[] { 50, 70 }, third = new[] { 3, 5 }, text = "2nd riposte {0}%, crit triggers 3rd at {1}%; parry heals {2}% max HP." },
                new SkillDef { id = DuelistsVerdict, name = "Duelist's Verdict", classId = "duelist", tier = 3, requiresMaxed = new[] { CoupDeGrace }, first = new[] { 25, 35 }, second = new[] { 80, 120 }, text = "First crit below {0}% HP executes non-boss (+{1}% vs boss)." },
                new SkillDef { id = LastArgument, name = "Last Argument", classId = "duelist", tier = 3, requiresMaxed = new[] { CorneredBeast }, first = new[] { 50, 60 }, second = new[] { 4, 6 }, third = new[] { 20, 30 }, text = "Low HP parries +2 Focus, crits heal {1}%, lethal spend 4 Focus for {2}% shield." },
                new SkillDef { id = Heartseeker, name = "Heartseeker", classId = "duelist", tier = 3, requiresMaxed = new[] { PiercingThrust }, first = new[] { 40, 60 }, second = new[] { 15, 25 }, third = new[] { 30, 50 }, text = "Ignore {0}% defense total; solo crits +{2}% crit dmg & -{1}% enemy dmg for 1 turn." },
                new SkillDef { id = ThousandBladeHurricane, name = "Thousand-Blade Hurricane", classId = "duelist", tier = 3, requiresMaxed = new[] { BladeCyclone }, first = new[] { 65, 90 }, second = new[] { 40, 60 }, third = new[] { 2, 1 }, text = "Cyclone triggers every {2}th extra hit; AoE {0}%, solo {1}%." },
                new SkillDef { id = GrandmastersPoise, name = "Grandmaster's Poise", classId = "duelist", tier = 3, first = new[] { 10, 15 }, second = new[] { 4, 6 }, third = new[] { 5, 8 }, text = "First attack each turn cannot miss (+{0}% crit); crits grant +{1}% crit dmg (max {2})." },
                new SkillDef { id = FlawlessGuard, name = "Flawless Guard", classId = "duelist", tier = 3, first = new[] { 5, 8 }, second = new[] { 6, 9 }, third = new[] { 15, 25 }, text = "+{0}% parry; parries grant {1}% shield and +{2}% next attack." },
                new SkillDef { id = DuelistsCrown, name = "Duelist's Crown", classId = "duelist", tier = 3, first = new[] { 2, 3 }, second = new[] { 50, 80 }, third = new[] { 3, 5 }, fourth = new[] { 5, 8 }, text = "Start with {0} Focus, 1st attack guaranteed crit +{1}%; spending Focus +{2}% crit dmg (max {3})." },
                new SkillDef { id = PiercingCrescendo, name = "Piercing Crescendo", classId = "duelist", tier = 3, first = new[] { 3, 2 }, second = new[] { 15, 25 }, text = "Every {0}th consecutive hit ignores all defense + 1 Focus; crits +{1}%." },

                // Summoner T2
                new SkillDef { id = HuntingPack, name = "Hunting Pack", classId = "summoner", tier = 2, requiresMaxed = new[] { RiteOfTheHunt }, excludes = new[] { HarmonicCircle }, first = new[] { 12, 20 }, text = "Wolves last +1 round and gain +{0}% damage after a kill (stacks 3 times)." },
                new SkillDef { id = HarmonicCircle, name = "Harmonic Circle", classId = "summoner", tier = 2, requiresMaxed = new[] { TotemMastery }, excludes = new[] { HuntingPack }, first = new[] { 30, 50 }, text = "Each active totem gains +{0}% power after another totem acts (stacks 2 times)." },
                new SkillDef { id = FuneralRites, name = "Funeral Rites", classId = "summoner", tier = 2, requiresMaxed = new[] { SpiritFeast }, excludes = new[] { EternalVigils }, first = new[] { 1, 2 }, second = new[] { 20, 35 }, text = "Summon duration -{0} (min 1); each fade empowers the next summon by +{1}% (stacks 3 times)." },
                new SkillDef { id = EternalVigils, name = "Eternal Vigil", classId = "summoner", tier = 2, requiresMaxed = new[] { AncestralGuard }, excludes = new[] { FuneralRites }, first = new[] { 5, 8 }, second = new[] { 12, 18 }, text = "2+ summons: -{0}% DR; 3 summons: +{1}% summon power." },
                new SkillDef { id = Sparkweave, name = "Sparkweave", classId = "summoner", tier = 2, requiresMaxed = new[] { SparkWisp }, excludes = new[] { PrimalVessel }, first = new[] { 6, 10 }, text = "Spark Wisp applies Spark Mark (2 turns): marked enemies take +{0}% summon damage; spreads on death." },
                new SkillDef { id = PrimalVessel, name = "Primal Vessel", classId = "summoner", tier = 2, requiresMaxed = new[] { AvatarOfTheWild }, excludes = new[] { Sparkweave }, first = new[] { 30, 50 }, second = new[] { 15, 25 }, text = "Other summons -25% power; Avatar gains +{0}% damage and +{1}% shield strength." },
                new SkillDef { id = LivingBulwark, name = "Living Bulwark", classId = "summoner", tier = 2, requiresMaxed = new[] { StoneTotem }, excludes = new[] { BloodrootBloom }, first = new[] { 25, 40 }, text = "Stone Totem shield absorbs deal {0}% to attacker (1/turn/attacker)." },
                new SkillDef { id = BloodrootBloom, name = "Bloodroot Bloom", classId = "summoner", tier = 2, requiresMaxed = new[] { HealingTotem }, excludes = new[] { LivingBulwark }, first = new[] { 20, 30 }, second = new[] { 50, 75 }, text = "Healing Totem grants a shield equal to {0}% of HP restored; overheal grants {1}% shield (1/round)." },
                new SkillDef { id = AncestralVengeance, name = "Ancestral Vengeance", classId = "summoner", tier = 2, requiresMaxed = new[] { AncestralGuard }, excludes = new[] { GuidingSpirits }, first = new[] { 40, 60 }, second = new[] { 1, 2 }, text = "When hit, oldest summon retaliates at {0}% power (max {1}/round)." },
                new SkillDef { id = GuidingSpirits, name = "Guiding Spirits", classId = "summoner", tier = 2, requiresMaxed = new[] { SpiritFeast }, excludes = new[] { AncestralVengeance }, first = new[] { 40, 60 }, text = "Enemy death empowers all active summons by +{0}% for their next scheduled action (1/round)." },
                new SkillDef { id = FirstHowl, name = "First Howl", classId = "summoner", tier = 2, requiresMaxed = new[] { CallSpiritWolf }, first = new[] { 2, 3 }, second = new[] { 15, 25 }, text = "Battle starts with a Spirit Wolf for {0} rounds; it enters with +{1}% power." },
                new SkillDef { id = SmolderingSpark, name = "Smoldering Spark", classId = "summoner", tier = 2, requiresMaxed = new[] { SparkWisp }, first = new[] { 6, 10 }, text = "Enemies hit by Spark Wisp deal {0}% less damage (2 turns)." },
                new SkillDef { id = ShatterWard, name = "Shatter Ward", classId = "summoner", tier = 2, requiresMaxed = new[] { StoneTotem }, first = new[] { 45, 70 }, text = "Stone Totem shield break deals {0}% attack AoE." },
                new SkillDef { id = SoothingAura, name = "Soothing Aura", classId = "summoner", tier = 2, requiresMaxed = new[] { HealingTotem }, first = new[] { 6, 10 }, text = "After Healing Totem heals, -{0}% DR until next Summon Phase." },
                new SkillDef { id = FeralChorus, name = "Feral Chorus", classId = "summoner", tier = 2, requiresMaxed = new[] { FeralBond }, first = new[] { 3, 2 }, second = new[] { 55, 75 }, text = "Every {0}th Summon Phase, wolves gain +{1}% power (stacks twice)." },
                new SkillDef { id = TotemConduit, name = "Totem Conduit", classId = "summoner", tier = 2, requiresMaxed = new[] { TotemMastery }, first = new[] { 3, 2 }, second = new[] { 50, 70 }, text = "Every {0}th totem action empowers the next totem by +{1}% for its next activation." },
                new SkillDef { id = BloodRite, name = "Blood Rite", classId = "summoner", tier = 2, requiresMaxed = new[] { RiteOfTheHunt }, first = new[] { 15, 25 }, text = "Rite Wolves heal you for {0}% of damage dealt." },
                new SkillDef { id = SpiritLegacy, name = "Spirit Legacy", classId = "summoner", tier = 2, requiresMaxed = new[] { SpiritFeast }, first = new[] { 1, 2 }, second = new[] { 8, 14 }, text = "Fade grants next summon +{0} round(s) and +{1}% power." },
                new SkillDef { id = Worldheart, name = "Worldheart", classId = "summoner", tier = 2, requiresMaxed = new[] { AvatarOfTheWild }, first = new[] { 6, 10 }, second = new[] { 10, 15 }, text = "While Avatar active: -{0}% DR and other summons +{1}% power." },
                new SkillDef { id = Deathwatch, name = "Deathwatch", classId = "summoner", tier = 2, requiresMaxed = new[] { FeralBond }, first = new[] { 50, 75 }, text = "Enemy death: oldest summon gains +1 round and +{0}% power for its next activation (1/round)." },

                // Summoner T3
                new SkillDef { id = ApexPredator, name = "Apex Predator", classId = "summoner", tier = 3, requiresMaxed = new[] { HuntingPack }, first = new[] { 5, 8 }, second = new[] { 4, 6 }, text = "Wolves gain +{0}% damage per kill (max {1} stacks); no extra activations." },
                new SkillDef { id = GrandChorus, name = "Grand Chorus", classId = "summoner", tier = 3, requiresMaxed = new[] { HarmonicCircle }, first = new[] { 55, 75 }, second = new[] { 50, 75 }, text = "Totem synergy bonuses increase by {0}%; a totem kill grants other totems +{1}% power (1/round)." },
                new SkillDef { id = EternalWake, name = "Eternal Wake", classId = "summoner", tier = 3, requiresMaxed = new[] { FuneralRites }, first = new[] { 8, 12 }, second = new[] { 15, 25 }, text = "Fade grants a shield equal to {0}% max HP and empowers the next summon by +{1}%." },
                new SkillDef { id = UnbrokenCircle, name = "Unbroken Circle", classId = "summoner", tier = 3, requiresMaxed = new[] { EternalVigils }, first = new[] { 8, 12 }, second = new[] { 50, 75 }, third = new[] { 2, 3 }, text = "3 summons: -{0}% damage taken; when a summon fades, heal {2}% max HP." },
                new SkillDef { id = WorldTitan, name = "World Titan", classId = "summoner", tier = 3, requiresMaxed = new[] { PrimalVessel }, first = new[] { 60, 85 }, second = new[] { 1, 2 }, text = "Avatar +{0}% dmg, +{1} round(s); 1st fade resummons for 3 rounds." },
                new SkillDef { id = VerdantOvergrowth, name = "Verdant Overgrowth", classId = "summoner", tier = 3, requiresMaxed = new[] { BloodrootBloom }, first = new[] { 75, 100 }, text = "Heal extends summons +1 round (1/round), 2 triggers/round, overheal {0}%." },
                new SkillDef { id = SpiritSovereign, name = "Spirit Sovereign", classId = "summoner", tier = 3, first = new[] { 15, 25 }, text = "Summons last +1 round; at round start, active summons gain +{0}% power for the fight." },
                new SkillDef { id = CallOfTheAncients, name = "Call of the Ancients", classId = "summoner", tier = 3, first = new[] { 20, 30 }, second = new[] { 10, 15 }, text = "1/battle lethal: fade oldest summon, heal {0}%, shield {1}%, Rite Wolf." },
                new SkillDef { id = PrimalConvergence, name = "Primal Convergence", classId = "summoner", tier = 3, first = new[] { 6, 5 }, second = new[] { 1, 2 }, third = new[] { 65, 90 }, text = "Every {0}th Summon action empowers all active summons by +{2}% and extends the next summon by 1 round." },
                new SkillDef { id = ReapingTide, name = "Reaping Tide", classId = "summoner", tier = 3, first = new[] { 35, 45 }, second = new[] { 20, 35 }, third = new[] { 3, 5 }, text = "Below {0}% HP: +{1}% summon dmg; kills heal {2}% max HP & +1 round." },

                // Shadowblade Tier 2 - Choice-node pairs
                new SkillDef { id = Exsanguinate, name = "Exsanguinate", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Opportunity }, excludes = new[] { WitheringMiasma }, first = new[] { 80, 120 }, text = "Bleed at max stacks: rupture oldest for {0}% attack before adding new stack." },
                new SkillDef { id = WitheringMiasma, name = "Withering Miasma", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Poison }, excludes = new[] { Exsanguinate }, first = new[] { 2, 3 }, second = new[] { 12, 20 }, text = "Poisoned enemies deal {0}% less damage per Poison stack, up to {1}%." },
                new SkillDef { id = TwinFang, name = "Twin Fang", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Backstab }, excludes = new[] { AcrobaticAssault }, first = new[] { 25, 0 }, second = new[] { 0, 100 }, text = "Off-hand hits and extra attacks can trigger Backstab: at -{0}% chance or +{1}% full chance." },
                new SkillDef { id = AcrobaticAssault, name = "Acrobatic Assault", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Afterimage }, excludes = new[] { TwinFang }, first = new[] { 35, 50 }, text = "Counterattacks also deal {0}% of their damage to all other enemies." },
                new SkillDef { id = Blindspot, name = "Blindspot", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Smoke }, excludes = new[] { ReapersDue }, first = new[] { 0, 25 }, text = "Attacks vs Blinded enemies are guaranteed crits; at R2 they deal +{1}% crit damage." },
                new SkillDef { id = ReapersDue, name = "Reaper's Due", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Instinct }, excludes = new[] { Blindspot }, first = new[] { 25, 35 }, second = new[] { 60, 100 }, text = "Once per battle, first enemy below {0}% HP is marked. Next hit executes (boss: +{1}% dmg)." },
                new SkillDef { id = BloodOath, name = "Blood Oath", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Vanish }, excludes = new[] { VanishingAct }, first = new[] { 12, 8 }, second = new[] { 25, 35 }, third = new[] { 8, 12 }, text = "Battle start: lose {0}% max HP to gain +{1}% Extra Attack chance and +{2}% lifesteal for the fight." },
                new SkillDef { id = VanishingAct, name = "Vanishing Act", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Vanish }, excludes = new[] { BloodOath }, first = new[] { 15, 25 }, text = "When Vanish triggers, all enemies are Blinded and you gain +{0}% crit chance while any Vanish dodge remains." },
                new SkillDef { id = Momentum, name = "Momentum", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Afterimage }, excludes = new[] { GracefulLethality }, first = new[] { 5, 6 }, second = new[] { 2, 3 }, third = new[] { 3, 5 }, text = "Each dodge grants 1 Momentum (max {3}): +{0}% attack and +{1}% crit chance per stack. Stacks last 3 turns and refresh on dodge." },
                new SkillDef { id = GracefulLethality, name = "Graceful Lethality", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Evasion }, excludes = new[] { Momentum }, first = new[] { 75, 65 }, second = new[] { 15, 25 }, text = "Dodge above {0}% converts 1:1 to bonus crit chance, up to +{1}% at 90% dodge." },
                // Shadowblade Tier 2 - Normal skills
                new SkillDef { id = UmbralEcho, name = "Umbral Echo", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Afterimage }, first = new[] { 3, 4 }, second = new[] { 45, 65 }, text = "Each dodge stores an echo (max {0}). Next main attack releases all echoes as hits for {1}% attack each." },
                new SkillDef { id = MarkedForDeath, name = "Marked for Death", classId = "shadowblade", tier = 2, requiresMaxed = new[] { DeathMark }, first = new[] { 12, 20 }, text = "Mark healthiest enemy at battle start; it takes +{0}% damage from you. On death, mark passes to healthiest remaining." },
                new SkillDef { id = ToxicBloom, name = "Toxic Bloom", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Poison }, first = new[] { 2, 4 }, text = "When a poisoned enemy dies, Poison stacks spread to all other enemies, capped at {0} stacks each." },
                new SkillDef { id = SanguineTonic, name = "Sanguine Tonic", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Poison }, first = new[] { 15, 25 }, text = "{0}% of Bleed and Poison damage you deal heals you." },
                new SkillDef { id = Caltrops, name = "Caltrops", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Smoke }, first = new[] { 40, 70 }, text = "When an enemy misses you or you dodge its attack, it takes {0}% attack and is Blinded." },
                new SkillDef { id = LaceratingStrikes, name = "Lacerating Strikes", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Opportunity }, first = new[] { 2, 3 }, second = new[] { 10, 15 }, text = "Each Bleed stack reduces enemy defense by {0}%, up to {1}%." },
                new SkillDef { id = ToxicReflex, name = "Toxic Reflex", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Poison }, first = new[] { 1, 2 }, second = new[] { 2, 3 }, text = "Dodging an attack applies {0} Poison stack(s) to the attacker for {1} turns." },
                new SkillDef { id = CruelIntent, name = "Cruel Intent", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Instinct }, first = new[] { 25, 40 }, text = "Your Bleed and Poison damage deals +{0}% against enemies below 50% HP." },
                new SkillDef { id = MiasmicVeil, name = "Miasmic Veil", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Smoke }, first = new[] { 1, 2 }, text = "When Smoke Bomb blinds, also apply {0} Bleed and {0} Poison stacks to each enemy." },
                new SkillDef { id = FanOfKnives, name = "Fan of Knives", classId = "shadowblade", tier = 2, requiresMaxed = new[] { Opportunity }, first = new[] { 3, 2 }, second = new[] { 50, 70 }, text = "Every {0}th landed turn attack throws knives at all other enemies for {1}% attack, applying 1 Bleed and 1 Poison." },
                // Shadowblade Tier 3 - Anchored
                new SkillDef { id = CourtOfShadows, name = "Court of Shadows", classId = "shadowblade", tier = 3, requiresMaxed = new[] { UmbralEcho }, first = new[] { 2, 3 }, second = new[] { 35, 50 }, text = "Every 2 dodges summons a shadow (max {0}). At round end, each strikes lowest-HP enemy for {1}% attack." },
                new SkillDef { id = Nightfall, name = "Nightfall", classId = "shadowblade", tier = 3, requiresMaxed = new[] { Caltrops }, first = new[] { 100, 150 }, text = "If you dodged last round, all enemies are Blinded at round start. Blinded misses deal {0}% attack." },
                new SkillDef { id = DeathsEncore, name = "Death's Encore", classId = "shadowblade", tier = 3, requiresMaxed = new[] { TwinFang }, first = new[] { 200, 300 }, text = "Critical kills grant an extra attack and reset Backstab. Crits on bosses below 15% HP deal +{0}% bonus damage." },
                new SkillDef { id = ShadowTwin, name = "Shadow Twin", classId = "shadowblade", tier = 3, requiresMaxed = new[] { FanOfKnives }, first = new[] { 3, 2 }, second = new[] { 110, 160 }, third = new[] { 1, 2 }, text = "Every {0}th landed turn attack, your shadow strikes same target for {1}% attack. If Bleeding, spreads up to {2} Bleed stacks to others." },
                new SkillDef { id = AssassinsContract, name = "Assassin's Contract", classId = "shadowblade", tier = 3, requiresMaxed = new[] { VanishingAct }, first = new[] { 30, 40 }, second = new[] { 20, 20 }, third = new[] { 3, 3 }, text = "Battle start: mark highest-max-HP enemy. Kill resets Vanish/Perfect Dodge and grants extra attack; at R2 also +{2}% crit for {3} turns. Boss: completes at {0}% HP." },
                new SkillDef { id = PerfectForm, name = "Perfect Form", classId = "shadowblade", tier = 3, requiresMaxed = new[] { Momentum }, first = new[] { 6, 8 }, second = new[] { 20, 30 }, third = new[] { 1, 2 }, text = "Momentum stacks no longer expire, cap {0}. At max stacks, attacks vs enemies below 50% HP deal +{1}% dmg; crits refresh Bleed/Poison by {2} turn(s)." },
                // Shadowblade Tier 3 - Generic
                new SkillDef { id = CrimsonTide, name = "Crimson Tide", classId = "shadowblade", tier = 3, first = new[] { 35, 50 }, text = "Bleed ticks splash {0}% to other enemies. Bleeding death transfers stacks; Exsanguinate rupture copies 1 stack." },
                new SkillDef { id = DeathIncarnate, name = "Death Incarnate", classId = "shadowblade", tier = 3, first = new[] { 8, 12 }, second = new[] { 3, 5 }, third = new[] { 4, 3 }, text = "Executions grant extra attack and +{0}% crit for the fight (max {1} stacks). Bosses: triggers every {2}th landed attack." },
                new SkillDef { id = Plaguefather, name = "Plaguefather", classId = "shadowblade", tier = 3, first = new[] { 50, 75 }, second = new[] { 2, 3 }, third = new[] { 1, 2 }, text = "1/round: enemies with Bleed+Poison take extra tick of each at {0}% power. Poisoned death spreads {1} Poison and {2} Bleed stacks." },
                new SkillDef { id = Shatterpoint, name = "Shatterpoint", classId = "shadowblade", tier = 3, first = new[] { 4, 6 }, second = new[] { 30, 45 }, text = "Counters and Backstabs reduce defense by {0}% for the fight, up to {1}%. Counters can now crit." },

                // Paladin Tier 2 - Choice-node pairs
                new SkillDef { id = MartyrsVow, name = "Martyr's Vow", classId = "paladin", tier = 2, requiresMaxed = new[] { SacredShield }, excludes = new[] { UnburdenedFaith }, first = new[] { 35, 50 }, second = new[] { 10, 16 }, text = "Barrier absorbs store {0}% as Zeal (cap {1}% max HP). Consecration consumes Zeal for 100% bonus dmg. Barrier break releases Zeal as AoE." },
                new SkillDef { id = UnburdenedFaith, name = "Unburdened Faith", classId = "paladin", tier = 2, requiresMaxed = new[] { AegisFaith }, excludes = new[] { MartyrsVow }, first = new[] { 50, 75 }, second = new[] { 6, 10 }, text = "Cannot gain barrier; attempts heal for {0}% instead. While barrierless: -{1}% damage taken; Retribution triggers on every hit." },
                new SkillDef { id = SwordOfFaith, name = "Sword of Faith", classId = "paladin", tier = 2, requiresMaxed = new[] { CrusaderSmite }, excludes = new[] { SanctifiedStrikes }, first = new[] { 30, 50 }, text = "Attacks add bonus damage equal to {0}% of your defense." },
                new SkillDef { id = SanctifiedStrikes, name = "Sanctified Strikes", classId = "paladin", tier = 2, requiresMaxed = new[] { Consecration }, excludes = new[] { SwordOfFaith }, first = new[] { 3, 2 }, second = new[] { 45, 65 }, text = "Every {0}th landed turn attack while barred casts focused Consecration at {1}% power." },
                new SkillDef { id = VerdictOfTheJust, name = "Verdict of the Just", classId = "paladin", tier = 2, requiresMaxed = new[] { Judgment }, excludes = new[] { RighteousFury }, first = new[] { 50, 80 }, second = new[] { 4, 6 }, third = new[] { 15, 25 }, text = "Judgment stun blocked by boss: deal +{0}% dmg, gain {1}% max HP barrier. Stunned enemies take +{2}% damage." },
                new SkillDef { id = RighteousFury, name = "Righteous Fury", classId = "paladin", tier = 2, requiresMaxed = new[] { Judgment }, excludes = new[] { VerdictOfTheJust }, first = new[] { 1, 2 }, second = new[] { 2, 3 }, text = "Each crit counts as {0} extra attack toward Judgment and grants {1}% max HP barrier." },
                new SkillDef { id = SanctifiedFlame, name = "Sanctified Flame", classId = "paladin", tier = 2, requiresMaxed = new[] { RadiantWard }, excludes = new[] { DawnfireBrand }, first = new[] { 60, 90 }, second = new[] { 25, 40 }, text = "Healing deals {0}% of HP restored as AoE damage. 1/round: overheal becomes {1}% barrier." },
                new SkillDef { id = DawnfireBrand, name = "Dawnfire Brand", classId = "paladin", tier = 2, requiresMaxed = new[] { Consecration }, excludes = new[] { SanctifiedFlame }, first = new[] { 3, 5 }, second = new[] { 10, 15 }, text = "First attack each round while barred applies Dawnburn ({0}% max HP/turn, 2 turns). Burning enemies take +{1}% damage from Smite/Consecration." },
                new SkillDef { id = ChargedFaith, name = "Charged Faith", classId = "paladin", tier = 2, requiresMaxed = new[] { Consecration }, excludes = new[] { BattleTrance }, first = new[] { 3, 2 }, second = new[] { 75, 100 }, text = "Barrier gain/healing grants 1 Charge (max {0}). At max, next Consecration fires twice (2nd at {1}% power), then resets." },
                new SkillDef { id = BattleTrance, name = "Battle Trance", classId = "paladin", tier = 2, requiresMaxed = new[] { DevoutStrike }, excludes = new[] { ChargedFaith }, first = new[] { 4, 6 }, second = new[] { 4, 6 }, third = new[] { 10, 15 }, text = "Each turn attack grants 1 Trance (max {0}): +{1}% attack per stack. At max stacks also gain +{2}% crit chance." },
                // Paladin Tier 2 - Normal skills
                new SkillDef { id = ChainsOfLight, name = "Chains of Light", classId = "paladin", tier = 2, requiresMaxed = new[] { Judgment }, first = new[] { 10, 15 }, text = "Judgment stun chains to one other enemy. Stunned enemies take +{0}% Consecration damage." },
                new SkillDef { id = PenitentsFury, name = "Penitent's Fury", classId = "paladin", tier = 2, requiresMaxed = new[] { Retribution }, first = new[] { 5, 7 }, second = new[] { 4, 6 }, third = new[] { 2, 3 }, text = "Taking health damage grants 1 Penance (max {0}): +{1}% attack and +{2}% damage reduction per stack." },
                new SkillDef { id = StandardOfDawn, name = "Standard of Dawn", classId = "paladin", tier = 2, requiresMaxed = new[] { Consecration }, first = new[] { 4, 5 }, second = new[] { 20, 30 }, third = new[] { 5, 8 }, text = "Battle start: banner for {0} rounds - Consecration/Retribution/Smite deal +{1}% damage. Expiry heals {2}% max HP." },
                new SkillDef { id = WrathfulReckoning, name = "Wrathful Reckoning", classId = "paladin", tier = 2, requiresMaxed = new[] { RadiantWard }, first = new[] { 2, 3 }, second = new[] { 30, 50 }, text = "Barrier break: next {0} attacks deal +{1}% damage and cannot miss." },
                new SkillDef { id = VengefulMark, name = "Vengeful Mark", classId = "paladin", tier = 2, requiresMaxed = new[] { Retribution }, first = new[] { 30, 50 }, text = "Enemy that hits you is Vengeful for 2 turns. Next attack vs Vengeful cannot miss, deals +{0}% damage." },
                new SkillDef { id = AegisPulse, name = "Aegis Pulse", classId = "paladin", tier = 2, requiresMaxed = new[] { SacredShield }, first = new[] { 25, 40 }, text = "Gaining a barrier deals {0}% attack + {0}% defense to all enemies, once per round." },
                new SkillDef { id = StalwartHeart, name = "Stalwart Heart", classId = "paladin", tier = 2, requiresMaxed = new[] { LayOnHands }, first = new[] { 20, 30 }, second = new[] { 5, 8 }, text = "1/battle below 40% HP: -{0}% damage for 2 rounds; heal {1}% max HP at start of each round." },
                new SkillDef { id = HolyCharge, name = "Holy Charge", classId = "paladin", tier = 2, requiresMaxed = new[] { CrusaderSmite }, first = new[] { 50, 80 }, second = new[] { 5, 8 }, text = "First attack each battle: +{0}% damage, cannot miss, grants {1}% max HP barrier. If it kills, extra attack." },
                new SkillDef { id = ShieldBash, name = "Shield Bash", classId = "paladin", tier = 2, requiresMaxed = new[] { AegisFaith }, first = new[] { 3, 2 }, second = new[] { 40, 60 }, third = new[] { 80, 120 }, text = "Every {0}th barrier absorption stuns attacker for 1 turn and deals {1}% attack + {2}% defense." },
                new SkillDef { id = RelicOfTheDawn, name = "Relic of the Dawn", classId = "paladin", tier = 2, requiresMaxed = new[] { SacredShield }, first = new[] { 15, 25 }, second = new[] { 20, 30 }, text = "Battle start: one random Dawn Blessing - Blade +{0}% attack, Wall +{0}% defense, Mending +{1}% healing, Ward +{0}% barrier." },
                // Paladin Tier 3 - Anchored
                new SkillDef { id = UnbrokenOath, name = "Unbroken Oath", classId = "paladin", tier = 3, requiresMaxed = new[] { MartyrsVow }, first = new[] { 80, 120 }, second = new[] { 10, 15 }, text = "1/battle: lethal damage leaves you at 1 HP. Barrier bursts for Zeal + {0}% defense AoE; heal {1}% max HP." },
                new SkillDef { id = HostOfLight, name = "Host of Light", classId = "paladin", tier = 3, requiresMaxed = new[] { RelicOfTheDawn }, first = new[] { 50, 75 }, text = "Every 3rd round: Spirit Paladin fights for 2 rounds, attacking for {0}% attack + defense and casting Consecration at 50% power." },
                new SkillDef { id = GuiltyVerdict, name = "Guilty Verdict", classId = "paladin", tier = 3, requiresMaxed = new[] { ChainsOfLight }, first = new[] { 2, 3 }, second = new[] { 20, 30 }, text = "Enemies stunned/hit by Judgment become Guilty for {0} turns: +{1}% damage taken, no regen. Death spreads Guilt." },
                new SkillDef { id = FinalJudgment, name = "Final Judgment", classId = "paladin", tier = 3, requiresMaxed = new[] { ChainsOfLight }, first = new[] { 50, 75 }, second = new[] { 25, 40 }, text = "Judgment counts attacks twice. Judgment bonus ignores {0}% defense and deals +{1}% bonus damage." },
                new SkillDef { id = ChoirOfDawn, name = "Choir of Dawn", classId = "paladin", tier = 3, requiresMaxed = new[] { SanctifiedFlame }, first = new[] { 40, 60 }, second = new[] { 15, 25 }, text = "Every heal triggers free Consecration at {0}% power even without barrier (1/round); healing received +{1}%." },
                // Paladin Tier 3 - Generic
                new SkillDef { id = RadiantParagon, name = "Radiant Paragon", classId = "paladin", tier = 3, first = new[] { 6, 5 }, second = new[] { 6, 8 }, text = "Heal/absorb/stun grants 1 Radiance (max {0}). At max: next attack is guaranteed Judgment crit, heal {1}% max HP, then reset." },
                new SkillDef { id = EternalSanctum, name = "Eternal Sanctum", classId = "paladin", tier = 3, first = new[] { 50, 75 }, second = new[] { 10, 15 }, text = "Consecration triggers at round start without barrier at {0}% power. Each heal grants 1 Sanctum (max 3): +{1}% Consecration per stack." },
                new SkillDef { id = CrusadersAscension, name = "Crusader's Ascension", classId = "paladin", tier = 3, first = new[] { 6, 4 }, second = new[] { 4, 6 }, third = new[] { 2, 3 }, text = "Smite/Judgment grants 1 Crusade (max {0}): +{1}% attack and +{2}% defense per stack. At max: every 3rd attack triggers both." },
                new SkillDef { id = EverlastingSanctuary, name = "Everlasting Sanctuary", classId = "paladin", tier = 3, first = new[] { 4, 6 }, text = "Round start: if barrier below {0}% max HP, restore to that amount." },
                new SkillDef { id = SunforgedAvatar, name = "Sunforged Avatar", classId = "paladin", tier = 3, first = new[] { 35, 50 }, second = new[] { 80, 120 }, third = new[] { 8, 12 }, text = "While barred: attacks/Consecration gain +{0}% defense damage. Barrier break: {1}% defense AoE, gain {2}% max HP barrier (1/round)." },
                new SkillDef { id = AvatarOfRetribution, name = "Avatar of Retribution", classId = "paladin", tier = 3, first = new[] { 100, 150 }, second = new[] { 40, 60 }, text = "Retribution triggers on every enemy hit regardless of barrier, +{0}% defense bonus; splashes {1}% to other enemies." },
            };
        }

        static SkillDef BladeCharmer(string id, string name, string text, int[] first, int[] second = null, int[] third = null)
        {
            var skill = Skill(id, name, text, null, first, second, third);
            skill.classId = "blade_charmer";
            return skill;
        }

        static SkillDef BladeCharmerMod(string id, string name, string baseId, string text, int[] first, int[] second = null)
        {
            var skill = BladeCharmer(id, name, text, first, second);
            skill.requires = new[] { baseId };
            skill.modifies = FindBaseName(baseId);
            return skill;
        }

        static SkillDef Duelist(string id, string name, string text, int[] first, int[] second = null, int[] third = null)
        {
            var skill = Skill(id, name, text, null, first, second, third);
            skill.classId = "duelist";
            return skill;
        }

        static SkillDef DuelistMod(string id, string name, string baseId, string text, int[] first, int[] second = null)
        {
            var skill = Duelist(id, name, text, first, second);
            skill.requires = new[] { baseId };
            skill.modifies = FindBaseName(baseId);
            return skill;
        }

        static SkillDef Summoner(string id, string name, string text, int[] first, int[] second = null, int[] third = null)
        {
            var skill = Skill(id, name, text, null, first, second, third);
            skill.classId = "summoner";
            return skill;
        }

        static SkillDef SummonerMod(string id, string name, string baseId, string text, int[] first, int[] second = null)
        {
            var skill = Summoner(id, name, text, first, second);
            skill.requires = new[] { baseId };
            skill.modifies = FindBaseName(baseId);
            return skill;
        }

        static string FindBaseName(string baseId)
        {
            switch (baseId)
            {
                // Blade Charmer
                case DaggerFan: return "Dagger Fan";
                case ConjureGreataxe: return "Conjure Greataxe";
                case WhirlingBlades: return "Whirling Blades";
                case BladeWard: return "Blade Ward";
                case BladeCommand: return "Blade Command";
                case ArcaneEdge: return "Arcane Edge";
                case HailOfKnives: return "Hail of Knives";
                case MirrorWard: return "Mirror Ward";
                case TitansSwing: return "Titan's Swing";
                case GrandArmory: return "Grand Armory";
                // Duelist
                case DuelistPrecision: return "Precision";
                case Parry: return "Parry";
                case FocusedStrike: return "Focused Strike";
                case BladeDance: return "Blade Dance";
                case Flurry: return "Flurry";
                case Disarm: return "Disarm";
                case Feint: return "Feint";
                case VitalPoint: return "Vital Point";
                case LastStand: return "Last Stand";
                case DuelistsPledge: return "Duelist's Pledge";
                // Summoner
                case CallSpiritWolf: return "Call Spirit Wolf";
                case SparkWisp: return "Spark Wisp";
                case HealingTotem: return "Healing Totem";
                case StoneTotem: return "Stone Totem";
                case FeralBond: return "Feral Bond";
                case TotemMastery: return "Totem Mastery";
                case SpiritFeast: return "Spirit Feast";
                case RiteOfTheHunt: return "Rite of the Hunt";
                case AncestralGuard: return "Ancestral Guard";
                case AvatarOfTheWild: return "Avatar of the Wild";
                default: return baseId;
            }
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

        static SkillDef Spell(string id, string name, string text, int[] first, int[] second = null,
            int[] third = null, int[] fourth = null)
        {
            var skill = Skill(id, name, text, null, first, second, third, fourth);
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
            int[] second = null, int[] third = null, int[] fourth = null) =>
            new SkillDef
            {
                id = id, name = name, classId = "shadowblade", text = text, requires = requires,
                first = first, second = second, third = third, fourth = fourth
            };

        public static bool IsModifier(SkillDef skill) => skill != null && skill.modifies != null;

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

        public static bool IsOfferEligible(RunData run, string id)
        {
            if (run == null) return false;
            var skill = Find(id);
            if (skill == null || skill.classId != Classes.OrDefault(run.classId).id) return false;
            int level = Level(run, id);
            if (level > 0) return level < skill.MaxLevel;
            return CanLearn(run, skill);
        }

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
