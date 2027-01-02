using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RogueBoard
{
    public enum EffectKind { Buff, Debuff }

    // One kind of non-permanent combat effect: its name, how its icon looks and how far it stacks.
    // Icons use class-specific sprite art when available; glyph/color remain as a fallback.
    public sealed class EffectDef
    {
        public readonly string id, name, glyph;
        public readonly EffectKind kind;
        public readonly int maxStacks;     // base cap; 0 = no fixed cap (the skill that applies it sets it)
        public readonly Color iconColor;
        public readonly Sprite icon;

        public EffectDef(string id, string name, string glyph, EffectKind kind, int maxStacks, Color iconColor, string iconResource = null)
        {
            this.id = id;
            this.name = name;
            this.glyph = glyph;
            this.kind = kind;
            this.maxStacks = maxStacks;
            this.iconColor = iconColor;
            icon = id == null ? null : (
                (string.IsNullOrEmpty(iconResource) ? null : Resources.Load<Sprite>(iconResource)) ??
                Resources.Load<Sprite>("Effects/spellweaver_" + id) ??
                Resources.Load<Sprite>("Effects/shadowblade_" + id) ??
                Resources.Load<Sprite>("Effects/paladin_" + id) ??
                Resources.Load<Sprite>("Effects/" + id));
        }
    }

    // One effect on one combatant at one moment of a fight. Built from the battle state and kept
    // in the turn log, so it never touches saved data.
    public struct ActiveEffect
    {
        public string id;
        public int stacks;   // 0 when the effect does not stack
        public int turns;    // turns left; 0 when it lasts until it is removed

        public static ActiveEffect Of(string id, int stacks, int turns) =>
            new ActiveEffect { id = id, stacks = stacks, turns = turns };

        // The plain number shown on a tile: stacks when there are several, otherwise turns left.
        public int Number => turns > 0 && stacks <= 1 ? turns : stacks;
    }

    // A combatant as it stands after one line of the log: enough for the health bars and icons.
    public sealed class CombatantSnapshot
    {
        public string name;
        public bool boss, alive;
        public int hp, maxHp;
        public List<ActiveEffect> effects = new List<ActiveEffect>();
    }

    public static class EffectsRegistry
    {
        // Enemy and hero effects share IDs where the meaning is the same (poison, bleed).
        public const string ArcaneStacks = "arcane_stacks", Shield = "shield", Immune = "immune",
            Poison = "poison", Bleed = "bleed", Burn = "burn", Freeze = "freeze", Blind = "blind",
            Silence = "silence", Momentum = "momentum", Echoes = "umbral_echoes",
            Shadows = "court_shadows", Contract = "assassins_contract", Marked = "marked_for_death",
            DefenseShred = "defense_shred", ContractTarget = "contract_target",
            Chilled = "chilled", Shocked = "shocked", ManaBurn = "mana_burn", ExplosiveRune = "explosive_rune", Harmony = "harmony", Hypothermia = "hypothermia";
        public const string Frostbite = "frostbite";
        public const string Battered = "battered";
        public const string Exposed = "exposed";
        public const string Dazed = "dazed";
        public const string Zeal = "zeal";
        public const string Penance = "penance";
        public const string Radiance = "radiance";
        public const string Charge = "charge";
        public const string Trance = "trance";
        public const string Crusade = "crusade";
        public const string Dawnburn = "dawnburn";
        public const string Guilty = "guilty";
        public const string Vengeful = "vengeful";
        public const string Wrathful = "wrathful";
        public const string Banner = "banner";
        public const string Sanctum = "sanctum";
        public const string Spirit = "spirit";
        public const string Stalwart = "stalwart";
        public const string Blessing = "blessing";
        public const string Stagger = "stagger";
        public const string SparkMark = "spark_mark";
        public const string SmolderingSpark = "smoldering_spark";
        public const string ElementalMarkFire = "elemental_mark_fire";
        public const string ElementalMarkFrost = "elemental_mark_frost";
        public const string ElementalMarkLightning = "elemental_mark_lightning";
        public const string OrbitShred = "orbit_shred";
        public const string DuelistShred = "duelist_shred";
        public const string OrbitingBlades = "orbiting_blades";
        public const string Tempo = "tempo";
        public const string Armory = "armory";
        public const string ArcaneTempo = "arcane_tempo";
        public const string Focus = "focus";
        public const string Flow = "flow";
        public const string CritDamageStacks = "crit_damage_stacks";
        public const string BlindMiss = "blind_miss";
        public const string LastStand = "last_stand";
        public const string Sentinel = "sentinel";
        public const string Ward = "ward";
        public const string PerfectStrike = "duelist_perfect_strike";
        public const string GuaranteedCrit = "duelist_guaranteed_crit";
        public const string SpiritWolf = "spirit_wolf";
        public const string RiteWolf = "rite_wolf";
        public const string SparkWisp = "spark_wisp";
        public const string HealingTotem = "healing_totem";
        public const string StoneTotem = "stone_totem";
        public const string AvatarOfTheWild = "avatar_of_the_wild";

        static readonly EffectDef[] All =
        {
            // Buffs
            new EffectDef(ArcaneStacks, "Arcane", "AR", EffectKind.Buff, 0, new Color(0.55f, 0.4f, 1f)),
            new EffectDef(Shield, "Shield", "SH", EffectKind.Buff, 0, new Color(0.35f, 0.78f, 1f)),
            new EffectDef(Immune, "Unstoppable", "UN", EffectKind.Buff, 1, new Color(0.95f, 0.8f, 0.3f)),
            // Debuffs
            new EffectDef(Poison, "Poison", "PO", EffectKind.Debuff, 0, new Color(0.45f, 0.85f, 0.2f)),
            new EffectDef(Bleed, "Bleed", "BL", EffectKind.Debuff, 2, new Color(0.8f, 0.1f, 0.12f)),
            new EffectDef(Burn, "Burn", "BU", EffectKind.Debuff, 1, new Color(1f, 0.5f, 0.1f)),
            new EffectDef(Freeze, "Frozen", "FR", EffectKind.Debuff, 1, new Color(0.5f, 0.9f, 1f)),
            new EffectDef(Blind, "Blind", "BD", EffectKind.Debuff, 1, new Color(0.45f, 0.45f, 0.5f), "Skills/feint"),
            new EffectDef(Silence, "Silence", "SI", EffectKind.Debuff, 1, new Color(0.6f, 0.3f, 0.75f)),
            new EffectDef(Frostbite, "Frostbite", "FB", EffectKind.Debuff, 1, new Color(0.6f, 0.85f, 1f)),
            new EffectDef(Battered, "Battered", "BA", EffectKind.Debuff, 1, new Color(0.7f, 0.5f, 0.3f)),
            new EffectDef(Exposed, "Exposed", "EX", EffectKind.Debuff, 1, new Color(1f, 0.85f, 0.4f)),
            new EffectDef(Dazed, "Dazed", "DZ", EffectKind.Debuff, 1, new Color(0.7f, 0.7f, 0.85f)),
            new EffectDef(Momentum, "Momentum", "MO", EffectKind.Buff, 8, new Color(0.25f, 0.7f, 0.85f)),
            new EffectDef(Echoes, "Echoes", "EC", EffectKind.Buff, 4, new Color(0.55f, 0.45f, 0.9f)),
            new EffectDef(Shadows, "Shadows", "SH", EffectKind.Buff, 3, new Color(0.35f, 0.35f, 0.45f)),
            new EffectDef(Contract, "Contract", "CT", EffectKind.Buff, 1, new Color(0.8f, 0.25f, 0.3f)),
            new EffectDef(Marked, "Marked", "MK", EffectKind.Debuff, 1, new Color(0.85f, 0.2f, 0.25f)),
            new EffectDef(DefenseShred, "Defense Shred", "DS", EffectKind.Debuff, 45, new Color(0.85f, 0.55f, 0.2f)),
            new EffectDef(ContractTarget, "Contract", "CT", EffectKind.Debuff, 1, new Color(0.8f, 0.25f, 0.3f)),
            new EffectDef(Chilled, "Chilled", "CH", EffectKind.Debuff, 1, new Color(0.45f, 0.8f, 1f)),
            new EffectDef(Shocked, "Shocked", "EL", EffectKind.Debuff, 1, new Color(0.95f, 0.85f, 0.25f)),
            new EffectDef(ManaBurn, "Mana Burn", "MB", EffectKind.Debuff, 1, new Color(0.7f, 0.35f, 0.95f)),
            new EffectDef(ExplosiveRune, "Rune", "RU", EffectKind.Debuff, 1, new Color(1f, 0.3f, 0.15f)),
            new EffectDef(Harmony, "Harmony", "HA", EffectKind.Buff, 4, new Color(0.4f, 0.85f, 0.75f)),
            new EffectDef(Hypothermia, "Hypothermia", "HY", EffectKind.Debuff, 1, new Color(0.55f, 0.75f, 0.9f)),
            // Paladin
            new EffectDef(Zeal, "Zeal", "ZE", EffectKind.Buff, 0, new Color(1f, 0.85f, 0.35f)),
            new EffectDef(Penance, "Penance", "PN", EffectKind.Buff, 7, new Color(0.75f, 0.6f, 0.9f)),
            new EffectDef(Radiance, "Radiance", "RD", EffectKind.Buff, 6, new Color(1f, 0.95f, 0.6f)),
            new EffectDef(Charge, "Charge", "CG", EffectKind.Buff, 3, new Color(0.6f, 0.9f, 1f)),
            new EffectDef(Trance, "Trance", "TR", EffectKind.Buff, 6, new Color(0.9f, 0.5f, 0.6f)),
            new EffectDef(Crusade, "Crusade", "CR", EffectKind.Buff, 6, new Color(0.9f, 0.4f, 0.2f)),
            new EffectDef(Dawnburn, "Dawnburn", "DB", EffectKind.Debuff, 0, new Color(1f, 0.6f, 0.2f)),
            new EffectDef(Guilty, "Guilty", "GU", EffectKind.Debuff, 0, new Color(0.9f, 0.7f, 0.3f)),
            new EffectDef(Vengeful, "Vengeful", "VG", EffectKind.Debuff, 0, new Color(0.7f, 0.2f, 0.2f)),
            new EffectDef(Wrathful, "Wrathful", "WR", EffectKind.Buff, 3, new Color(0.95f, 0.3f, 0.3f)),
            new EffectDef(Banner, "Banner", "BN", EffectKind.Buff, 0, new Color(0.95f, 0.9f, 0.7f)),
            new EffectDef(Sanctum, "Sanctum", "SC", EffectKind.Buff, 3, new Color(0.8f, 0.8f, 1f)),
            new EffectDef(Spirit, "Spirit", "SP", EffectKind.Buff, 0, new Color(0.7f, 1f, 1f)),
            new EffectDef(Stalwart, "Stalwart", "SW", EffectKind.Buff, 0, new Color(0.5f, 0.7f, 0.5f)),
            new EffectDef(Blessing, "Blessing", "BS", EffectKind.Buff, 0, new Color(1f, 0.9f, 0.5f)),
            // Spellweaver elemental marks
            new EffectDef(ElementalMarkFire, "Fire Mark", "FM", EffectKind.Debuff, 1, new Color(1f, 0.5f, 0.1f), "Effects/status_burning"),
            new EffectDef(ElementalMarkFrost, "Frost Mark", "FR", EffectKind.Debuff, 1, new Color(0.5f, 0.9f, 1f), "Effects/status_chilled"),
            new EffectDef(ElementalMarkLightning, "Lightning Mark", "LM", EffectKind.Debuff, 1, new Color(0.95f, 0.85f, 0.25f), "Effects/status_shocked"),
            // Blade Charmer / Duelist / Summoner
            new EffectDef(Stagger, "Staggered", "ST", EffectKind.Debuff, 1, new Color(0.85f, 0.65f, 0.2f), "Skills/disarm"),
            new EffectDef(SparkMark, "Spark Mark", "SM", EffectKind.Debuff, 1, new Color(0.5f, 0.9f, 1f)),
            new EffectDef(SmolderingSpark, "Smoldering", "SS", EffectKind.Debuff, 1, new Color(1f, 0.45f, 0.2f)),
            new EffectDef(OrbitShred, "Blade Shred", "OS", EffectKind.Debuff, 25, new Color(0.75f, 0.6f, 0.9f), "Effects/status_defense_shred"),
            new EffectDef(DuelistShred, "Duelist Shred", "DU", EffectKind.Debuff, 28, new Color(0.9f, 0.5f, 0.55f), "Skills/sundering_blades"),
            new EffectDef(OrbitingBlades, "Orbiting Blades", "OB", EffectKind.Buff, 0, new Color(0.75f, 0.8f, 1f), "Effects/status_orbiting_blades"),
            new EffectDef(Tempo, "Tempo", "TP", EffectKind.Buff, 3, new Color(0.95f, 0.75f, 0.4f), "Effects/status_tempo"),
            new EffectDef(Armory, "Armory", "AM", EffectKind.Buff, 15, new Color(0.8f, 0.75f, 0.55f), "Effects/status_blade_ward"),
            new EffectDef(ArcaneTempo, "Arcane Tempo", "AT", EffectKind.Buff, 8, new Color(0.65f, 0.5f, 1f), "Effects/status_momentum"),
            new EffectDef(Focus, "Focus", "FO", EffectKind.Buff, 0, new Color(0.55f, 0.85f, 1f), "Skills/focused_strike"),
            new EffectDef(Flow, "Flow", "FL", EffectKind.Buff, 12, new Color(0.45f, 0.95f, 0.75f), "Skills/flowing_steel"),
            new EffectDef(CritDamageStacks, "Crit Damage", "CD", EffectKind.Buff, 10, new Color(1f, 0.55f, 0.45f), "Skills/critical_mastery"),
            new EffectDef(BlindMiss, "Blinding Dance", "BM", EffectKind.Buff, 3, new Color(0.75f, 0.7f, 0.9f), "Skills/blinding_dance"),
            new EffectDef(LastStand, "Last Stand", "LS", EffectKind.Buff, 1, new Color(1f, 0.8f, 0.3f), "Skills/last_stand"),
            new EffectDef(PerfectStrike, "Perfect Strike", "PS", EffectKind.Buff, 1, new Color(0.95f, 0.8f, 0.35f), "Skills/duelists_pledge"),
            new EffectDef(GuaranteedCrit, "Guaranteed Crit", "GC", EffectKind.Buff, 1, new Color(1f, 0.55f, 0.35f), "Skills/duelist_precision"),
            new EffectDef(Sentinel, "Mirror Sentinel", "MS", EffectKind.Buff, 1, new Color(0.7f, 0.85f, 1f), "Effects/status_mirror_ward"),
            new EffectDef(Ward, "Warding Cadence", "WC", EffectKind.Buff, 4, new Color(0.65f, 0.9f, 0.85f), "Effects/status_damage_reduction"),
            new EffectDef(SpiritWolf, "Spirit Wolf", "SW", EffectKind.Buff, 0, new Color(0.65f, 0.8f, 1f)),
            new EffectDef(RiteWolf, "Rite Wolf", "RW", EffectKind.Buff, 0, new Color(0.95f, 0.65f, 0.45f)),
            new EffectDef(SparkWisp, "Spark Wisp", "SP", EffectKind.Buff, 0, new Color(0.5f, 0.9f, 1f)),
            new EffectDef(HealingTotem, "Healing Totem", "HT", EffectKind.Buff, 0, new Color(0.5f, 0.95f, 0.55f)),
            new EffectDef(StoneTotem, "Stone Totem", "SN", EffectKind.Buff, 0, new Color(0.75f, 0.75f, 0.7f)),
            new EffectDef(AvatarOfTheWild, "Avatar of the Wild", "AW", EffectKind.Buff, 0, new Color(0.85f, 0.75f, 0.35f)),
        };

        public static EffectDef Find(string id)
        {
            foreach (var def in All)
                if (def.id == id) return def;
            return null;
        }

        public static List<ActiveEffect> ForEnemy(Enemy e)
        {
            var list = new List<ActiveEffect>();
            if (e.immune > 0) list.Add(ActiveEffect.Of(Immune, 0, e.immune));
            if (e.poisonTurns > 0) list.Add(ActiveEffect.Of(Poison, e.poisonStacks, e.poisonTurns));
            if (e.bleeds.Count > 0)
            {
                int longest = 0;
                foreach (int turns in e.bleeds) longest = Math.Max(longest, turns);
                list.Add(ActiveEffect.Of(Bleed, e.bleeds.Count, longest));
            }
            if (e.burnTurns > 0) list.Add(ActiveEffect.Of(Burn, 0, e.burnTurns));
            if (e.frozen > 0) list.Add(ActiveEffect.Of(Freeze, 0, e.frozen));
            if (e.chilledTurns > 0) list.Add(ActiveEffect.Of(Chilled, 0, e.chilledTurns));
            if (e.shockedTurns > 0) list.Add(ActiveEffect.Of(Shocked, 0, e.shockedTurns));
            // Elemental marks from Spellweaver
            if (e.burnTurns > 0) list.Add(ActiveEffect.Of(ElementalMarkFire, 0, e.burnTurns));
            if (e.shockedTurns > 0) list.Add(ActiveEffect.Of(ElementalMarkLightning, 0, e.shockedTurns));
            if (e.chilledTurns > 0) list.Add(ActiveEffect.Of(ElementalMarkFrost, 0, e.chilledTurns));
            if (e.manaBurnTurns > 0) list.Add(ActiveEffect.Of(ManaBurn, 0, e.manaBurnTurns));
            if (e.hypothermiaTurns > 0) list.Add(ActiveEffect.Of(Hypothermia, 0, e.hypothermiaTurns));
            if (e.explosiveRuneTurns > 0) list.Add(ActiveEffect.Of(ExplosiveRune, 0, e.explosiveRuneTurns));
            if (e.dawnburnTurns > 0) list.Add(ActiveEffect.Of(Dawnburn, 0, e.dawnburnTurns));
            if (e.guiltyTurns > 0) list.Add(ActiveEffect.Of(Guilty, 0, e.guiltyTurns));
            if (e.vengefulTurns > 0) list.Add(ActiveEffect.Of(Vengeful, 0, e.vengefulTurns));
            if (e.blinded) list.Add(ActiveEffect.Of(Blind, 0, 0));
            if (e.silenced) list.Add(ActiveEffect.Of(Silence, 0, 0));
            if (e.frostbiteTurns > 0) list.Add(ActiveEffect.Of(Frostbite, 0, e.frostbiteTurns));
            if (e.batteredTurns > 0) list.Add(ActiveEffect.Of(Battered, 0, e.batteredTurns));
            if (e.exposedTurns > 0) list.Add(ActiveEffect.Of(Exposed, 0, e.exposedTurns));
            if (e.dazedMiss > 0) list.Add(ActiveEffect.Of(Dazed, 0, 0));
            if (e.shadowMarked) list.Add(ActiveEffect.Of(Marked, 0, 0));
            if (e.contractMarked) list.Add(ActiveEffect.Of(ContractTarget, 0, 0));
            if (e.staggerTurns > 0) list.Add(ActiveEffect.Of(Stagger, 0, e.staggerTurns));
            if (e.sparkMarkTurns > 0) list.Add(ActiveEffect.Of(SparkMark, 0, e.sparkMarkTurns));
            if (e.smolderingSparkTurns > 0) list.Add(ActiveEffect.Of(SmolderingSpark, 0, e.smolderingSparkTurns));
            if (e.bcOrbitDefenseShredPct > 0) list.Add(ActiveEffect.Of(OrbitShred, e.bcOrbitDefenseShredPct, 0));
            if (e.duelistDefenseShredPct > 0) list.Add(ActiveEffect.Of(DuelistShred, e.duelistDefenseShredPct, 0));
            return list;
        }
    }

    // Reads the battle's own fields into snapshots. Each log line keeps one, so the view can replay
    // the fight exactly as it stood at that line.
    partial class Battle
    {
        List<CombatantSnapshot> SnapshotEnemies()
        {
            var list = new List<CombatantSnapshot>(enemies.Count);
            foreach (var e in enemies)
            {
                var snapshot = new CombatantSnapshot
                {
                    name = e.name,
                    boss = e.boss,
                    alive = e.hp > 0,
                    hp = Math.Max(0, e.hp),
                    maxHp = e.maxHp,
                    effects = EffectsRegistry.ForEnemy(e),
                };
                if (IsShadowblade && sbDefenseShred.TryGetValue(e, out int shred) && shred > 0)
                    snapshot.effects.Add(ActiveEffect.Of(EffectsRegistry.DefenseShred, shred, 0));
                // Elemental marks from Spellweaver
                if (e.burnTurns > 0) snapshot.effects.Add(ActiveEffect.Of(EffectsRegistry.ElementalMarkFire, 0, e.burnTurns));
                if (e.shockedTurns > 0) snapshot.effects.Add(ActiveEffect.Of(EffectsRegistry.ElementalMarkLightning, 0, e.shockedTurns));
                if (e.chilledTurns > 0) snapshot.effects.Add(ActiveEffect.Of(EffectsRegistry.ElementalMarkFrost, 0, e.chilledTurns));
                list.Add(snapshot);
            }
            return list;
        }

        List<ActiveEffect> SnapshotHero()
        {
            var list = new List<ActiveEffect>();
            if (shield > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Shield, shield, 0));
            if (stacks > 0) list.Add(ActiveEffect.Of(EffectsRegistry.ArcaneStacks, stacks, 0));
            if (IsSpellweaver && swHarmony > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Harmony, swHarmony, 0));
            if (poisoned) list.Add(ActiveEffect.Of(EffectsRegistry.Poison, 0, 0));
            if (bleeding) list.Add(ActiveEffect.Of(EffectsRegistry.Bleed, 0, 0));
            if (IsShadowblade && Has("momentum") && sbMomentum > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Momentum, sbMomentum, SB("perfect_form") > 0 ? 0 : sbMomentumTurns));
            if (IsShadowblade && Has("umbral_echo") && sbEchoes > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Echoes, sbEchoes, 0));
            if (IsShadowblade && Has("court_of_shadows") && sbShadows > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Shadows, sbShadows, 0));
            if (IsShadowblade && Has("assassins_contract") && !sbContractCompleted) list.Add(ActiveEffect.Of(EffectsRegistry.Contract, 0, 0));
            if (IsPaladin) PalAddHeroEffects(list);
            if (IsBladeCharmer)
            {
                if (bcOrbitingBlades > 0) list.Add(ActiveEffect.Of(EffectsRegistry.OrbitingBlades, bcOrbitingBlades, 0));
                if (Has(Skills.CadenceMastery) && bcTempo > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Tempo, bcTempo, 0));
                if (Has(Skills.ArmoryAscendant) && bcArmoryStacks > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Armory, bcArmoryStacks, 0));
                if (Has(Skills.ArcaneTempo) && bcArcaneTempoStacks > 0) list.Add(ActiveEffect.Of(EffectsRegistry.ArcaneTempo, bcArcaneTempoStacks, 0));
                if (Has(Skills.WardingCadence) && bcWardDrStacks > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Ward, bcWardDrStacks, bcWardDrTurns));
                if (bcSentinelDrTurns > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Sentinel, 0, bcSentinelDrTurns));
            }
            if (IsDuelist)
            {
                if (duFocus > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Focus, duFocus, 0));
                if (duFlowStacks > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Flow, duFlowStacks, 0));
                if (duCritDamageStacks > 0) list.Add(ActiveEffect.Of(EffectsRegistry.CritDamageStacks, duCritDamageStacks, 0));
                { int blindStacks = enemies.Sum(e => e.duelistBlindStacks); if (blindStacks > 0) list.Add(ActiveEffect.Of(EffectsRegistry.BlindMiss, blindStacks, 0)); }
                if (duLastStandArmed || duLastStandDrTurns > 0 || duLastStandHealTurns > 0)
                    list.Add(ActiveEffect.Of(EffectsRegistry.LastStand, 0, Math.Max(duLastStandArmed ? 1 : 0, Math.Max(duLastStandDrTurns, duLastStandHealTurns))));
                if (duPerfectStrikeArmed) list.Add(ActiveEffect.Of(EffectsRegistry.PerfectStrike, 0, 0));
                else if (duNextGuaranteedCrit) list.Add(ActiveEffect.Of(EffectsRegistry.GuaranteedCrit, 0, 0));
            }
            if (IsSummoner)
            {
                AddSummonEffect(list, SummonKind.FallbackWolf, EffectsRegistry.SpiritWolf);
                AddSummonEffect(list, SummonKind.SpiritWolf, EffectsRegistry.SpiritWolf);
                AddSummonEffect(list, SummonKind.RiteWolf, EffectsRegistry.RiteWolf);
                AddSummonEffect(list, SummonKind.SparkWisp, EffectsRegistry.SparkWisp);
                AddSummonEffect(list, SummonKind.HealingTotem, EffectsRegistry.HealingTotem);
                AddSummonEffect(list, SummonKind.StoneTotem, EffectsRegistry.StoneTotem);
                AddSummonEffect(list, SummonKind.AvatarOfTheWild, EffectsRegistry.AvatarOfTheWild);
            }
            return list;
        }

        void AddSummonEffect(List<ActiveEffect> list, SummonKind kind, string effectId)
        {
            int count = 0, longest = 0;
            foreach (var s in suSummons)
                if (s.kind == kind)
                {
                    count++;
                    longest = Math.Max(longest, s.duration);
                }
            if (count > 0) list.Add(ActiveEffect.Of(effectId, count, longest));
        }
    }
}
