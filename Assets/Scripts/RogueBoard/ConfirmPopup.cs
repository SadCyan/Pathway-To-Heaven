using System;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // "Are you sure?" over a dimmed screen. Tapping outside the box is the same as Cancel.
    public static class ConfirmPopup
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        public static readonly Color Warning = new Color(0.62f, 0.17f, 0.14f);   // destructive actions

        public static RectTransform Show(RectTransform parent, string title, string body, string confirm,
            Action onConfirm, Action onCancel)
        {
            var layer = UIFactory.Rect(parent, "Confirm", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(layer);
            Shade(layer, 0.75f, onCancel);

            var panel = UIFactory.Box(layer, "Panel", Vector2.zero, new Vector2(900, 540),
                new Color(0.13f, 0.11f, 0.24f)).rectTransform;
            UIFactory.Label(panel, Top, new Vector2(0, -30), new Vector2(840, 80), 48).text = title;
            UIFactory.Label(panel, Top, new Vector2(0, -130), new Vector2(800, 220), 36).text = body;

            UIFactory.Button(panel, Bottom, new Vector2(-215, 40), new Vector2(390, 130), "Cancel", () => onCancel());
            UIFactory.Button(panel, Bottom, new Vector2(215, 40), new Vector2(390, 130), confirm, () => onConfirm())
                .image.color = Warning;
            return layer;
        }

        // A full-screen layer behind a panel that takes every tap, past the safe area too.
        public static void Shade(RectTransform layer, float alpha, Action onTap)
        {
            var shade = UIFactory.Button(layer, Middle, Vector2.zero, Vector2.zero, "", () => onTap(), "Shade");
            var rect = (RectTransform)shade.transform;
            UIFactory.Stretch(rect);
            rect.offsetMin = new Vector2(-200, -200);
            rect.offsetMax = new Vector2(200, 200);
            shade.image.color = new Color(0f, 0f, 0f, alpha);
            shade.transition = Selectable.Transition.None;
        }
    }
}
