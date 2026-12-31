using System;
using System.Collections.Generic;
using UnityEngine;

namespace RogueBoard
{
    public enum EffectKind { Buff, Debuff }

    // One kind of non-permanent combat effect: its name, how its icon looks and how far it stacks.
    // Icons are placeholders (a colored tile with a short glyph) until real art exists.
    public sealed class EffectDef
    {
        public readonly string id, name, glyph;
        public readonly EffectKind kind;
        public readonly int maxStacks;     // base cap; 0 = no fixed cap (the skill that applies it sets it)
        public readonly Color iconColor;

        public EffectDef(string id, string name, string glyph, EffectKind kind, int maxStacks, Color iconColor)
        {
            this.id = id;
            this.name = name;
            this.glyph = glyph;
            this.kind = kind;
            this.maxStacks = maxStacks;
            this.iconColor = iconColor;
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
        public const string Zeal = "zeal", Penance = "penance", Radiance = "radiance", Charge = "charge",
            Trance = "trance", Crusade = "crusade", Dawnburn = "dawnburn", Guilty = "guilty", Vengeful = "vengeful",
            Wrathful = "wrathful", Banner = "banner", Sanctum = "sanctum", Spirit = "spirit", Stalwart = "stalwart", Blessing = "blessing";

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
            new EffectDef(Blind, "Blind", "BD", EffectKind.Debuff, 1, new Color(0.45f, 0.45f, 0.5f)),
            new EffectDef(Silence, "Silence", "SI", EffectKind.Debuff, 1, new Color(0.6f, 0.3f, 0.75f)),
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
            if (e.manaBurnTurns > 0) list.Add(ActiveEffect.Of(ManaBurn, 0, e.manaBurnTurns));
            if (e.hypothermiaTurns > 0) list.Add(ActiveEffect.Of(Hypothermia, 0, e.hypothermiaTurns));
            if (e.explosiveRuneTurns > 0) list.Add(ActiveEffect.Of(ExplosiveRune, 0, e.explosiveRuneTurns));
            if (e.dawnburnTurns > 0) list.Add(ActiveEffect.Of(Dawnburn, 0, e.dawnburnTurns));
            if (e.guiltyTurns > 0) list.Add(ActiveEffect.Of(Guilty, 0, e.guiltyTurns));
            if (e.vengefulTurns > 0) list.Add(ActiveEffect.Of(Vengeful, 0, e.vengefulTurns));
            if (e.blinded) list.Add(ActiveEffect.Of(Blind, 0, 0));
            if (e.silenced) list.Add(ActiveEffect.Of(Silence, 0, 0));
            if (e.shadowMarked) list.Add(ActiveEffect.Of(Marked, 0, 0));
            if (e.contractMarked) list.Add(ActiveEffect.Of(ContractTarget, 0, 0));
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
            return list;
        }
    }
}
