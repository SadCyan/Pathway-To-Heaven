using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the Monopoly-style board track with spaces.
/// Player moves along the track by rolling dice.
/// </summary>
public class BoardMap : MonoBehaviour
{
    public static BoardMap Instance { get; private set; }

    [Header("Board Settings")]
    public int totalSpaces = 20;
    public float spacing = 80f; // Space between tiles on the track
    
    [Header("Layout")]
    public Vector2 boardCenter = Vector2.zero;
    public int spacesPerSide = 6; // Spaces on top/bottom edges (including corners)
    
    [Header("Visual References (set in scene)")]
    public RectTransform boardRect; // Parent rect for spaces

    public List<Space> spaces = new List<Space>();
    public int playerCurrentSpaceIndex = 0;

    private Canvas boardCanvas;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Initialize the board with spaces.
    /// </summary>
    public void Initialize()
    {
        Debug.Log("[BoardMap] Initializing board...");
        Debug.Log("[BoardMap] totalSpaces=" + totalSpaces + ", spaces.Count=" + spaces.Count);

        // Find or use board canvas
        boardCanvas = GetComponent<Canvas>();
        if (boardCanvas == null)
        {
            Debug.LogWarning("[BoardMap] GetComponent<Canvas>() returned null");
            boardCanvas = GetComponentInChildren<Canvas>();
        }
        if (boardCanvas == null)
        {
            Debug.LogWarning("[BoardMap] GetComponentInChildren<Canvas>() returned null, trying scene find");
            // Try scene find
            GameObject canvasObj = GameObject.Find("BoardCanvas");
            if (canvasObj != null)
            {
                boardCanvas = canvasObj.GetComponent<Canvas>();
                boardRect = canvasObj.GetComponent<RectTransform>();
                Debug.Log("[BoardMap] Found BoardCanvas via GameObject.Find");
            }
        }

        // If boardRect is not assigned, use own RectTransform
        if (boardRect == null)
        {
            boardRect = GetComponent<RectTransform>();
            if (boardRect != null)
            {
                Debug.Log("[BoardMap] Using own RectTransform as boardRect");
            }
        }

        if (boardRect == null)
        {
            Debug.LogError("[BoardMap] Cannot find boardRect! Board will not render.");
        }

        // Create background panel for the board area (if not already exists)
        CreateBoardBackground();

        // Always build layout and setup types, even if spaces exist in scene
        if (spaces.Count == 0)
        {
            if (boardRect == null)
            {
                Debug.LogError("[BoardMap] No boardRect found! Spaces cannot be generated.");
                return;
            }
            GenerateSpaces();
        }
        else
        {
            Debug.Log("[BoardMap] Using " + spaces.Count + " existing spaces from scene");
            // Ensure visual references and RectTransform settings are correct for scene spaces
            for (int i = 0; i < spaces.Count; i++)
            {
                if (spaces[i] == null)
                {
                    Debug.LogError("[BoardMap] Space at index " + i + " is null!");
                    continue;
                }
                if (spaces[i].visualTransform == null)
                {
                    spaces[i].visualTransform = spaces[i].transform;
                }
                if (spaces[i].spaceBackground == null)
                {
                    spaces[i].spaceBackground = spaces[i].GetComponent<UnityEngine.UI.Image>();
                    if (spaces[i].spaceBackground == null)
                    {
                        spaces[i].spaceBackground = spaces[i].gameObject.AddComponent<UnityEngine.UI.Image>();
                        spaces[i].spaceBackground.color = Color.gray;
                        spaces[i].spaceBackground.raycastTarget = false;
                    }
                }

                // FIX: Ensure each space has fixed (not stretch) anchors so it can be positioned individually
                RectTransform spaceRect = spaces[i].GetComponent<RectTransform>();
                if (spaceRect != null)
                {
                    // Set anchors to fixed at center (both min and max at 0.5, 0.5)
                    spaceRect.anchorMin = new Vector2(0.5f, 0.5f);
                    spaceRect.anchorMax = new Vector2(0.5f, 0.5f);
                    spaceRect.pivot = new Vector2(0.5f, 0.5f);
                    // Give each space a fixed size (80x80)
                    spaceRect.sizeDelta = new Vector2(80f, 80f);
                    // Reset position to center before BuildTrackLayout positions them
                    spaceRect.anchoredPosition = Vector2.zero;
                }
                else
                {
                    Debug.LogWarning("[BoardMap] Space " + i + " missing RectTransform, adding one");
                    spaceRect = spaces[i].gameObject.AddComponent<RectTransform>();
                    spaceRect.anchorMin = new Vector2(0.5f, 0.5f);
                    spaceRect.anchorMax = new Vector2(0.5f, 0.5f);
                    spaceRect.pivot = new Vector2(0.5f, 0.5f);
                    spaceRect.sizeDelta = new Vector2(50f, 50f);
                    spaceRect.anchoredPosition = Vector2.zero;
                    spaces[i].visualTransform = spaceRect;
                }
            }
        }

        // Always position spaces and assign types
        BuildTrackLayout();
        SetupSpaceTypes();
        Debug.Log("[BoardMap] Initialization complete");
    }

    private void GenerateSpaces()
    {
        Debug.Log("[BoardMap] Generating spaces at runtime...");

        // Create space objects
        for (int i = 0; i < totalSpaces; i++)
        {
            SpaceData spaceData = new SpaceData();
            spaceData.description = "Space " + (i + 1);

            GameObject spaceObj = new GameObject("Space_" + i);
            spaceObj.transform.SetParent(boardRect);

            RectTransform spaceRect = spaceObj.AddComponent<RectTransform>();
            spaceRect.anchoredPosition = Vector2.zero;
            spaceRect.sizeDelta = new Vector2(80f, 80f);
            spaceRect.localScale = Vector3.one;

            // Background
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
            numText.fontSize = 16;
            numText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            numText.color = Color.black;
            numText.alignment = TextAnchor.MiddleCenter;

            // Description label
            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(spaceObj.transform);
            RectTransform labelRect = labelObj.AddComponent<RectTransform>();
            labelRect.anchoredPosition = new Vector2(0, -12f);
            labelRect.sizeDelta = new Vector2(50f, 16f);

            Text labelText = labelObj.AddComponent<Text>();
            labelText.fontSize = 8;
            labelText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            labelText.color = Color.black;
            labelText.alignment = TextAnchor.MiddleRight;
            labelText.lineSpacing = 0.5f;

            Space space = spaceObj.AddComponent<Space>();
            space.index = i;
            space.data = spaceData;
            space.visualTransform = spaceObj.transform;
            space.spaceBackground = bg;
            space.spaceLabel = labelText;
            space.spaceNumber = numText;

            spaces.Add(space);
        }
    }

    private void BuildTrackLayout()
    {
        if (spaces.Count == 0)
        {
            Debug.LogError("[BoardMap] No spaces to layout!");
            return;
        }

        int count = spaces.Count;
        Debug.Log("[BoardMap] BuildTrackLayout: count=" + count + " spacesPerSide=" + spacesPerSide);

        // Helper: position a space using anchoredPosition (for Canvas children)
        void PositionSpace(Space space, Vector2 pos)
        {
            if (space == null || space.visualTransform == null) return;
            RectTransform rect = space.visualTransform as RectTransform;
            if (rect != null)
            {
                rect.anchoredPosition = pos;
            }
            else
            {
                space.visualTransform.localPosition = new Vector3(pos.x, pos.y, 0);
            }
        }

        // Square perimeter layout (Monopoly-style)
        // For 20 spaces with spacesPerSide=6:
        // Top edge: 6 spaces (0-5)   [left to right]
        // Right edge: 4 spaces (6-9) [top to bottom, excluding corners]
        // Bottom edge: 6 spaces (10-15) [right to left]
        // Left edge: 4 spaces (16-19) [bottom to top, excluding corners]
        // Total: 6 + 4 + 6 + 4 = 20

        int spacesOnLongSide = spacesPerSide;        // Top/bottom edges including corners
        int spacesOnShortSide = spacesPerSide - 2;   // Left/right edges excluding corners

        int current = 0;

        // Top edge: left to right (including both corners)
        for (int i = 0; i < spacesOnLongSide && current < count; i++)
        {
            float x = -((spacesOnLongSide - 1) * spacing) / 2f + i * spacing;
            float y = (spacesOnShortSide * spacing) / 2f;
            PositionSpace(spaces[current], new Vector2(x, y));
            current++;
        }

        // Right edge: top to bottom (excluding corners)
        for (int i = 0; i < spacesOnShortSide && current < count; i++)
        {
            float x = (spacesOnLongSide - 1) * spacing / 2f;
            float y = (spacesOnShortSide * spacing) / 2f - (i + 1) * spacing;
            PositionSpace(spaces[current], new Vector2(x, y));
            current++;
        }

        // Bottom edge: right to left (including both corners)
        for (int i = 0; i < spacesOnLongSide && current < count; i++)
        {
            float x = (spacesOnLongSide - 1) * spacing / 2f - i * spacing;
            float y = -(spacesOnShortSide * spacing) / 2f;
            PositionSpace(spaces[current], new Vector2(x, y));
            current++;
        }

        // Left edge: bottom to top (excluding corners)
        for (int i = 0; i < spacesOnShortSide && current < count; i++)
        {
            float x = -((spacesOnLongSide - 1) * spacing) / 2f;
            float y = -(spacesOnShortSide * spacing) / 2f + (i + 1) * spacing;
            PositionSpace(spaces[current], new Vector2(x, y));
            current++;
        }

        Debug.Log("[BoardMap] Track layout built with " + current + " spaces positioned");
    }

    private void SetupSpaceTypes()
    {
        // Assign space types in a pattern
        spaces[0].data.type = Enums.SpaceType.Start;
        spaces[0].data.description = "Start";

        System.Random rng = new System.Random(42); // Fixed seed for consistent board

        for (int i = 1; i < spaces.Count; i++)
        {
            int roll = rng.Next(100);

            if (i == spaces.Count - 1)
            {
                // Last space is always a boss
                spaces[i].data.type = Enums.SpaceType.BossBattle;
                spaces[i].data.description = "Boss";
                spaces[i].data.battleDifficulty = 8;
            }
            else if (roll < 30)
            {
                spaces[i].data.type = Enums.SpaceType.Battle;
                spaces[i].data.description = "Battle";
                spaces[i].data.battleDifficulty = 2 + rng.Next(5);
            }
            else if (roll < 45)
            {
                spaces[i].data.type = Enums.SpaceType.Shop;
                spaces[i].data.description = "Shop";
            }
            else if (roll < 60)
            {
                spaces[i].data.type = Enums.SpaceType.Rest;
                spaces[i].data.description = "Rest";
            }
            else if (roll < 75)
            {
                spaces[i].data.type = Enums.SpaceType.RandomEvent;
                spaces[i].data.description = "Event";
            }
            else if (roll < 85)
            {
                spaces[i].data.type = Enums.SpaceType.Treasure;
                spaces[i].data.description = "Treasure";
                spaces[i].data.treasureGold = 30 + rng.Next(50);
            }
            else
            {
                spaces[i].data.type = Enums.SpaceType.Trap;
                spaces[i].data.description = "Trap";
                spaces[i].data.trapDamage = 15 + rng.Next(20);
            }
        }

        // Refresh visuals
        foreach (Space s in spaces)
        {
            s.UpdateVisuals();
        }

        Debug.Log("[BoardMap] Space types assigned");
    }

    /// <summary>
    /// Get the space at a given index.
    /// </summary>
    public Space GetSpace(int index)
    {
        if (index < 0 || index >= spaces.Count)
        {
            Debug.LogWarning("[BoardMap] Invalid space index: " + index);
            return null;
        }
        return spaces[index];
    }

    /// <summary>
    /// Move player to a specific space index.
    /// </summary>
    public void SetPlayerSpace(int index)
    {
        // Clear previous space
        if (playerCurrentSpaceIndex >= 0 && playerCurrentSpaceIndex < spaces.Count)
        {
            spaces[playerCurrentSpaceIndex].ClearOccupied();
        }

        playerCurrentSpaceIndex = index;

        // Handle wrapping around the board
        if (playerCurrentSpaceIndex >= spaces.Count)
        {
            playerCurrentSpaceIndex = playerCurrentSpaceIndex % spaces.Count;
            GameManager.Instance?.AddGold(100); // Bonus for completing a lap
        }

        if (spaces[playerCurrentSpaceIndex] != null)
        {
            spaces[playerCurrentSpaceIndex].SetAsOccupied();
        }

        Debug.Log("[BoardMap] Player moved to space " + playerCurrentSpaceIndex);
    }

    /// <summary>
    /// Calculate destination space after moving a certain number of steps.
    /// </summary>
    public int CalculateDestination(int steps)
    {
        return playerCurrentSpaceIndex + steps;
    }

    /// <summary>
    /// Creates a semi-transparent background panel to make the board area visible.
    /// </summary>
    private void CreateBoardBackground()
    {
        if (boardRect == null) return;

        // Check if background already exists
        Transform existingBg = boardRect.Find("BoardBackground");
        if (existingBg != null)
        {
            Debug.Log("[BoardMap] BoardBackground already exists, skipping creation");
            return;
        }

        GameObject bgObj = new GameObject("BoardBackground");
        bgObj.transform.SetParent(boardRect, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.5f, 0.5f);
        bgRect.anchorMax = new Vector2(0.5f, 0.5f);
        bgRect.anchoredPosition = Vector2.zero;
        bgRect.sizeDelta = new Vector2(500f, 500f); // Large enough to cover the track

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0.15f, 0.15f, 0.25f, 0.9f); // Dark blue-purple
        bgImage.raycastTarget = false;

        // Send background to back so spaces render on top
        bgObj.transform.SetAsFirstSibling();

        Debug.Log("[BoardMap] BoardBackground created");
    }
}
