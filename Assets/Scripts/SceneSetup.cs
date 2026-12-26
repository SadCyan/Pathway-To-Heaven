using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Sets up the default scene with all required managers and UI.
/// Attach to an empty GameObject in your scene to get started.
/// </summary>
public class SceneSetup : MonoBehaviour
{
    [Header("Setup Options")]
    public bool setupGameManager = true;
    public bool setupCanvas = true;

    private void Start()
    {
        if (setupGameManager)
        {
            SetupGameManager();
        }

        if (setupCanvas)
        {
            // Delay canvas setup to ensure TMP is loaded
            Invoke(nameof(SetupCanvas), 0.1f);
        }
    }

    private void SetupGameManager()
    {
        if (GameManager.Instance != null)
        {
            Debug.Log("GameManager already exists. Skipping setup.");
            return;
        }

        GameObject manager = new GameObject("GameManager");
        manager.AddComponent<GameManager>();
        Debug.Log("GameManager created and initialized.");
    }

    private void SetupCanvas()
    {
        // Check if canvas already exists
        if (FindObjectOfType<Canvas>())
        {
            Debug.Log("Canvas already exists. Skipping UI setup.");
            return;
        }

        Debug.Log("Setting up UI Canvas...");

        // Create Canvas
        GameObject canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        // Create GameUI controller
        var gameUI = canvasGo.AddComponent<GameUI>();

        // Get TMP default style for consistent fonts
        TMP_FontAsset defaultFont = Resources.GetBuiltinResource<TMP_FontAsset>("TMP Resources/ LiberationSans SDF.asset");
        if (defaultFont == null)
        {
            defaultFont = TMP_Settings.defaultFontAsset;
        }

        // Top bar: Wave, Kills, Gold
        GameObject topBar = CreatePanel(canvasGo, "TopBar");
        SetupRectTransform(topBar, 0, 1, 0, 1, Screen.width, 60);
        topBar.GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);

        // Wave text (left)
        gameUI.waveText = CreateTMPText(topBar, "WaveText", "Wave 0", defaultFont);
        SetupRectTransform(gameUI.waveText.gameObject, 0, 1, 0, 1, 150, 60);
        gameUI.waveText.transform.SetParent(topBar.transform);
        gameUI.waveText.alignment = TextAlignmentOptions.Left;
        gameUI.waveText.fontSize = 24;
        gameUI.waveText.color = Color.white;

        // Kills text (center-left)
        gameUI.killsText = CreateTMPText(topBar, "KillsText", "⚔️ 0", defaultFont);
        gameUI.killsText.transform.SetParent(topBar.transform);
        SetupRectTransform(gameUI.killsText.gameObject, 0, 1, 0, 1, 100, 60);
        gameUI.killsText.rectTransform.anchoredPosition = new Vector2(160, 0);
        gameUI.killsText.alignment = TextAlignmentOptions.Left;
        gameUI.killsText.fontSize = 20;
        gameUI.killsText.color = Color.white;

        // Gold text (right)
        gameUI.goldText = CreateTMPText(topBar, "GoldText", "💰 50", defaultFont);
        gameUI.goldText.transform.SetParent(topBar.transform);
        SetupRectTransform(gameUI.goldText.gameObject, 1, 1, 0, 1, 100, 60);
        gameUI.goldText.rectTransform.anchorMin = new Vector2(1, 1);
        gameUI.goldText.rectTransform.anchorMax = new Vector2(1, 1);
        gameUI.goldText.rectTransform.pivot = new Vector2(1, 0.5f);
        gameUI.goldText.alignment = TextAlignmentOptions.Right;
        gameUI.goldText.fontSize = 24;
        gameUI.goldText.color = Color.yellow;

        // Round text (center)
        gameUI.roundText = CreateTMPText(canvasGo, "RoundText", "Round 1", defaultFont);
        SetupRectTransform(gameUI.roundText.gameObject, 0.5f, 0.9f, 0.5f, 0.9f, 200, 40);
        gameUI.roundText.alignment = TextAlignmentOptions.Center;
        gameUI.roundText.fontSize = 20;
        gameUI.roundText.color = Color.yellow;

        // Combat log (bottom)
        GameObject logPanel = CreatePanel(canvasGo, "CombatLogPanel");
        SetupRectTransform(logPanel, 0, 0, 0, 0, Screen.width, 180);
        logPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.85f);

        gameUI.combatLogText = CreateTMPText(logPanel, "CombatLog", "Waiting for combat...", defaultFont);
        SetupRectTransform(gameUI.combatLogText.gameObject, 0, 0, 1, 1, -10, -10);
        gameUI.combatLogText.alignment = TextAlignmentOptions.TopLeft;
        gameUI.combatLogText.fontSize = 14;
        gameUI.combatLogText.color = new Color(0.7f, 0.7f, 0.7f);
        gameUI.combatLogText.enableWordWrapping = true;

        // Restart button (bottom right)
        GameObject restartBtn = CreatePanel(canvasGo, "RestartButton");
        SetupRectTransform(restartBtn, 1, 0, 1, 0, 140, 40);
        restartBtn.rectTransform.anchorMin = new Vector2(1, 0);
        restartBtn.rectTransform.anchorMax = new Vector2(1, 0);
        restartBtn.rectTransform.pivot = new Vector2(1, 1);
        restartBtn.rectTransform.anchoredPosition = new Vector2(-10, -10);
        restartBtn.GetComponent<Image>().color = new Color(0.3f, 0.1f, 0.1f);
        var btn = restartBtn.AddComponent<Button>();
        btn.targetGraphic = restartBtn.GetComponent<Image>();

        var btnText = CreateTMPText(restartBtn, "RestartBtnText", "Restart", defaultFont);
        SetupRectTransform(btnText.gameObject, 0, 0, 1, 1, -5, -5);
        btnText.alignment = TextAlignmentOptions.Center;
        btnText.fontSize = 18;
        btnText.color = Color.white;

        gameUI.restartButton = btn;

        Debug.Log("UI Canvas setup complete.");
    }

    private GameObject CreatePanel(GameObject parent, string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform);
        go.AddComponent<RectTransform>();
        go.AddComponent<Image>().color = Color.black;
        return go;
    }

    private TextMeshProUGUI CreateTMPText(GameObject parent, string name, string text, TMP_FontAsset font)
    {
        GameObject go = new GameObject(name);
        var rt = go.AddComponent<RectTransform>();
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.font = font;
        return tmp;
    }

    private void SetupRectTransform(GameObject go, float minX, float minY, float maxX, float maxY, float width, float height)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(width, height);
    }
}
