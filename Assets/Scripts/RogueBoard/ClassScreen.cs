using System;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // A scrolling list of classes. Tap one to make it the active class.
    public static class ClassScreen
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);

        // Returns the list so the caller can remember how far it was scrolled.
        public static RectTransform Build(RectTransform parent, SaveData save, Action onChanged)
        {
            var meta = save.meta;
            var active = Classes.OrDefault(meta.activeClass);

            UIFactory.Label(parent, Top, new Vector2(0, -40), new Vector2(1000, 90), 48).text = "CLASSES";
            UIFactory.Label(parent, Top, new Vector2(0, -130), new Vector2(1000, 90), 32).text =
                save.run.active ? "A change applies from your next run." : "Choose your active class.";

            var content = ItemViews.ScrollGrid(parent, 240, 170, 1);
            content.GetComponent<GridLayoutGroup>().cellSize = new Vector2(900, 220);

            foreach (var entry in Classes.All)
            {
                string id = entry.id;
                bool selected = entry == active;
                string caption = $"{entry.name} - {entry.affinity}{(selected ? "  [ACTIVE]" : "")}\n{entry.description}";
                var color = selected ? new Color(0.25f, 0.6f, 0.35f) : new Color(0.25f, 0.23f, 0.35f);
                ItemViews.Card(content, Vector2.zero, new Vector2(900, 220), caption, color, false, () =>
                {
                    meta.activeClass = id;
                    onChanged();
                });
            }
            return content;
        }
    }
}
