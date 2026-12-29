using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // "BOSS INCOMING" pulsing over the landscape while a boss is close.
    public class BossWarning
    {
        readonly Text text;
        float visibility;   // eases between hidden (0) and shown (1)

        public bool Show;

        public BossWarning(RectTransform frame)
        {
            text = UIFactory.Label(frame, new Vector2(0.5f, 1f), new Vector2(0, -12), new Vector2(900, 90), 64,
                "BossWarning");
            text.text = "BOSS INCOMING";
            text.fontStyle = FontStyle.Bold;
            text.color = new Color(1f, 0.08f, 0.08f);
            var outline = UIFactory.Ensure<Outline>(text);
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(3, -3);
            text.canvasRenderer.SetAlpha(0f);
        }

        public void Tick(float deltaTime)
        {
            visibility = Mathf.MoveTowards(visibility, Show ? 1f : 0f, deltaTime * 2.5f);
            float pulse = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 3f);   // about one fade every 2s
            text.canvasRenderer.SetAlpha(visibility * pulse);
        }
    }
}
