using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles dice rolling mechanics for board movement.
/// Uses scene-based UI elements when available, falls back to runtime creation if missing.
/// </summary>
public class DiceRoller : MonoBehaviour
{
    public static DiceRoller Instance { get; private set; }

    [Header("Dice Settings")]
    public int diceCount = 2;
    public int diceSides = 6;

    [Header("Visual")]
    public RectTransform diceParent;
    public GameObject dicePrefab;

    private Canvas diceCanvas;
    private RectTransform diceRect;

    private System.Action<int> onRollComplete;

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

    private void FindSceneElements()
    {
        Debug.Log("[DiceRoller] Looking for DiceCanvas in scene...");
        
        // Try to find the DiceCanvas in the scene
        GameObject canvasObj = GameObject.Find("DiceCanvas");
        if (canvasObj == null)
        {
            Debug.LogWarning("[DiceRoller] DiceCanvas not found in scene. Creating UI at runtime.");
            CreateDiceUI();
            return;
        }

        Debug.Log("[DiceRoller] DiceCanvas found");
        diceRect = canvasObj.GetComponent<RectTransform>();
        if (diceRect == null) diceRect = canvasObj.transform as RectTransform;
        diceCanvas = canvasObj.GetComponent<Canvas>();

        // Find dice area
        Transform diceAreaTransform = canvasObj.transform.Find("DiceArea");
        if (diceAreaTransform != null)
        {
            diceParent = diceAreaTransform.GetComponent<RectTransform>();
            Debug.Log("[DiceRoller] DiceArea found");
        }

        if (diceParent == null)
        {
            Debug.LogError("[DiceRoller] DiceArea not found in DiceCanvas!");
        }

        // Wire up RollButton onClick handler
        Transform rollBtnTransform = canvasObj.transform.Find("RollButton");
        if (rollBtnTransform != null)
        {
            Button rollButton = rollBtnTransform.GetComponent<Button>();
            if (rollButton != null)
            {
                rollButton.onClick.AddListener(() => 
                { 
                    int roll = RollDice(); 
                    if (onRollComplete != null) onRollComplete(roll); 
                });
                Debug.Log("[DiceRoller] RollButton wired up");
            }
            else
            {
                Debug.LogWarning("[DiceRoller] RollButton exists but has no Button component");
            }
        }
        else
        {
            Debug.LogWarning("[DiceRoller] RollButton not found in DiceCanvas");
        }
    }

    private void CreateDiceUI()
    {
        GameObject canvasObj = new GameObject("DiceCanvas");

        diceRect = canvasObj.AddComponent<RectTransform>();
        // Don't call SetParent(null) - RectTransform is already root when added to new GameObject

        diceCanvas = canvasObj.AddComponent<Canvas>();
        diceCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        diceRect.anchorMin = Vector2.zero;
        diceRect.anchorMax = Vector2.one;
        diceRect.anchoredPosition = Vector2.zero;
        diceRect.sizeDelta = Vector2.zero;

        GameObject diceArea = new GameObject("DiceArea");
        diceArea.transform.SetParent(diceRect);
        diceParent = diceArea.AddComponent<RectTransform>();
        diceParent.anchorMin = new Vector2(0.5f, 0);
        diceParent.anchorMax = new Vector2(0.5f, 0);
        diceParent.anchoredPosition = new Vector2(0, -50f);
        diceParent.sizeDelta = new Vector2(200f, 80f);

        GameObject btnObj = new GameObject("RollButton");
        btnObj.transform.SetParent(diceRect);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0);
        btnRect.anchorMax = new Vector2(0.5f, 0);
        btnRect.anchoredPosition = new Vector2(0, -150f);
        btnRect.sizeDelta = new Vector2(180f, 50f);

        Image btnBg = btnObj.AddComponent<Image>();
        btnBg.color = new Color(0.2f, 0.6f, 1f);

        Text btnText = btnObj.AddComponent<Text>();
        btnText.text = "ROLL DICE";
        btnText.fontSize = 20;
        btnText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = Color.white;

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(() => { int roll = RollDice(); if (onRollComplete != null) onRollComplete(roll); });
    }

    public int RollDice()
    {
        Debug.Log("[DiceRoller] Rolling " + diceCount + "d" + diceSides + "...");

        int[] rolls = new int[diceCount];
        int total = 0;

        for (int i = 0; i < diceCount; i++)
        {
            rolls[i] = Random.Range(1, diceSides + 1);
            total += rolls[i];
        }

        Debug.Log("[DiceRoller] Rolled: " + string.Join(", ", rolls) + " = " + total);

        ShowDiceResult(rolls);
        return total;
    }

    private void ShowDiceResult(int[] rolls)
    {
        if (diceParent == null)
        {
            Debug.LogError("[DiceRoller] diceParent is null, cannot show dice result!");
            return;
        }

        foreach (Transform child in diceParent)
        {
            Destroy(child.gameObject);
        }

        float spacing = 40f;
        float startX = -(rolls.Length - 1) * spacing / 2f;

        for (int i = 0; i < rolls.Length; i++)
        {
            GameObject die = new GameObject("Die_" + i);
            die.transform.SetParent(diceParent);
            RectTransform dieRect = die.AddComponent<RectTransform>();
            dieRect.anchoredPosition = new Vector2(startX + i * spacing, 0);
            dieRect.sizeDelta = new Vector2(36f, 36f);

            Image dieBg = die.AddComponent<Image>();
            dieBg.color = Color.white;
            dieBg.raycastTarget = false;

            Text dieText = new GameObject("Value").AddComponent<Text>();
            dieText.transform.SetParent(dieRect, false);
            RectTransform textRect = dieText.rectTransform;
            textRect.anchoredPosition = Vector2.zero;
            textRect.sizeDelta = new Vector2(30f, 30f);
            dieText.text = rolls[i].ToString();
            dieText.fontSize = 24;
            dieText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            dieText.alignment = TextAnchor.MiddleCenter;
            dieText.color = Color.black;
        }
    }

    public void OnRollComplete(System.Action<int> callback)
    {
        onRollComplete = callback;
    }

    public void InvokeRollComplete(int total)
    {
        onRollComplete?.Invoke(total);
    }

    public void SetRollButtonEnabled(bool enabled)
    {
        if (diceRect == null) return;
        foreach (Transform child in diceRect)
        {
            Button btn = child.GetComponent<Button>();
            if (btn != null)
            {
                btn.interactable = enabled;
                Text txt = child.GetComponent<Text>();
                if (txt != null)
                {
                    txt.color = enabled ? Color.white : new Color(0.5f, 0.5f, 0.5f);
                }
            }
        }
    }
}
