using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace RogueBoard
{
    // Full-screen, read-only presentation shared by run stats and the main-menu preview.
    public static class StatsScreen
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Color Background = new Color(0.09f, 0.07f, 0.15f, 1f);

        public static RectTransform ShowRun(RectTransform overlay, RunData run, Action onClose)
        {
            var worn = new LoadoutEntry[Equipment.SlotCount];
            for (int i = 0; i < Equipment.SlotCount; i++)
            {
                var slot = (Slot)i;
                var item = Equipment.Find(run.gear[i]);
                worn[i] = new LoadoutEntry
                {
                    item = item,
                    itemLevel = Equipment.WornLevel(run, slot),
                    smithLevel = Smithing.Level(run.slotLevels, i),
                    soulbound = Equipment.IsSoulboundSlot(run, slot),
                    canUpgrade = false
                };
            }
            return Build(overlay, run, worn, true, onClose);
        }

        public static RectTransform ShowMeta(RectTransform parent, MetaData meta, Action onClose)
        {
            var run = RunRules.NewHero(meta, 1);
            return Build(parent, run, EquipmentScreen.GetMetaLoadout(meta), false, onClose);
        }

        static RectTransform Build(RectTransform parent, RunData stats, LoadoutEntry[] worn, bool isRun, Action onClose)
        {
            var layer = UIFactory.Rect(parent, "HeroStats", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(layer);
            var background = UIFactory.Box(layer, "Background", Vector2.zero, Vector2.zero, Background);
            UIFactory.Stretch(background.rectTransform);
            background.raycastTarget = false;
            // A full-screen blocker prevents interaction with the board, HUD, menu, and controls.
            var blocker = UIFactory.Button(layer, Middle, Vector2.zero, Vector2.zero, "", () => { });
            UIFactory.Stretch((RectTransform)blocker.transform);
            blocker.image.color = new Color(0, 0, 0, 0);
            blocker.transition = Selectable.Transition.None;

            UnityAction close = () =>
            {
                UnityEngine.Object.Destroy(layer.gameObject);
                onClose?.Invoke();
            };

            UIFactory.Label(layer, Top, new Vector2(0, -38), new Vector2(760, 72), 48).text = "Hero Stats";
            LoadoutView.BuildWorn(layer, worn, slot => ShowEquipped(layer, slot, worn[(int)slot], stats, isRun),
                isRun ? LoadoutMode.RunStats : LoadoutMode.MetaStats, false);
            UIFactory.Label(layer, Top, new Vector2(0, -735), new Vector2(600, 60), 44).text = "Stats";
            StatSheet.BuildScroll(layer, stats);

            // Keep the close control clear of the worn-gear tiles and above the scroll view.
            var closeButton = UIFactory.Button(layer, new Vector2(0.5f, 0f), new Vector2(0, 75),
                new Vector2(280, 90), "Close", close);
            closeButton.GetComponentInChildren<Text>().fontSize = 32;
            return layer;
        }

        static void ShowEquipped(RectTransform parent, Slot slot, LoadoutEntry entry, RunData run, bool isRun)
        {
            var layer = UIFactory.Rect(parent, "EquippedDetail", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(layer);
            var shade = UIFactory.Button(layer, Middle, Vector2.zero, Vector2.zero, "", () => UnityEngine.Object.Destroy(layer.gameObject));
            UIFactory.Stretch((RectTransform)shade.transform);
            shade.image.color = new Color(0, 0, 0, 0.78f);
            shade.transition = Selectable.Transition.None;
            var panel = UIFactory.Box(layer, "Panel", Vector2.zero, new Vector2(820, 980),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;

            if (entry == null || entry.item == null)
                UIFactory.Label(panel, Middle, new Vector2(0, 40), new Vector2(700, 180), 42).text = "Nothing Equipped";
            else
            {
                ItemIcons.Tile(panel, Top, new Vector2(0, -70), 190, entry.item, entry.soulbound, () => { }).enabled = false;
                float y = -290;
                DetailLine(panel, ref y, 64, 42, entry.item.Title);
                DetailLine(panel, ref y, 58, 30, $"{entry.item.rarity} {Equipment.SlotName(slot)}");
                if (entry.soulbound) DetailLine(panel, ref y, 48, 28, "Soulbound");
                if (isRun) DetailLine(panel, ref y, 48, 30, $"Lv.{entry.itemLevel}");
                if (entry.smithLevel > 1 || !isRun)
                    DetailLine(panel, ref y, 48, 30, $"Smithing Lv.{entry.smithLevel}");
                var effective = isRun ? Equipment.Worn(run, slot) : Equipment.Effective(entry.item, 1, run.slotLevels);
                DetailLine(panel, ref y, 230, 30, effective?.Bonus("\n") ?? "");
            }
            UIFactory.Button(panel, new Vector2(0.5f, 0f), new Vector2(0, 45), new Vector2(560, 100), "Close",
                () => UnityEngine.Object.Destroy(layer.gameObject));
        }

        static void DetailLine(RectTransform panel, ref float y, float height, int size, string words)
        {
            UIFactory.Label(panel, Top, new Vector2(0, y), new Vector2(740, height), size).text = words;
            y -= height;
        }
    }
}
