using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RogueBoard
{
    // Equipment slots around the hero, then the stash as a scrolling grid of icons.
    // Tapping a slot upgrades it or takes its item off. Tapping a stash item equips or breaks it down.
    // Any number of pulled items can be worn, but only one soulbound item.
    public static class EquipmentScreen
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Color Gold = new Color(0.85f, 0.6f, 0.1f);

        const float BarY = -735f, GridTop = 800f;
        const float StashSize = 185f;

        static int reopenSlot = -1;   // keeps a slot open while it is upgraded repeatedly

        // One thing the player owns: a soulbound item, or a piece of pulled gear.
        class Entry
        {
            public ItemDef item;
            public bool soulbound;
            public OwnedGear gear;   // null for soulbound items
        }

        // Returns the stash list so the caller can remember how far it was scrolled.
        public static RectTransform Build(RectTransform parent, MetaData meta, Action onChanged,
            Action<Affinity> onPull)
        {
            var stash = new List<Entry>();
            var worn = CollectWorn(meta, stash);

            UIFactory.Label(parent, Top, new Vector2(0, -15), new Vector2(1000, 60), 40).text = "EQUIPMENT";
            var essence = UIFactory.Label(parent, new Vector2(1f, 1f), new Vector2(-25, -15), new Vector2(300, 60), 32);
            essence.alignment = TextAnchor.MiddleRight;
            essence.text = $"Essence {meta.essence}";
            var stones = UIFactory.Label(parent, new Vector2(0f, 1f), new Vector2(25, -15), new Vector2(300, 60), 32);
            stones.alignment = TextAnchor.MiddleLeft;
            stones.text = $"Stones {meta.smithingStones}";

            UIFactory.Button(parent, Top, new Vector2(0, -15), new Vector2(240, 80), "STATS",
                () => StatsScreen.ShowMeta(parent, meta, null));

            BuildWorn(parent, meta, worn, onChanged);
            BuildBar(parent, meta, onChanged, onPull);
            var content = BuildStash(parent, meta, worn, stash, onChanged);
            if (reopenSlot >= 0)
            {
                ShowSlot(parent, meta, (Slot)reopenSlot, worn[reopenSlot], onChanged);
                reopenSlot = -1;
            }
            return content;
        }

        static Entry[] CollectWorn(MetaData meta, List<Entry> stash)
        {
            var worn = new Entry[Equipment.SlotCount];
            var carried = Equipment.Find(meta.carried);
            if (carried != null && !Equipment.CanUse(carried, meta.activeClass)) carried = null;

            foreach (var id in meta.soulbound)
            {
                var item = Equipment.Find(id);
                if (item == null) continue;
                var entry = new Entry { item = item, soulbound = true };
                if (carried != null && id == meta.carried) worn[(int)item.slot] = entry;
                else stash?.Add(entry);
            }

            foreach (var gear in meta.owned)
            {
                var item = Equipment.Find(GearPulls.StarredId(gear));
                if (item == null) continue;
                var entry = new Entry { item = item, gear = gear };
                int slot = (int)item.slot;
                bool on = meta.loadout[slot] == gear.id && Equipment.CanUse(item, meta.activeClass)
                    && (carried == null || (int)carried.slot != slot);
                if (on) worn[slot] = entry;
                else stash?.Add(entry);
            }
            return worn;
        }

        // Same MetaData-only collection rules feed the main-menu read-only preview.
        public static LoadoutEntry[] GetMetaLoadout(MetaData meta)
        {
            var entries = CollectWorn(meta, null);
            var result = new LoadoutEntry[Equipment.SlotCount];
            for (int i = 0; i < result.Length; i++)
                result[i] = new LoadoutEntry
                {
                    item = entries[i]?.item,
                    soulbound = entries[i]?.soulbound ?? false,
                    itemLevel = 1,
                    smithLevel = Smithing.Level(meta.slotLevels, i),
                    canUpgrade = false
                };
            return result;
        }

        static void BuildWorn(RectTransform parent, MetaData meta, Entry[] worn, Action onChanged)
        {
            var entries = new LoadoutEntry[Equipment.SlotCount];
            for (int i = 0; i < entries.Length; i++)
                entries[i] = new LoadoutEntry
                {
                    item = worn[i]?.item,
                    soulbound = worn[i]?.soulbound ?? false,
                    itemLevel = 1,
                    smithLevel = Smithing.Level(meta.slotLevels, i),
                    canUpgrade = Smithing.CanUpgrade(meta, i)
                };
            LoadoutView.BuildWorn(parent, entries,
                slot => ShowSlot(parent, meta, slot, worn[(int)slot], onChanged),
                LoadoutMode.Equipment, true, meta.activeClass);
        }

        static void BuildBar(RectTransform parent, MetaData meta, Action onChanged, Action<Affinity> onPull)
        {
            var sort = UIFactory.Button(parent, Top, new Vector2(-360, BarY + 45), new Vector2(280, 90),
                meta.sortBySlot ? "By Slot" : "By Rarity", () =>
                {
                    meta.sortBySlot = !meta.sortBySlot;
                    onChanged();
                });
            sort.GetComponentInChildren<Text>().fontSize = 34;

            UIFactory.Label(parent, Top, new Vector2(0, BarY + 45), new Vector2(360, 90), 44).text = "STASH";

            var pull = UIFactory.Button(parent, Top, new Vector2(360, BarY + 45), new Vector2(280, 90), "Obtain Gear",
                () => ShowBanners(parent, meta, onPull));
            pull.image.color = Gold;
            pull.GetComponentInChildren<Text>().fontSize = 34;
        }

        static RectTransform BuildStash(RectTransform parent, MetaData meta, Entry[] worn, List<Entry> stash,
            Action onChanged)
        {
            var area = UIFactory.Rect(parent, "Stash", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(area);
            area.offsetMin = new Vector2(10, 170);   // leave room for the tabs
            area.offsetMax = new Vector2(-10, -GridTop);

            stash.Sort((a, b) =>
            {
                int slot = a.item.slot.CompareTo(b.item.slot);
                int rarity = b.item.rarity.CompareTo(a.item.rarity);
                int first = meta.sortBySlot ? slot : rarity;
                if (first != 0) return first;
                int second = meta.sortBySlot ? rarity : slot;
                return second != 0 ? second : b.item.stars.CompareTo(a.item.stars);
            });

            var content = ItemViews.ScrollGrid(area, 0, 0, 5, new Vector2(StashSize, StashSize));
            foreach (var entry in stash)
            {
                var picked = entry;
                var tile = ItemIcons.Tile(content, Middle, Vector2.zero, StashSize, entry.item, entry.soulbound,
                    () => ShowDetails(parent, meta, picked, worn, onChanged));
                // Gear for another class can be read, but looks unavailable.
                if (!Equipment.CanUse(entry.item, meta.activeClass))
                    tile.image.color *= new Color(0.4f, 0.4f, 0.4f, 1f);
            }
            if (stash.Count == 0)
                UIFactory.Label(area, Middle, Vector2.zero, new Vector2(800, 100), 32).text =
                    "Nothing in the stash yet.";
            return content;
        }

        // A dimmed layer with a panel on top. Tapping outside the panel closes it.
        static RectTransform Popup(RectTransform parent, float height, out Action close)
        {
            var layer = UIFactory.Rect(parent, "Popup", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(layer);
            Action shut = () => UnityEngine.Object.Destroy(layer.gameObject);
            close = shut;

            var shade = UIFactory.Button(layer, Middle, Vector2.zero, Vector2.zero, "", () => shut());
            UIFactory.Stretch((RectTransform)shade.transform);
            shade.image.color = new Color(0f, 0f, 0f, 0.75f);
            shade.transition = Selectable.Transition.None;

            return UIFactory.Box(layer, "Panel", Vector2.zero, new Vector2(820, height),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;
        }

        static void Line(RectTransform panel, ref float y, float height, int size, string words)
        {
            UIFactory.Label(panel, Top, new Vector2(0, y), new Vector2(760, height), size).text = words;
            y -= height;
        }

        // An equipment slot: its level, what is worn in it, and the upgrade button.
        static void ShowSlot(RectTransform parent, MetaData meta, Slot slot, Entry entry, Action onChanged)
        {
            int index = (int)slot;
            int level = Smithing.Level(meta.slotLevels, index);
            var panel = Popup(parent, 1100, out var close);

            float y = -30;
            Line(panel, ref y, 70, 46, $"{Equipment.SlotName(slot).ToUpper()} SLOT");
            Line(panel, ref y, 90, 30, $"+{Smithing.BonusPercent(level)}% HP, attack and defense\n+{Smithing.ExtraPercent(level)}% other stats");

            bool locked = Equipment.SlotBlocked(meta.activeClass, slot);
            if (entry != null && !locked)
            {
                ItemIcons.Tile(panel, Top, new Vector2(0, y - 10), 180, entry.item, entry.soulbound, () => { })
                    .enabled = false;
                y -= 210;
                Line(panel, ref y, 60, 38, $"{entry.item.Title}  ({entry.item.rarity})");
                Line(panel, ref y, 160, 34, Equipment.Effective(entry.item, 1, meta.slotLevels).Bonus("\n"));
            }
            else Line(panel, ref y, 430, 34, locked
                ? "The Duelist cannot equip off-hand items."
                : "Nothing worn in this slot.");

            bool maxed = level >= Smithing.MaxLevel;
            var upgrade = UIFactory.Button(panel, Top, new Vector2(0, -750), new Vector2(600, 110),
                locked ? "Unavailable to Duelist"
                    : maxed ? "Max level" : $"Upgrade: {Smithing.Cost(level)} stones (you have {meta.smithingStones})", () =>
                {
                    if (locked) return;
                    Smithing.Upgrade(meta, index);
                    reopenSlot = index;
                    onChanged();
                });
            upgrade.GetComponentInChildren<Text>().fontSize = 32;
            upgrade.image.color = Gold;
            upgrade.interactable = !locked && Smithing.CanUpgrade(meta, index);

            if (entry != null)
                UIFactory.Button(panel, Top, new Vector2(0, -875), new Vector2(600, 100), "Take off", () =>
                {
                    if (entry.soulbound) meta.carried = "";
                    else meta.loadout[index] = "";
                    onChanged();
                });

            UIFactory.Button(panel, Top, new Vector2(0, -990), new Vector2(600, 90), "Close", () => close());
        }

        // A stash item: its stats, then equip or break down.
        static void ShowDetails(RectTransform parent, MetaData meta, Entry entry, Entry[] worn, Action onChanged)
        {
            var item = entry.item;
            int slot = (int)item.slot;
            var current = worn[slot];
            bool usable = Equipment.CanUse(item, meta.activeClass);

            var panel = Popup(parent, 1200, out var close);
            ItemIcons.Tile(panel, Top, new Vector2(0, -30), 200, item, entry.soulbound, () => { }).enabled = false;

            float y = -245;
            Line(panel, ref y, 70, 46, item.Title);
            string pool = item.affinity == Affinity.None ? "Any class" : $"{item.affinity} only";
            Line(panel, ref y, 90, 30, $"{item.rarity} {Equipment.SlotName(item.slot)}  -  {pool}" +
                (entry.soulbound ? "\nSoulbound" : ""));
            Line(panel, ref y, 180, 38, Equipment.Effective(item, 1, meta.slotLevels).Bonus("\n"));

            if (entry.gear != null)
                Line(panel, ref y, 60, 30, entry.gear.stars >= GearPulls.MaxStars
                    ? "Max stars"
                    : $"{entry.gear.dupes}/{GearPulls.Needed(item.rarity, entry.gear.stars)} dupes to the next star");
            else y -= 60;

            Line(panel, ref y, 150, 28, current == null
                ? "Nothing worn in this slot."
                : $"Wearing: {current.item.Title}\n{Equipment.Effective(current.item, 1, meta.slotLevels).Bonus()}");

            bool slotBlocked = Equipment.SlotBlocked(meta.activeClass, item.slot);
            var equip = UIFactory.Button(panel, Top, new Vector2(0, -860), new Vector2(600, 100),
                usable ? "Equip" : slotBlocked ? "Duelist cannot use off-hand items" : $"Needs a {item.affinity} class", () =>
                {
                    if (entry.soulbound) meta.carried = item.id;
                    else
                    {
                        meta.loadout[slot] = entry.gear.id;
                        var carried = Equipment.Find(meta.carried);
                        if (carried != null && (int)carried.slot == slot) meta.carried = "";
                    }
                    onChanged();
                });
            equip.image.color = new Color(0.25f, 0.6f, 0.35f);
            equip.interactable = usable;

            int value = entry.soulbound ? Smithing.Value(item) : Smithing.Value(entry.gear);
            var breakDown = UIFactory.Button(panel, Top, new Vector2(0, -975), new Vector2(600, 100),
                $"Break down: +{value} stones", () => ConfirmBreakDown(parent, meta, entry, value, onChanged));
            breakDown.image.color = new Color(0.65f, 0.25f, 0.2f);

            UIFactory.Button(panel, Top, new Vector2(0, -1090), new Vector2(600, 90), "Close", () => close());
        }

        static void ConfirmBreakDown(RectTransform parent, MetaData meta, Entry entry, int value, Action onChanged)
        {
            var panel = Popup(parent, 620, out var close);
            float y = -40;
            string loses = entry.gear != null && (entry.gear.stars > 0 || entry.gear.dupes > 0)
                ? "Its stars and dupes are lost.\n" : "";
            Line(panel, ref y, 280, 36,
                $"Break down {entry.item.Title}\nfor {value} Smithing Stones?\n\n{loses}This can't be undone.");

            var yes = UIFactory.Button(panel, Top, new Vector2(0, -360), new Vector2(600, 100), "Break down", () =>
            {
                if (entry.soulbound) Smithing.BreakDownSoulbound(meta, entry.item.id);
                else Smithing.BreakDown(meta, entry.gear);
                onChanged();
            });
            yes.image.color = new Color(0.65f, 0.25f, 0.2f);
            UIFactory.Button(panel, Top, new Vector2(0, -480), new Vector2(600, 100), "Keep it", () => close());
        }

        static void ShowBanners(RectTransform parent, MetaData meta, Action<Affinity> onPull)
        {
            var panel = Popup(parent, 700, out var close);
            EssenceBox(panel, meta.essence);
            UIFactory.Label(panel, Top, new Vector2(0, -100), new Vector2(760, 80), 44).text = "Obtain Random Gear";

            var affinity = Classes.OrDefault(meta.activeClass).affinity;
            PullButton(panel, -220, "Standard", meta, () => onPull(Affinity.None));
            PullButton(panel, -370, affinity.ToString(), meta, () => onPull(affinity));
            UIFactory.Button(panel, Top, new Vector2(0, -550), new Vector2(600, 100), "Close", () => close());
        }

        // The word for the currency. An icon will take its place here later.
        const string EssenceWord = "Essence";
        static string EssencePrice(int amount) => $"{amount} {EssenceWord}";

        // How much essence the player has, in the top right of a popup.
        static void EssenceBox(RectTransform panel, int amount)
        {
            var box = UIFactory.Rect(panel, "EssenceBox", Vector2.one, new Vector2(-20, -20), new Vector2(300, 64));
            UIFactory.RoundedImage(box, new Color(0.07f, 0.06f, 0.13f));
            var label = UIFactory.Label(box, Middle, Vector2.zero, new Vector2(260, 64), 30);
            label.alignment = TextAnchor.MiddleLeft;
            label.text = EssenceWord;
            var value = UIFactory.Label(box, Middle, Vector2.zero, new Vector2(260, 64), 30, "Amount");
            value.alignment = TextAnchor.MiddleRight;
            value.text = amount.ToString();
        }

        static void PullButton(RectTransform panel, float y, string kind, MetaData meta, UnityAction pull)
        {
            var button = UIFactory.Button(panel, Top, new Vector2(0, y), new Vector2(600, 130),
                $"Obtain Random {kind} Gear\n{EssencePrice(GearPulls.Cost)}", pull);
            button.GetComponentInChildren<Text>().fontSize = 34;
            button.image.color = Gold;
            button.interactable = meta.essence >= GearPulls.Cost;
        }

        // What the last pull gave.
        public static void ShowPull(RectTransform parent, MetaData meta, PullResult pull, Affinity affinity,
            Action<Affinity> onPull, Action onClose)
        {
            var shade = UIFactory.Box(parent, "PullShade", Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.8f));
            UIFactory.Stretch(shade.rectTransform);
            var panel = UIFactory.Box(shade.transform, "Pull", Vector2.zero, new Vector2(800, 900),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;

            var item = pull.item;
            var gear = GearPulls.Owned(meta, item.id.Split('+')[0]);
            string headline = pull.isNew ? "NEW ITEM!" : pull.starredUp ? "STAR UP!"
                : pull.refunded ? "ALL MAXED\nEssence returned" : "DUPLICATE";
            UIFactory.Label(panel, Top, new Vector2(0, -40), new Vector2(760, 140), 52).text = headline;

            var card = ItemViews.Card(panel, new Vector2(0, 80), new Vector2(620, 340),
                $"{item.Title}\n{item.rarity} {Equipment.SlotName(item.slot)}\n\n{Equipment.Effective(item, 1, meta.slotLevels).Bonus("\n")}",
                ItemViews.RarityColor(item.rarity), false, () => { });
            ItemViews.AffinityMark(card.transform, item);

            UIFactory.Label(panel, Middle, new Vector2(0, -140), new Vector2(760, 60), 34).text =
                gear.stars >= GearPulls.MaxStars ? "Max stars"
                : $"{gear.dupes}/{GearPulls.Needed(item.rarity, gear.stars)} dupes to the next star";

            var again = UIFactory.Button(panel, Middle, new Vector2(0, -250), new Vector2(620, 120),
                $"Obtain Another ({EssencePrice(GearPulls.Cost)})", () => onPull(affinity));
            again.GetComponentInChildren<Text>().fontSize = 30;
            again.interactable = meta.essence >= GearPulls.Cost;
            UIFactory.Button(panel, Middle, new Vector2(0, -390), new Vector2(620, 120), "OK",
                () => onClose());
        }

        static RectTransform Area(RectTransform parent, string name, Vector2 min, Vector2 max)
        {
            var area = UIFactory.Rect(parent, name, Middle, Vector2.zero, Vector2.zero);
            area.anchorMin = min;
            area.anchorMax = max;
            area.offsetMin = area.offsetMax = Vector2.zero;
            return area;
        }
    }
}
