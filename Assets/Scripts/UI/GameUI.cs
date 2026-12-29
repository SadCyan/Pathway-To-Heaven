using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main game UI controller for the board game roguelike.
/// Displays player stats, current space info, combat log, and controls.
/// Uses scene-based UI elements when available, falls back to runtime creation if missing.
/// </summary>
public class GameUI : MonoBehaviour
{
    public static GameUI Instance { get; private set; }

    private Text goldText;
    private Text hpText;
    private Text spaceInfoText;
    private Text combatLogText;
    private Text messageText;
    private Text phaseText;
    private Button restartButton;
    private GameObject messagePanel;

    private List<string> combatLogLines = new List<string>();
    private const int maxLogLines = 40;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        FindSceneElements();
    }

    private void Start()
    {
        // PlayerCharacter may not be initialized yet; GameManager will sync UI later
        if (PlayerCharacter.Instance != null)
        {
            UpdateGold(PlayerCharacter.Instance.gold);
        }
    }

    private void FindSceneElements()
    {
        Debug.Log("[GameUI] Looking for GameUICanvas...");
        
        // Try to find the GameUICanvas in the scene (or use our own GameObject)
        GameObject uiCanvas = this.gameObject.name == "GameUICanvas" ? this.gameObject : GameObject.Find("GameUICanvas");
        if (uiCanvas == null)
        {
            Debug.LogWarning("[GameUI] GameUICanvas not found in scene. Creating UI at runtime.");
            CreateUI();
            return;
        }

        Debug.Log("[GameUI] GameUICanvas found");
        RectTransform root = uiCanvas.GetComponent<RectTransform>();
        if (root == null) root = uiCanvas.transform as RectTransform;

        // Top bar elements
        GameObject topBar = uiCanvas.transform.Find("TopBar")?.gameObject;
        if (topBar != null)
        {
            Debug.Log("[GameUI] TopBar found");
            goldText = topBar.transform.Find("GoldText")?.GetComponent<Text>();
            hpText = topBar.transform.Find("HpText")?.GetComponent<Text>();
            spaceInfoText = topBar.transform.Find("SpaceInfoText")?.GetComponent<Text>();
        }
        else
        {
            Debug.LogWarning("[GameUI] TopBar not found");
        }

        // Combat log - CombatLogText is a child of CombatLog
        GameObject logObj = uiCanvas.transform.Find("CombatLog")?.gameObject;
        if (logObj != null)
        {
            combatLogText = logObj.transform.Find("CombatLogText")?.GetComponent<Text>();
        }

        // Phase text - PhaseText has Text component directly
        phaseText = uiCanvas.transform.Find("PhaseText")?.GetComponent<Text>();

        // Message text - MessageText is nested: MessageText(parent/Image) -> MessageText(child/Text)
        GameObject msgObj = uiCanvas.transform.Find("MessageText")?.gameObject;
        if (msgObj != null)
        {
            messageText = msgObj.transform.Find("MessageText")?.GetComponent<Text>();
            if (messageText != null)
            {
                messagePanel = msgObj; // Store parent for setactive
            }
        }

        // Restart button
        GameObject btnObj = uiCanvas.transform.Find("RestartButton")?.gameObject;
        if (btnObj != null)
        {
            restartButton = btnObj.GetComponent<Button>();
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(() => GameManager.Instance?.RestartGame());
            }
        }

        // Log missing elements
        if (goldText == null) Debug.LogError("[GameUI] GoldText not found!");
        else Debug.Log("[GameUI] GoldText found");
        if (hpText == null) Debug.LogError("[GameUI] HpText not found!");
        else Debug.Log("[GameUI] HpText found");
        if (spaceInfoText == null) Debug.LogError("[GameUI] SpaceText not found!");
        else Debug.Log("[GameUI] SpaceInfoText found");
        if (combatLogText == null) Debug.LogError("[GameUI] CombatLog LogText not found!");
        else Debug.Log("[GameUI] CombatLogText found");
        if (phaseText == null) Debug.LogError("[GameUI] PhaseText not found!");
        else Debug.Log("[GameUI] PhaseText found");
        if (messageText == null) Debug.LogError("[GameUI] MessagePanel MessageText not found!");
        else Debug.Log("[GameUI] MessageText found");
    }

    private void CreateUI()
    {
        GameObject canvasObj = new GameObject("GameUICanvas");
        RectTransform rect = canvasObj.AddComponent<RectTransform>();
        // Make canvas a root object (new GameObject is already root)

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;

        CreateTopBar(rect);
        CreateCombatLog(rect);
        CreatePhaseText(rect);
        CreateMessagePanel(rect);
        CreateRestartButton(rect);
    }

    private void CreateTopBar(RectTransform parent)
    {
        GameObject topBar = new GameObject("TopBar");
        topBar.transform.SetParent(parent);
        RectTransform barRect = topBar.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0, 1);
        barRect.anchorMax = new Vector2(1, 1);
        barRect.anchoredPosition = new Vector2(0, -15f);
        barRect.sizeDelta = new Vector2(0, 35f);

        Image bg = topBar.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

        // Gold text (left)
        GameObject goldObj = new GameObject("GoldText");
        goldObj.transform.SetParent(topBar.transform);
        RectTransform goldRect = goldObj.AddComponent<RectTransform>();
        goldRect.anchorMin = new Vector2(0, 0.5f);
        goldRect.anchorMax = new Vector2(0, 0.5f);
        goldRect.anchoredPosition = new Vector2(15f, 0);
        goldRect.sizeDelta = new Vector2(120f, 30f);

        goldText = goldObj.AddComponent<Text>();
        goldText.text = "Gold: 100";
        goldText.fontSize = 16;
        goldText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        goldText.alignment = TextAnchor.MiddleLeft;
        goldText.color = new Color(1f, 0.9f, 0.3f);

        // HP text (center)
        GameObject hpObj = new GameObject("HpText");
        hpObj.transform.SetParent(topBar.transform);
        RectTransform hpRect = hpObj.AddComponent<RectTransform>();
        hpRect.anchorMin = new Vector2(0.5f, 0.5f);
        hpRect.anchorMax = new Vector2(0.5f, 0.5f);
        hpRect.anchoredPosition = new Vector2(0, 0);
        hpRect.sizeDelta = new Vector2(200f, 30f);

        hpText = hpObj.AddComponent<Text>();
        hpText.text = "HP: 150/150";
        hpText.fontSize = 16;
        hpText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        hpText.alignment = TextAnchor.MiddleCenter;
        hpText.color = new Color(0.5f, 1f, 0.5f);

        // Space info (right)
        GameObject spaceObj = new GameObject("SpaceText");
        spaceObj.transform.SetParent(topBar.transform);
        RectTransform spaceRect = spaceObj.AddComponent<RectTransform>();
        spaceRect.anchorMin = new Vector2(1, 0.5f);
        spaceRect.anchorMax = new Vector2(1, 0.5f);
        spaceRect.anchoredPosition = new Vector2(-15f, 0);
        spaceRect.sizeDelta = new Vector2(150f, 30f);

        spaceInfoText = spaceObj.AddComponent<Text>();
        spaceInfoText.text = "Space: Start";
        spaceInfoText.fontSize = 14;
        spaceInfoText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        spaceInfoText.alignment = TextAnchor.MiddleRight;
        spaceInfoText.color = Color.white;
    }

    private void CreateCombatLog(RectTransform parent)
    {
        GameObject logObj = new GameObject("CombatLog");
        logObj.transform.SetParent(parent);
        RectTransform logRect = logObj.AddComponent<RectTransform>();
        logRect.anchorMin = new Vector2(0, 0);
        logRect.anchorMax = new Vector2(0.4f, 0.35f);
        logRect.anchoredPosition = new Vector2(0, 0);
        logRect.sizeDelta = new Vector2(-30f, -30f);

        Image bg = logObj.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.05f, 0.1f, 0.85f);

        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(logObj.transform);
        RectTransform borderRect = borderObj.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.anchoredPosition = Vector2.zero;
        borderRect.sizeDelta = Vector2.zero;
        Image borderImg = borderObj.AddComponent<Image>();
        borderImg.color = new Color(0.3f, 0.3f, 0.5f, 1f);

        GameObject textObj = new GameObject("LogText");
        textObj.transform.SetParent(logObj.transform);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.anchoredPosition = Vector2.zero;
        textRect.sizeDelta = new Vector2(-10f, -10f);

        combatLogText = textObj.AddComponent<Text>();
        combatLogText.text = "Welcome to the board!";
        combatLogText.fontSize = 11;
        combatLogText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        combatLogText.alignment = TextAnchor.UpperLeft;
        combatLogText.color = new Color(0.8f, 0.8f, 0.9f);
        combatLogText.lineSpacing = 1.2f;
    }

    private void CreatePhaseText(RectTransform parent)
    {
        GameObject phaseObj = new GameObject("PhaseText");
        phaseObj.transform.SetParent(parent);
        RectTransform phaseRect = phaseObj.AddComponent<RectTransform>();
        phaseRect.anchorMin = new Vector2(0.5f, 0.5f);
        phaseRect.anchorMax = new Vector2(0.5f, 0.5f);
        phaseRect.anchoredPosition = new Vector2(0, -100f);
        phaseRect.sizeDelta = new Vector2(250f, 40f);

        phaseText = phaseObj.AddComponent<Text>();
        phaseText.text = "";
        phaseText.fontSize = 18;
        phaseText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        phaseText.alignment = TextAnchor.MiddleCenter;
        phaseText.color = new Color(0.5f, 0.8f, 1f);
    }

    private void CreateMessagePanel(RectTransform parent)
    {
        GameObject msgObj = new GameObject("MessagePanel");
        msgObj.transform.SetParent(parent);
        RectTransform msgRect = msgObj.AddComponent<RectTransform>();
        msgRect.anchorMin = new Vector2(0.5f, 0.5f);
        msgRect.anchorMax = new Vector2(0.5f, 0.5f);
        msgRect.anchoredPosition = new Vector2(0, 0);
        msgRect.sizeDelta = new Vector2(400f, 200f);

        Image bg = msgObj.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.1f, 0.2f, 0.95f);

        GameObject textObj = new GameObject("MessageText");
        textObj.transform.SetParent(msgObj.transform);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.1f, 0.1f);
        textRect.anchorMax = new Vector2(0.9f, 0.9f);
        textRect.anchoredPosition = Vector2.zero;
        textRect.sizeDelta = Vector2.zero;

        messageText = textObj.AddComponent<Text>();
        messageText.text = "";
        messageText.fontSize = 16;
        messageText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        messageText.alignment = TextAnchor.MiddleCenter;
        messageText.color = Color.white;
        messageText.lineSpacing = 1.3f;

        msgObj.SetActive(false);
        messagePanel = msgObj;
    }

    private void CreateRestartButton(RectTransform parent)
    {
        GameObject btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(parent);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(1, 0);
        btnRect.anchorMax = new Vector2(1, 0);
        btnRect.anchoredPosition = new Vector2(-15f, 15f);
        btnRect.sizeDelta = new Vector2(120f, 40f);

        Image bg = btnObj.AddComponent<Image>();
        bg.color = new Color(1f, 0.3f, 0.3f);

        Text btnText = btnObj.AddComponent<Text>();
        btnText.text = "RESTART";
        btnText.fontSize = 16;
        btnText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = Color.white;

        restartButton = btnObj.AddComponent<Button>();
        restartButton.onClick.AddListener(() => GameManager.Instance?.RestartGame());

        btnObj.SetActive(false);
    }

    public void UpdateGold(int gold)
    {
        if (goldText != null)
        {
            goldText.text = "Gold: " + gold;
        }
    }

    public void UpdateHp(int current, int max)
    {
        if (hpText != null)
        {
            hpText.text = "HP: " + current + "/" + max;
            if ((float)current / max < 0.3f)
            {
                hpText.color = Color.red;
            }
            else if ((float)current / max < 0.6f)
            {
                hpText.color = Color.yellow;
            }
            else
            {
                hpText.color = new Color(0.5f, 1f, 0.5f);
            }
        }
    }

    public void UpdateSpaceInfo(Space space)
    {
        if (spaceInfoText != null && space != null)
        {
            spaceInfoText.text = "Space " + (space.index + 1) + ": " + space.data.type;
        }
    }

    public void AddCombatLog(string message)
    {
        if (string.IsNullOrEmpty(message)) return;

        combatLogLines.Add(message);
        if (combatLogLines.Count > maxLogLines)
        {
            combatLogLines.RemoveAt(0);
        }

        if (combatLogText != null)
        {
            combatLogText.text = string.Join("\n", combatLogLines);
        }
        else
        {
            Debug.LogWarning("[GameUI] combatLogText is null, cannot add log: " + message);
        }
    }

    public void ShowMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
            if (messagePanel != null)
            {
                messagePanel.SetActive(true);
            }
            else
            {
                messageText.gameObject.SetActive(true);
            }
        }
        else
        {
            Debug.LogWarning("[GameUI] messageText is null, cannot show message: " + message);
        }
    }

    public void HideMessage()
    {
        if (messagePanel != null)
        {
            messagePanel.SetActive(false);
        }
        else if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    public void UpdatePhase(Enums.GamePhase phase)
    {
        if (phaseText != null)
        {
            string text = phase switch
            {
                Enums.GamePhase.RollDice => "Roll the dice to move!",
                Enums.GamePhase.Moving => "Moving...",
                Enums.GamePhase.OnSpace => "Space Event",
                Enums.GamePhase.Combat => "Combat!",
                Enums.GamePhase.Shop => "Shop",
                Enums.GamePhase.Event => "Event",
                Enums.GamePhase.GameOver => "Game Over",
                _ => ""
            };
            phaseText.text = text;
        }
    }

    public void ShowGameOver(bool won)
    {
        ShowMessage(won ? "YOU WIN!\nYou defeated the boss!" : "GAME OVER\nYou have fallen.");
        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
        }
    }

    public void UpdateUnitHP(string name, float hpPercentage)
    {
        // For future use with party units
    }
}
