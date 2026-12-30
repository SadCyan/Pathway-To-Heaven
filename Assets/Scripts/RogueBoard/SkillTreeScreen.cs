using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // Read-only, data-driven view of class skills and their current unlock state.
    public static class SkillTreeScreen
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        public static RectTransform Show(RectTransform parent, RunData run, Action onClose)
        {
            var layer = UIFactory.Box(parent, "SkillTreeLayer", Vector2.zero, Vector2.zero,
                new Color(0, 0, 0, 0.82f)).rectTransform;
            UIFactory.Stretch(layer);
            var panel = UIFactory.Box(layer, "SkillTreePanel", Middle, Vector2.zero, new Vector2(940, 1500),
                new Color(0.12f, 0.1f, 0.22f)).rectTransform;
            UIFactory.Label(panel, Top, new Vector2(0, -22), new Vector2(720, 70), 44).text = "SKILL TREE";
            UIFactory.Button(panel, Top, new Vector2(390, -25), new Vector2(100, 76), "Close", () =>
            {
                if (layer != null) UnityEngine.Object.Destroy(layer.gameObject);
                onClose?.Invoke();
            });

            var viewport = UIFactory.Rect(panel, "SkillTreeViewport", Middle, new Vector2(0, -35),
                new Vector2(880, 1300));
            viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.22f);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = UIFactory.Rect(viewport, "SkillTreeContent", Top, Vector2.zero, new Vector2(850, 100));
            content.anchorMin = new Vector2(0.5f, 1f);
            content.anchorMax = new Vector2(0.5f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.spacing = 8;
            layout.padding = new RectOffset(8, 8, 12, 12);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            string classId = Classes.OrDefault(run.classId).id;
            int maxTier = 1;
            foreach (var skill in Skills.All)
                if (skill.classId == classId && !Skills.IsModifier(skill)) maxTier = Mathf.Max(maxTier, skill.tier);

            for (int tier = 1; tier <= maxTier; tier++)
            {
                var header = UIFactory.Label(content, Top, Vector2.zero, new Vector2(820, 55), 34);
                header.text = $"TIER {tier}";
                header.alignment = TextAnchor.MiddleLeft;
                header.color = new Color(1f, 0.85f, 0.4f);
                var tierLayout = header.gameObject.AddComponent<LayoutElement>();
                tierLayout.preferredHeight = 55;

                foreach (var skill in Skills.All)
                {
                    if (skill.classId != classId || Skills.IsModifier(skill) || skill.tier != tier) continue;
                    AddEntry(content, run, skill, false);
                    foreach (var modifier in Skills.ModifiersFor(skill.id))
                        AddEntry(content, run, modifier, true);
                }
            }
            return layer;
        }

        static void AddEntry(RectTransform parent, RunData run, SkillDef skill, bool modifier)
        {
            int level = Skills.Level(run, skill.id);
            bool available = level > 0 || Skills.CanLearn(run, skill);
            string status = level > 0 ? $"OWNED · Rank {level}/{skill.MaxLevel}"
                : available ? "AVAILABLE" : "[LOCKED]";
            string description = skill.Describe(Mathf.Max(1, level), HeroPower.SkillProc(run));
            string prefix = modifier ? "↳ Upgrade · " : "";
            string reason = level == 0 && !available ? "\\n" + Skills.LockReason(run, skill.id) : "";
            var row = UIFactory.Box(parent, "SkillEntry_" + skill.id, Middle, new Vector2(0, 0),
                new Vector2(820, modifier ? 140 : 150),
                available ? new Color(0.22f, 0.2f, 0.34f) : new Color(0.12f, 0.12f, 0.17f, 0.9f));
            var rowLayout = row.gameObject.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = modifier ? 140 : 150;
            rowLayout.minHeight = rowLayout.preferredHeight;
            var name = UIFactory.Label(row.transform, Top, new Vector2(0, -6), new Vector2(780, 36), 25);
            name.text = prefix + skill.name + (modifier ? "" : $" · Tier {skill.tier}");
            name.alignment = TextAnchor.MiddleLeft;
            name.color = available ? Color.white : new Color(0.55f, 0.55f, 0.6f);
            var detail = UIFactory.Label(row.transform, Top, new Vector2(0, -42), new Vector2(780, 48), 20);
            detail.text = status + reason;
            detail.alignment = TextAnchor.MiddleLeft;
            detail.horizontalOverflow = HorizontalWrapMode.Wrap;
            detail.resizeTextForBestFit = true;
            detail.resizeTextMinSize = 14;
            detail.resizeTextMaxSize = 20;
            detail.color = level > 0 ? new Color(0.45f, 0.9f, 0.55f)
                : available ? new Color(0.6f, 0.8f, 1f) : new Color(0.8f, 0.65f, 0.65f);
            var desc = UIFactory.Label(row.transform, Top, new Vector2(0, -100), new Vector2(780, 42), 18);
            desc.text = description;
            desc.alignment = TextAnchor.MiddleLeft;
            desc.color = available ? new Color(0.8f, 0.8f, 0.86f) : new Color(0.45f, 0.45f, 0.5f);
            desc.resizeTextForBestFit = true;
            desc.resizeTextMinSize = 14;
            desc.resizeTextMaxSize = 18;
        }
    }
}
