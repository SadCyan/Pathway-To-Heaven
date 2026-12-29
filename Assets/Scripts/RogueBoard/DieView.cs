using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // A die drawn from UI squares, so it needs no art yet.
    public class DieView
    {
        // Which cells of a 3x3 grid (numbered 0-8, left to right, top to bottom) show a dot.
        static readonly int[][] Faces =
        {
            new[] { 4 },
            new[] { 2, 6 },
            new[] { 2, 4, 6 },
            new[] { 0, 2, 6, 8 },
            new[] { 0, 2, 4, 6, 8 },
            new[] { 0, 2, 3, 5, 6, 8 }
        };

        public readonly RectTransform rect;
        readonly Image[] dots = new Image[9];

        public DieView(Transform parent, string name, Vector2 position)
        {
            rect = UIFactory.Box(parent, name, position, new Vector2(140, 140), Color.white).rectTransform;
            for (int i = 0; i < 9; i++)
            {
                var offset = new Vector2((i % 3 - 1) * 40, (1 - i / 3) * 40);
                dots[i] = UIFactory.Box(rect, "Dot" + i, offset, new Vector2(26, 26), Color.black);
            }
        }

        public void Show(int value)
        {
            foreach (var dot in dots) dot.enabled = false;
            foreach (int cell in Faces[value - 1]) dots[cell].enabled = true;
        }
    }
}
