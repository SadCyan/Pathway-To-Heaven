using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Editor script to set up the board game scene with all objects.
/// Run via Tools > Board Game > Setup Scene
/// </summary>
public class SetupBoardGameScene : EditorWindow
{
    [MenuItem("Tools/Board Game/Setup Scene")]
    public static void ShowWindow()
    {
        GetWindow<SetupBoardGameScene>("Setup Board Game Scene");
    }

    [MenuItem("Tools/Board Game/Setup Scene (Headless)")]
    public static void SetupHeadless()
    {
        PerformSetup();
    }

    private void OnGUI()
    {
        GUILayout.Label("Board Game Scene Setup", EditorStyles.boldLabel);
        GUILayout.Label("Click the button below to set up the scene with all required objects.", EditorStyles.wordWrappedLabel);

        if (GUILayout.Button("Setup Scene", GUILayout.Height(40)))
        {
            PerformSetup();
        }
    }

    private static void PerformSetup()
    {
        Debug.Log("[SceneSetup] Starting scene setup...");

        // Force-open SampleScene
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Debug.Log("[SceneSetup] Active scene: '" + scene.name + "' isLoaded=" + scene.isLoaded);

        // Clear existing objects
        ClearScene();

        // Create system objects
        CreateSystemObjects();

        // Create BoardCanvas with spaces
        CreateBoardCanvas();

        // Create GameUICanvas
        CreateGameUICanvas();

        // Create DiceCanvas (separate for dice rolling UI)
        CreateDiceCanvas();

        // Save scene
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[SceneSetup] Scene setup complete!");
    }

    private static void ClearScene()
    {
        // Delete all root objects except Main Camera and Global Light 2D
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var rootObjects = scene.GetRootGameObjects();
        foreach (GameObject go in rootObjects)
        {
            if (go.name != "Main Camera" && go.name != "Global Light 2D")
            {
                Object.DestroyImmediate(go);
            }
        }
    }

    private static void CreateSystemObjects()
    {
        // GameManager
        GameObject gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();

        // DiceRoller (as a manager object, not tied to canvas)
        GameObject dice = new GameObject("DiceRoller");
        dice.AddComponent<DiceRoller>();

        // PlayerCharacter
        GameObject player = new GameObject("PlayerCharacter");
        player.AddComponent<PlayerCharacter>();

        // EventManager
        GameObject em = new GameObject("EventManager");
        em.AddComponent<EventManager>();

        // BattleArena (separate canvas for combat)
        GameObject arena = new GameObject("BattleArena");
        arena.AddComponent<BattleArena>();

        Debug.Log("[SceneSetup] Created system objects");
    }

    private static GameObject CreateBoardCanvas()
    {
        GameObject boardCanvas = new GameObject("BoardCanvas");
        RectTransform boardRect = boardCanvas.AddComponent<RectTransform>();
        Canvas canvas = boardCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;
        boardCanvas.AddComponent<CanvasScaler>();
        boardCanvas.AddComponent<GraphicRaycaster>();

        boardRect.anchorMin = Vector2.zero;
        boardRect.anchorMax = Vector2.one;
        boardRect.anchoredPosition = Vector2.zero;
        boardRect.sizeDelta = Vector2.zero;

        // Add BoardMap component
        BoardMap boardMap = boardCanvas.AddComponent<BoardMap>();
        boardMap.boardRect = boardRect;
        boardMap.totalSpaces = 20;
        boardMap.spacing = 60f;

        // Create spaces
        CreateSpaces(boardRect, boardMap, 20);

        Debug.Log("[SceneSetup] Created BoardCanvas with spaces");
        return boardCanvas;
    }

    private static void CreateSpaces(RectTransform parent, BoardMap boardMap, int count)
    {

        for (int i = 0; i < count; i++)
        {
            GameObject spaceObj = new GameObject("Space_" + i);
            spaceObj.transform.SetParent(parent);

            RectTransform spaceRect = spaceObj.AddComponent<RectTransform>();
            spaceRect.anchoredPosition = Vector2.zero;
            spaceRect.sizeDelta = new Vector2(50f, 50f);
            spaceRect.localScale = Vector3.one;

            Image bg = spaceObj.AddComponent<Image>();
            bg.color = Color.gray;
            bg.raycastTarget = false;

            // Number label
            GameObject numObj = new GameObject("Number");
            numObj.transform.SetParent(spaceObj.transform);
            RectTransform numRect = numObj.AddComponent<RectTransform>();
            numRect.anchoredPosition = Vector2.zero;
            numRect.sizeDelta = new Vector2(40f, 20f);
            Text numText = numObj.AddComponent<Text>();
            numText.text = (i + 1).ToString();
            numText.fontSize = 14;
            numText.color = Color.black;
            numText.alignment = TextAnchor.MiddleCenter;

            // Description label
            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(spaceObj.transform);
            RectTransform labelRect = labelObj.AddComponent<RectTransform>();
            labelRect.anchoredPosition = new Vector2(0, -14f);
            labelRect.sizeDelta = new Vector2(50f, 14f);
            Text labelText = labelObj.AddComponent<Text>();
            labelText.fontSize = 8;
            labelText.color = Color.black;
            labelText.alignment = TextAnchor.MiddleRight;

            Space space = spaceObj.AddComponent<Space>();
            SpaceData data = new SpaceData();
            space.index = i;
            space.data = data;
            space.visualTransform = spaceObj.transform;
            space.spaceBackground = bg;
            space.spaceLabel = labelText;
            space.spaceNumber = numText;

            boardMap.spaces.Add(space);
        }
    }

    private static void CreateGameUICanvas()
    {
        GameObject canvas = new GameObject("GameUICanvas");
        RectTransform rect = canvas.AddComponent<RectTransform>();
        Canvas c = canvas.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 100;
        canvas.AddComponent<CanvasScaler>();
        canvas.AddComponent<GraphicRaycaster>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;


        // Top bar
        GameObject topBar = new GameObject("TopBar");
        topBar.transform.SetParent(rect);
        RectTransform barRect = topBar.AddComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0, 1);
        barRect.anchorMax = new Vector2(1, 1);
        barRect.anchoredPosition = new Vector2(0, -15f);
        barRect.sizeDelta = new Vector2(0, 35f);
        Image barBg = topBar.AddComponent<Image>();
        barBg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

        // Gold text
        GameObject goldObj = new GameObject("GoldText");
        goldObj.transform.SetParent(topBar.transform);
        RectTransform goldRect = goldObj.AddComponent<RectTransform>();
        goldRect.anchorMin = new Vector2(0, 0.5f);
        goldRect.anchorMax = new Vector2(0, 0.5f);
        goldRect.anchoredPosition = new Vector2(15f, 0);
        goldRect.sizeDelta = new Vector2(120f, 30f);
        Text goldText = goldObj.AddComponent<Text>();
        goldText.name = "GoldText";
        goldText.text = "Gold: 100";
        goldText.fontSize = 16;
        goldText.alignment = TextAnchor.MiddleLeft;
        goldText.color = new Color(1f, 0.9f, 0.3f);

        // HP text
        GameObject hpObj = new GameObject("HpText");
        hpObj.transform.SetParent(topBar.transform);
        RectTransform hpRect = hpObj.AddComponent<RectTransform>();
        hpRect.anchorMin = new Vector2(0.5f, 0.5f);
        hpRect.anchorMax = new Vector2(0.5f, 0.5f);
        hpRect.anchoredPosition = Vector2.zero;
        hpRect.sizeDelta = new Vector2(200f, 30f);
        Text hpText = hpObj.AddComponent<Text>();
        hpText.name = "HpText";
        hpText.text = "HP: 150/150";
        hpText.fontSize = 16;
        hpText.alignment = TextAnchor.MiddleCenter;
        hpText.color = new Color(0.5f, 1f, 0.5f);

        // Space info text
        GameObject spaceInfoObj = new GameObject("SpaceInfoText");
        spaceInfoObj.transform.SetParent(topBar.transform);
        RectTransform spaceInfoRect = spaceInfoObj.AddComponent<RectTransform>();
        spaceInfoRect.anchorMin = new Vector2(1, 0.5f);
        spaceInfoRect.anchorMax = new Vector2(1, 0.5f);
        spaceInfoRect.anchoredPosition = new Vector2(-15f, 0);
        spaceInfoRect.sizeDelta = new Vector2(150f, 30f);
        Text spaceInfoText = spaceInfoObj.AddComponent<Text>();
        spaceInfoText.name = "SpaceInfoText";
        spaceInfoText.text = "Space: Start";
        spaceInfoText.fontSize = 14;
        spaceInfoText.alignment = TextAnchor.MiddleRight;
        spaceInfoText.color = Color.white;

        // Combat log
        GameObject logObj = new GameObject("CombatLog");
        logObj.transform.SetParent(rect);
        RectTransform logRect = logObj.AddComponent<RectTransform>();
        logRect.anchorMin = new Vector2(0, 0);
        logRect.anchorMax = new Vector2(0.4f, 0.4f);
        logRect.sizeDelta = Vector2.zero;
        Image logBg = logObj.AddComponent<Image>();
        logBg.color = new Color(0.05f, 0.05f, 0.1f, 0.85f);
        // Text as child (can't have Image and Text on same GameObject)
        GameObject logTextObj = new GameObject("CombatLogText");
        logTextObj.transform.SetParent(logObj.transform);
        RectTransform logTextRect = logTextObj.AddComponent<RectTransform>();
        logTextRect.anchorMin = Vector2.zero;
        logTextRect.anchorMax = Vector2.one;
        logTextRect.sizeDelta = Vector2.zero;
        Text logText = logTextObj.AddComponent<Text>();
        logText.text = "Combat log will appear here...";
        logText.fontSize = 11;
        logText.alignment = TextAnchor.UpperLeft;
        logText.color = new Color(0.8f, 0.8f, 1f);
        logText.supportRichText = true;

        // Phase indicator
        GameObject phaseObj = new GameObject("PhaseText");
        phaseObj.transform.SetParent(rect);
        RectTransform phaseRect = phaseObj.AddComponent<RectTransform>();
        phaseRect.anchorMin = new Vector2(0.5f, 1);
        phaseRect.anchorMax = new Vector2(0.5f, 1);
        phaseRect.anchoredPosition = new Vector2(0, -55f);
        phaseRect.sizeDelta = new Vector2(250f, 30f);
        Text phaseText = phaseObj.AddComponent<Text>();
        phaseText.name = "PhaseText";
        phaseText.text = "Roll the dice to move!";
        phaseText.fontSize = 16;
        phaseText.alignment = TextAnchor.MiddleCenter;
        phaseText.color = new Color(1f, 0.7f, 0.2f);

        // Message text (center popup)
        GameObject msgObj = new GameObject("MessageText");
        msgObj.transform.SetParent(rect);
        RectTransform msgRect = msgObj.AddComponent<RectTransform>();
        msgRect.anchorMin = new Vector2(0.5f, 0.5f);
        msgRect.anchorMax = new Vector2(0.5f, 0.5f);
        msgRect.anchoredPosition = Vector2.zero;
        msgRect.sizeDelta = new Vector2(400f, 150f);
        Image msgBg = msgObj.AddComponent<Image>();
        msgBg.color = new Color(0f, 0f, 0f, 0.9f);
        GameObject msgTextObj = new GameObject("MessageText");
        msgTextObj.transform.SetParent(msgObj.transform);
        RectTransform msgTextRect = msgTextObj.AddComponent<RectTransform>();
        msgTextRect.anchorMin = Vector2.zero;
        msgTextRect.anchorMax = Vector2.one;
        msgTextRect.sizeDelta = Vector2.zero;
        Text msgText = msgTextObj.AddComponent<Text>();
        msgText.text = "";
        msgText.fontSize = 18;
        msgText.alignment = TextAnchor.MiddleCenter;
        msgText.color = Color.white;
        msgText.supportRichText = true;
        msgText.horizontalOverflow = HorizontalWrapMode.Wrap;
        msgText.verticalOverflow = VerticalWrapMode.Overflow;
        msgObj.SetActive(false);

        Debug.Log("[SceneSetup] Created GameUICanvas");
    }

    private static void CreateDiceCanvas()
    {
        GameObject canvas = new GameObject("DiceCanvas");
        RectTransform rect = canvas.AddComponent<RectTransform>();
        Canvas c = canvas.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 200;
        canvas.AddComponent<CanvasScaler>();
        canvas.AddComponent<GraphicRaycaster>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;


        // Dice display area
        GameObject diceArea = new GameObject("DiceArea");
        diceArea.transform.SetParent(rect);
        RectTransform diceRect = diceArea.AddComponent<RectTransform>();
        diceRect.anchorMin = new Vector2(0.5f, 0);
        diceRect.anchorMax = new Vector2(0.5f, 0);
        diceRect.anchoredPosition = new Vector2(0, -50f);
        diceRect.sizeDelta = new Vector2(200f, 80f);
        Image diceBg = diceArea.AddComponent<Image>();
        diceBg.color = new Color(0.1f, 0.1f, 0.2f, 0.9f);

        // Dice result text
        GameObject diceTextObj = new GameObject("DiceResultText");
        diceTextObj.transform.SetParent(diceArea.transform);
        RectTransform diceTextRect = diceTextObj.AddComponent<RectTransform>();
        diceTextRect.anchorMin = Vector2.zero;
        diceTextRect.anchorMax = Vector2.one;
        diceTextRect.sizeDelta = Vector2.zero;
        Text diceResultText = diceTextObj.AddComponent<Text>();
        diceResultText.name = "DiceResultText";
        diceResultText.text = "Roll the dice!";
        diceResultText.fontSize = 22;
        diceResultText.alignment = TextAnchor.MiddleCenter;
        diceResultText.color = new Color(1f, 0.8f, 0.2f);

        // Roll button
        GameObject btnObj = new GameObject("RollButton");
        btnObj.transform.SetParent(rect);
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0);
        btnRect.anchorMax = new Vector2(0.5f, 0);
        btnRect.anchoredPosition = new Vector2(0, -150f);
        btnRect.sizeDelta = new Vector2(180f, 50f);

        Image btnBg = btnObj.AddComponent<Image>();
        btnBg.color = new Color(0.2f, 0.6f, 1f);

        GameObject btnTextObj = new GameObject("RollButtonText");
        btnTextObj.transform.SetParent(btnObj.transform);
        RectTransform btnTextRect = btnTextObj.AddComponent<RectTransform>();
        btnTextRect.anchorMin = Vector2.zero;
        btnTextRect.anchorMax = Vector2.one;
        btnTextRect.sizeDelta = Vector2.zero;
        Text btnText = btnTextObj.AddComponent<Text>();
        btnText.text = "ROLL DICE";
        btnText.fontSize = 20;
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = Color.white;

        Button btn = btnObj.AddComponent<Button>();

        Debug.Log("[SceneSetup] Created DiceCanvas");
    }
}
