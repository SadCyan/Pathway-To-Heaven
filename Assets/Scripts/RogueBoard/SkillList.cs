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

            int count = run.skills.Count;
            if (count == 0) return;

            int columns = count <= 9 ? 3 : 4;
            int rows = (count + columns - 1) / columns;
            float row = Mathf.Min(RowHeight, Height / rows);
            float width = Width / columns;

            for (int i = 0; i < count; i++)
            {
                var owned = run.skills[i];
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
            int level = Skills.Level(run, id);

            var layer = UIFactory.Box(root, "Tooltip", Vector2.zero, Vector2.zero, Color.clear).rectTransform;
            layer.anchorMin = Vector2.zero;
            layer.anchorMax = Vector2.one;
            // Reaches past the safe area, so a tap at the very edge of the screen counts too.
            layer.offsetMin = new Vector2(-200, -200);
            layer.offsetMax = new Vector2(200, 200);
            var dismiss = layer.gameObject.AddComponent<Button>();
            dismiss.transition = Selectable.Transition.None;
            dismiss.onClick.AddListener(() => onClose());

            var panel = UIFactory.Box(layer, "Panel", Vector2.zero, new Vector2(760, 320),
                new Color(0.16f, 0.13f, 0.3f, 0.98f));
            var outline = panel.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.9f, 0.4f);
            outline.effectDistance = new Vector2(3, -3);
            // Catches taps on the box itself, so only taps elsewhere close it.
            panel.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;

            string rank = skill.MaxLevel > 1 ? $"Rank {level} of {skill.MaxLevel}" : "Single rank";
            if (skill.modifies != null) rank += $"  -  modifies {skill.modifies}";

            UIFactory.Label(panel.transform, Middle, new Vector2(0, 100), new Vector2(720, 70), 44).text = skill.name;
            var sub = UIFactory.Label(panel.transform, Middle, new Vector2(0, 45), new Vector2(720, 40), 28);
            sub.text = rank;
            sub.color = new Color(0.75f, 0.72f, 0.9f);
            UIFactory.Label(panel.transform, Middle, new Vector2(0, -65), new Vector2(690, 160), 34).text =
                skill.Describe(level, HeroPower.SkillProc(run));
            return layer;
        }
    }
}
