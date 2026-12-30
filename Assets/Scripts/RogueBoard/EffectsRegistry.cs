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
            Silence = "silence";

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
            if (e.blinded) list.Add(ActiveEffect.Of(Blind, 0, 0));
            if (e.silenced) list.Add(ActiveEffect.Of(Silence, 0, 0));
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
                list.Add(new CombatantSnapshot
                {
                    name = e.name,
                    boss = e.boss,
                    alive = e.hp > 0,
                    hp = Math.Max(0, e.hp),
                    maxHp = e.maxHp,
                    effects = EffectsRegistry.ForEnemy(e),
                });
            return list;
        }

        List<ActiveEffect> SnapshotHero()
        {
            var list = new List<ActiveEffect>();
            if (shield > 0) list.Add(ActiveEffect.Of(EffectsRegistry.Shield, shield, 0));
            if (stacks > 0) list.Add(ActiveEffect.Of(EffectsRegistry.ArcaneStacks, stacks, 0));
            if (poisoned) list.Add(ActiveEffect.Of(EffectsRegistry.Poison, 0, 0));
            if (bleeding) list.Add(ActiveEffect.Of(EffectsRegistry.Bleed, 0, 0));
            return list;
        }
    }
}
