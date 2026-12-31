using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    public sealed class ResearchScreen
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Vector2 TopLeft = new Vector2(0f, 1f);

        // Header layout (pixels from the top edge of the header).
        const int TitleY = -20;          // title and essence tracker row
        const int StripY = -84;          // "1. Spend essence -> ..." line
        const int StripHeight = 60;      // room for two wrapped lines
        const int SlotsTop = 156;        // first research slot
        const int SlotStride = 106;      // slot height + gap
        const int SlotHeight = 96;
        const int SlotInset = 24;        // left inset of slot content
        const int CoachGap = 16;
        const int CoachHeight = 110;
        const int LockedHeaderHeight = 300;
        // The bottom nav tabs are 130 tall, 20 px above the bottom edge, plus a margin.
        const int NavTabHeight = 170;

        readonly RectTransform parent;
        readonly MetaData meta;
        readonly Action onStateChanged;
        readonly List<SlotTickHandle> slotTicks = new List<SlotTickHandle>();

        RectTransform detailPopup;
        RectTransform coachMark;

        sealed class SlotTickHandle
        {
            public int slotIndex;
            public Text timerText;
            public Image barFill;
        }

        public RectTransform CatalogContent { get; private set; }

        public ResearchScreen(RectTransform parent, MetaData meta, Action onStateChanged)
        {
            this.parent = parent;
            this.meta = meta;
            this.onStateChanged = onStateChanged;
            Build();
        }

        void Build()
        {
            slotTicks.Clear();

            int headerHeight = HeaderHeight();

            // Header container: anchored to the top of the parent, sized to its content
            var headerRect = new GameObject("Header", typeof(RectTransform)).GetComponent<RectTransform>();
            headerRect.SetParent(parent, false);
            headerRect.anchorMin = new Vector2(0f, 1f); // top-left
            headerRect.anchorMax = new Vector2(1f, 1f); // top-right
            // Set the pivot before the offsets: changing it afterwards moves the header down by half its height.
            headerRect.pivot = new Vector2(0.5f, 1f);
            headerRect.offsetMax = Vector2.zero; // top edge flush with parent top
            headerRect.offsetMin = new Vector2(0, -headerHeight); // extends headerHeight px down from top
            var headerImg = headerRect.gameObject.AddComponent<Image>();
            headerImg.color = new Color(0.06f, 0.05f, 0.1f);

            // Catalog area: below header, above nav tabs, with clipping
            var catalogArea = new GameObject("CatalogArea", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
            catalogArea.SetParent(parent, false);
            catalogArea.anchorMin = new Vector2(0f, 0f); // bottom-left
            catalogArea.anchorMax = new Vector2(1f, 1f); // top-right
            catalogArea.offsetMax = new Vector2(0, -headerHeight); // top edge below header
            catalogArea.offsetMin = new Vector2(0, NavTabHeight); // bottom edge above nav tabs
            catalogArea.pivot = new Vector2(0.5f, 0.5f);

            BuildCatalog(catalogArea);

            // Build header content
            headerRect.SetAsLastSibling(); // ensure header renders on top

            // Essence tracker in the top-left corner; the title sits centred on the same row.
            UIFactory.Label(headerRect, Top, new Vector2(0, TitleY), new Vector2(420, 56), 40, "Title").text = "RESEARCH";
            var essence = UIFactory.Label(headerRect, TopLeft, new Vector2(SlotInset, TitleY), new Vector2(340, 56), 30, "Essence");
            essence.alignment = TextAnchor.MiddleLeft;
            essence.text = $"Essence: {meta.essence}";

            var strip = UIFactory.Label(headerRect, Top, new Vector2(0, StripY), new Vector2(1040, StripHeight), 24, "Strip");
            double speed = ResearchRules.ResearchSpeed(meta);
            string speedSuffix = speed > 1.001 ? $"  ·  Speed x{speed:0.00}" : "";
            strip.text = $"1. Spend essence -> 2. Wait real time (continues offline) -> 3. Keep the permanent bonus{speedSuffix}";

            if (meta.bestLap < 7)
            {
                UIFactory.Label(headerRect, Top, new Vector2(0, -150), new Vector2(960, 120), 34, "Intro").text =
                    "Complete lap 7 to open the first Research slot.\nSpend essence and let time do the rest.";
                return;
            }

            BuildSlots(headerRect);
            MaybeShowCoachMark(headerRect);
        }

        // The header ends just below the last slot (plus the coach mark, while it is still to be shown),
        // so no empty band sits between the slots and the catalog.
        int HeaderHeight()
        {
            if (meta.bestLap < 7) return LockedHeaderHeight;
            int height = LastSlotBottom() + CoachGap;
            if (!meta.researchCoachShown) height += CoachGap + CoachHeight;
            return height;
        }

        // Distance from the header top to the bottom edge of the last slot row.
        static int LastSlotBottom() =>
            SlotsTop + (ResearchRules.SlotCount - 1) * SlotStride + SlotHeight;

        void BuildSlots(Transform header)
        {
            int unlocked = ResearchRules.UnlockedSlotCount(meta);
            long now = ResearchRules.SafeNowTicks(meta, DateTime.UtcNow.Ticks);

            for (int i = 0; i < ResearchRules.SlotCount; i++)
            {
                int slotIndex = i;
                float y = -SlotsTop - i * SlotStride;
                var row = UIFactory.Box(header, "Slot" + i, Top, new Vector2(0, y), new Vector2(1020, SlotHeight),
                    new Color(0.14f, 0.12f, 0.24f)).rectTransform;

                if (i >= unlocked)
                {
                    UIFactory.Label(row, Middle, Vector2.zero, new Vector2(980, 70), 28).text =
                        $"Slot {i + 1} — Unlocks at Best Lap {ResearchRules.SlotUnlockLap(i)}";
                    continue;
                }

                var slot = meta.researchSlots[i];
                if (string.IsNullOrEmpty(slot.id))
                {
                    UIFactory.Label(row, Middle, Vector2.zero, new Vector2(980, 70), 28).text =
                        $"Slot {i + 1}: Empty — choose a research below";
                    continue;
                }

                // Running research: name on top, progress bar under it, both flush left.
                var def = ResearchCatalog.Find(slot.id);
                var rec = ResearchRules.Record(meta, slot.id);
                var label = UIFactory.Label(row, TopLeft, new Vector2(SlotInset, -14), new Vector2(960, 44), 26);
                label.alignment = TextAnchor.MiddleLeft;
                label.text = $"{def.name} Lv {rec.level + 1}";

                var barBg = UIFactory.Box(row, "BarBg", TopLeft, new Vector2(SlotInset, -66), new Vector2(760, 18),
                    new Color(0.06f, 0.06f, 0.1f));
                var barFill = UIFactory.Box(barBg.transform, "Fill", Vector2.zero, Vector2.zero, new Color(0.3f, 0.75f, 0.45f));
                barFill.rectTransform.anchorMin = Vector2.zero;
                barFill.rectTransform.anchorMax = new Vector2(0f, 1f);
                barFill.rectTransform.offsetMin = barFill.rectTransform.offsetMax = Vector2.zero;

                var pause = UIFactory.Button(row, new Vector2(1f, 0.5f), new Vector2(-16, 0), new Vector2(170, 68),
                    "Pause", () => ConfirmPause(slotIndex));
                pause.GetComponentInChildren<Text>().fontSize = 26;
                pause.image.color = new Color(0.65f, 0.35f, 0.2f);

                slotTicks.Add(new SlotTickHandle { slotIndex = slotIndex, timerText = label, barFill = barFill });
            }

            Tick(now);
        }

        void BuildCatalog(RectTransform catalogArea)
        {
            var scroll = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scroll.transform.SetParent(catalogArea, false);
            var scrollRect = (RectTransform)scroll.transform;
            UIFactory.Stretch(scrollRect);
            var img = scroll.GetComponent<Image>();
            img.color = new Color(0.08f, 0.07f, 0.14f, 1f);
            img.raycastTarget = true;
            img.type = Image.Type.Sliced; // enable clipping
            img.fillCenter = true;

            var content = UIFactory.Rect(scrollRect, "Content", Top, Vector2.zero, new Vector2(1000, 2600));
            var sr = scroll.GetComponent<ScrollRect>();
            sr.content = content;
            sr.horizontal = false;
            sr.vertical = true;
            CatalogContent = content;

            float y = -16f;
            foreach (ResearchCategory cat in Enum.GetValues(typeof(ResearchCategory)))
            {
                var header = UIFactory.Label(content, Top, new Vector2(0, y), new Vector2(960, 48), 30);
                header.alignment = TextAnchor.MiddleLeft;
                header.text = cat.ToString().ToUpper();
                y -= 56f;

                foreach (var def in ResearchCatalog.All)
                {
                    if (def.category != cat) continue;
                    var picked = def;
                    var card = UIFactory.Button(content, Top, new Vector2(0, y), new Vector2(960, 118), "",
                        () => ShowDetail(picked));
                    card.image.color = new Color(0.18f, 0.16f, 0.30f);

                    var rec = ResearchRules.Record(meta, picked.id);
                    bool unlocked = ResearchRules.IsUnlocked(meta, picked);
                    bool prereqs = ResearchRules.PrerequisitesMet(meta, picked);
                    bool running = ResearchRules.IsRunning(meta, picked.id);
                    bool maxed = rec.level >= picked.maxLevel;

                    string status;
                    if (!unlocked) status = $"Locked · Best Lap {picked.unlockLap}";
                    else if (!prereqs) status = $"Locked · Power Lv {picked.prerequisiteLevel}";
                    else if (maxed) status = "Max";
                    else if (running) status = "Running";
                    else if (rec.freeResume)
                    {
                        int full = ResearchRules.BaseSeconds(picked, rec.level + 1);
                        int pct = full > 0 ? (int)(100.0 * rec.progressBaseSeconds / full) : 0;
                        status = $"Paused - {pct}% · Resume Free";
                    }
                    else
                    {
                        int cost = ResearchRules.NextCost(meta, picked);
                        int eff = ResearchRules.NextEffectiveSeconds(meta, picked);
                        status = meta.essence >= cost
                            ? $"{cost} essence · {ResearchRules.FormatDuration(eff)}"
                            : $"Not enough essence ({cost})";
                    }

                    var txt = card.GetComponentInChildren<Text>();
                    txt.alignment = TextAnchor.MiddleLeft;
                    txt.fontSize = 26;
                    txt.text = $"  {picked.name}  Lv {rec.level}\n  {picked.summary}  [{status}]";
                    y -= 130f;
                }
                y -= 16f;
            }

            content.sizeDelta = new Vector2(1000, Math.Abs(y) + 40f);
        }

        void ShowDetail(ResearchDef def)
        {
            CloseDetail();
            var rec = ResearchRules.Record(meta, def.id);
            bool unlocked = ResearchRules.IsUnlocked(meta, def);
            bool prereqs = ResearchRules.PrerequisitesMet(meta, def);
            bool maxed = rec.level >= def.maxLevel;
            int runningSlot = ResearchRules.FindSlotForLine(meta, def.id);

            var layer = UIFactory.Rect(parent, "ResearchDetail", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(layer);
            detailPopup = layer;

            var shade = UIFactory.Button(layer, Middle, Vector2.zero, Vector2.zero, "", CloseDetail);
            UIFactory.Stretch((RectTransform)shade.transform);
            shade.image.color = new Color(0f, 0f, 0f, 0.78f);
            shade.transition = Selectable.Transition.None;

            var panel = UIFactory.Box(layer, "Panel", Vector2.zero, new Vector2(880, 960),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;

            int cost = ResearchRules.NextCost(meta, def);
            int effSecs = ResearchRules.NextEffectiveSeconds(meta, def);
            string info = $"{def.name} ({def.category})\nCurrent: Lv {rec.level}\nEffect: {def.summary}\nApplies immediately on completion.";
            if (!maxed)
                info += $"\nNext cost: {(rec.freeResume ? 0 : cost)} essence · {ResearchRules.FormatDuration(effSecs)}";
            info += "\nPause does not refund essence; resuming that target is free.";

            var body = UIFactory.Label(panel, Top, new Vector2(0, -40), new Vector2(820, 420), 30);
            body.text = info;

            float y = -480f;
            if (runningSlot >= 0)
            {
                UIFactory.Button(panel, Top, new Vector2(0, y), new Vector2(680, 105), "Pause & Keep Progress",
                    () => ConfirmPause(runningSlot)).image.color = new Color(0.65f, 0.35f, 0.2f);
                y -= 125f;
            }
            else if (maxed)
            {
                UIFactory.Label(panel, Top, new Vector2(0, y), new Vector2(680, 90), 36).text = "MAX";
                y -= 115f;
            }
            else if (!unlocked || !prereqs)
            {
                UIFactory.Label(panel, Top, new Vector2(0, y), new Vector2(780, 90), 30).text =
                    !unlocked ? $"Unlocks at Best Lap {def.unlockLap}" : $"Requires Power lines Lv {def.prerequisiteLevel}";
                y -= 115f;
            }
            else
            {
                int unlockedSlots = ResearchRules.UnlockedSlotCount(meta);
                bool anyIdle = false;
                for (int i = 0; i < unlockedSlots; i++)
                {
                    if (!string.IsNullOrEmpty(meta.researchSlots[i].id)) continue;
                    anyIdle = true;
                    int slotIdx = i;
                    string caption = rec.freeResume ? $"Resume Free in Slot {i + 1}" : $"Start in Slot {i + 1}";
                    var btn = UIFactory.Button(panel, Top, new Vector2(0, y), new Vector2(680, 96), caption, () =>
                    {
                        long now = ResearchRules.SafeNowTicks(meta, DateTime.UtcNow.Ticks);
                        if (ResearchRules.Start(meta, slotIdx, def.id, now))
                        {
                            CloseDetail();
                            onStateChanged();
                        }
                    });
                    btn.interactable = meta.essence >= cost;
                    y -= 110f;
                }
                if (!anyIdle)
                {
                    UIFactory.Label(panel, Top, new Vector2(0, y), new Vector2(780, 80), 28).text =
                        "All slots busy — pause a project or wait.";
                    y -= 100f;
                }
            }

            UIFactory.Button(panel, Top, new Vector2(0, -830), new Vector2(540, 92), "Close", CloseDetail);
        }

        void ConfirmPause(int slotIndex)
        {
            var slot = meta.researchSlots[slotIndex];
            if (string.IsNullOrEmpty(slot.id)) return;
            var def = ResearchCatalog.Find(slot.id);
            var rec = ResearchRules.Record(meta, slot.id);
            int full = ResearchRules.BaseSeconds(def, rec.level + 1);
            int pct = full > 0 ? (int)(100.0 * rec.progressBaseSeconds / full) : 0;

            var panel = UIFactory.Box(parent, "PauseConfirm", Vector2.zero, new Vector2(820, 560),
                new Color(0.15f, 0.12f, 0.25f)).rectTransform;
            UIFactory.Label(panel, Top, new Vector2(0, -35), new Vector2(760, 290), 30).text =
                $"Pause {def.name} Lv.{rec.level + 1}?\nEssence is not refunded, but ~{pct}% progress is kept and resuming this level will be free.";

            UIFactory.Button(panel, Top, new Vector2(0, -345), new Vector2(560, 90), "Pause", () =>
            {
                long now = ResearchRules.SafeNowTicks(meta, DateTime.UtcNow.Ticks);
                ResearchRules.Pause(meta, slotIndex, now);
                UnityEngine.Object.Destroy(panel.gameObject);
                CloseDetail();
                onStateChanged();
            }).image.color = new Color(0.65f, 0.25f, 0.2f);

            UIFactory.Button(panel, Top, new Vector2(0, -450), new Vector2(560, 86), "Cancel",
                () => UnityEngine.Object.Destroy(panel.gameObject));
        }

        void MaybeShowCoachMark(Transform header)
        {
            if (meta.researchCoachShown) return;
            meta.researchCoachShown = true;
            var box = UIFactory.Box(header, "CoachMark", Top, new Vector2(0, -(LastSlotBottom() + CoachGap)),
                new Vector2(960, CoachHeight), new Color(0.22f, 0.48f, 0.28f, 0.96f)).rectTransform;
            coachMark = box;
            var btn = box.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(() => { if (coachMark != null) UnityEngine.Object.Destroy(coachMark.gameObject); });
            UIFactory.Label(box, Middle, Vector2.zero, new Vector2(920, 96), 26).text =
                "Spend essence, wait real time, keep the bonus forever. Vitality Lv 1 costs 10 essence and takes 5m. (Tap to dismiss)";
        }

        void CloseDetail()
        {
            if (detailPopup != null) UnityEngine.Object.Destroy(detailPopup.gameObject);
            detailPopup = null;
        }

        public void Tick(long nowUtcTicks)
        {
            bool anyCompleted = false;
            for (int i = 0; i < slotTicks.Count; i++)
            {
                var h = slotTicks[i];
                var slot = meta.researchSlots[h.slotIndex];
                if (string.IsNullOrEmpty(slot.id)) continue;

                long remTicks = slot.endUtcTicks - nowUtcTicks;
                if (remTicks <= 0)
                {
                    anyCompleted = true;
                    continue;
                }

                long totalTicks = Math.Max(1L, slot.endUtcTicks - slot.startUtcTicks);
                float frac = Mathf.Clamp01(1f - (float)remTicks / totalTicks);
                h.barFill.rectTransform.anchorMax = new Vector2(frac, 1f);
                var def = ResearchCatalog.Find(slot.id);
                var rec = ResearchRules.Record(meta, slot.id);
                int remSecs = (int)Math.Ceiling(remTicks / (double)TimeSpan.TicksPerSecond);
                h.timerText.text = $"{def.name} Lv {rec.level + 1} · {ResearchRules.FormatDuration(remSecs)} left";
            }

            if (anyCompleted) onStateChanged();
        }
    }
}
