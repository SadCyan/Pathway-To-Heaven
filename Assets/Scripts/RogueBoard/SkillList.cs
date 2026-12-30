using System;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // The learned skills along the bottom of the board. Tap one to read what it does.
    public static class SkillList
    {
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Vector2 Bottom = new Vector2(0.5f, 0f);

        const float Width = 810f, Height = 170f, RowHeight = 42f;

        // Rebuilds the chips inside area. Rows stack upward and squeeze as the list grows.
        public static void Fill(RectTransform area, RunData run, Action<string> onTap)
        {
            foreach (Transform child in area) UnityEngine.Object.Destroy(child.gameObject);

            var ownedBase = new System.Collections.Generic.List<SkillLevel>();
            foreach (var ownedSkill in run.skills)
            {
                var definition = Skills.Find(ownedSkill.id);
                if (definition != null && !Skills.IsModifier(definition)) ownedBase.Add(ownedSkill);
            }
            int count = ownedBase.Count;
            if (count == 0) return;

            int columns = count <= 9 ? 3 : 4;
            int rows = (count + columns - 1) / columns;
            float row = Mathf.Min(RowHeight, Height / rows);
            float width = Width / columns;

            for (int i = 0; i < count; i++)
            {
                var owned = ownedBase[i];
                var skill = Skills.Find(owned.id);
                if (skill == null) continue;

                string id = owned.id;
                var position = new Vector2((i % columns - (columns - 1) / 2f) * width,
                    (rows - 1 - i / columns) * row);
                var chip = UIFactory.Button(area, Bottom, position, new Vector2(width - 8, row - 4),
                    $"{skill.name} {owned.level}", () => onTap(id));
                chip.image.color = new Color(0.27f, 0.22f, 0.45f);

                var label = chip.GetComponentInChildren<Text>();
                label.resizeTextForBestFit = true;
                label.resizeTextMinSize = 10;
                label.resizeTextMaxSize = 24;
            }
        }

        // A box describing one skill, over a clear layer that closes it when tapped.
        public static RectTransform Tooltip(RectTransform root, RunData run, string id, Action onClose)
        {
            var skill = Skills.Find(id);
            if (skill == null) return null;
            int level = Skills.Level(run, id);
            float safeHeight = Mathf.Max(420f, root.rect.height * 0.85f);
            var layer = UIFactory.Box(root, "Tooltip", Vector2.zero, Vector2.zero, Color.clear).rectTransform;
            layer.anchorMin = Vector2.zero;
            layer.anchorMax = Vector2.one;
            layer.offsetMin = new Vector2(-200, -200);
            layer.offsetMax = new Vector2(200, 200);
            var dismiss = layer.gameObject.AddComponent<Button>();
            dismiss.transition = Selectable.Transition.None;
            dismiss.onClick.AddListener(() => onClose());

            string rank = skill.MaxLevel > 1 ? $"Rank {level} of {skill.MaxLevel}" : "Single rank";
            if (skill.modifies != null) rank += $"  -  modifies {skill.modifies}";
            string body = skill.Describe(level, HeroPower.SkillProc(run));
            if (!Skills.IsModifier(skill))
            {
                var upgrades = Skills.ModifiersFor(skill.id);
                bool hasOwned = false;
                foreach (var modifier in upgrades) if (Skills.Level(run, modifier.id) > 0) hasOwned = true;
                if (hasOwned)
                {
                    body += "\\n\\n────────────\\nUpgrades:";
                    foreach (var modifier in upgrades)
                    {
                        int modifierLevel = Skills.Level(run, modifier.id);
                        if (modifierLevel <= 0) continue;
                        string modifierRank = $"Rank {modifierLevel} of {modifier.MaxLevel}";
                        body += $"\\n• {modifier.name} — {modifierRank}\\n  {modifier.Describe(modifierLevel, HeroPower.SkillProc(run))}";
                    }
                }
            }

            float panelHeight = Mathf.Min(safeHeight, 760f);
            var panel = UIFactory.Box(layer, "Panel", Vector2.zero, new Vector2(760, panelHeight),
                new Color(0.16f, 0.13f, 0.3f, 0.98f));
            var outline = panel.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.9f, 0.4f);
            outline.effectDistance = new Vector2(3, -3);
            panel.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            UIFactory.Label(panel.transform, new Vector2(0.5f, 1f), new Vector2(0, -45), new Vector2(700, 65), 42).text = skill.name;
            var sub = UIFactory.Label(panel.transform, new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(700, 42), 25);
            sub.text = rank;
            sub.color = new Color(0.75f, 0.72f, 0.9f);

            var viewport = UIFactory.Rect(panel.transform, "TooltipViewport", Middle, new Vector2(0, -65),
                new Vector2(700, Mathf.Max(180, panelHeight - 190)));
            viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = UIFactory.Rect(viewport, "TooltipContent", new Vector2(0.5f, 1f), Vector2.zero, new Vector2(680, 200));
            content.anchorMin = new Vector2(0.5f, 1f);
            content.anchorMax = new Vector2(0.5f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            var text = UIFactory.Label(content, Middle, Vector2.zero, new Vector2(670, 200), 29);
            text.alignment = TextAnchor.UpperLeft;
            text.text = body;
            text.supportRichText = true;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            var textFitter = text.gameObject.AddComponent<ContentSizeFitter>();
            textFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
                        return layer;
        }
    }
}
