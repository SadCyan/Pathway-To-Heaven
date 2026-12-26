using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the game board grid. Handles unit placement and board layout.
/// Board layout: 5 columns x 3 rows
///   - Row 0: Player backline
///   - Row 1: Middle zone (melee engagement)
///   - Row 2: Enemy front/backline
/// </summary>
public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance { get; private set; }

    [Header("Board Settings")]
    public int boardWidth = 5;
    public int boardHeight = 3;
    public float cellSize = 1.5f;

    [Header("Visuals")]
    public GameObject cellPrefab;
    public Color playerSideColor = new Color(0.2f, 0.4f, 0.6f, 0.5f);
    public Color enemySideColor = new Color(0.6f, 0.2f, 0.2f, 0.5f);

    private GameObject[,] gridCells;
    private List<Unit> placedUnits = new List<Unit>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        CreateBoard();
    }

    /// <summary>
    /// Create the visual board grid.
    /// </summary>
    private void CreateBoard()
    {
        gridCells = new GameObject[boardWidth, boardHeight];
        float startX = -(boardWidth - 1) * cellSize / 2f;
        float startY = (boardHeight - 1) * cellSize / 2f;

        for (int x = 0; x < boardWidth; x++)
        {
            for (int y = 0; y < boardHeight; y++)
            {
                GameObject cell = CreateCell(startX + x * cellSize, startY - y * cellSize, x, y);
                gridCells[x, y] = cell;
            }
        }
    }

    private GameObject CreateCell(float x, float y, int gridX, int gridY)
    {
        GameObject cell = cellPrefab != null
            ? Instantiate(cellPrefab, new Vector3(x, y, 0), Quaternion.identity)
            : new GameObject($"Cell_{gridX}_{gridY}");

        cell.transform.SetParent(transform);
        cell.tag = "BoardCell";

        // Add visual square if no prefab
        if (cellPrefab == null)
        {
            SpriteRenderer sr = cell.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite.Create(
                CreateCellTexture(gridY),
                new Rect(0, 0, cellSize, cellSize),
                new Vector2(0.5f, 0.5f)
            );
            sr.sortingOrder = -1;
        }

        // Add grid info as a component for reference
        GridInfo info = cell.AddComponent<GridInfo>();
        info.gridX = gridX;
        info.gridY = gridY;

        return cell;
    }

    private Texture2D CreateCellTexture(int row)
    {
        Texture2D tex = new Texture2D(64, 64);
        Color c = row == 0 ? playerSideColor : (row == boardHeight - 1 ? enemySideColor : Color.clear);

        for (int i = 0; i < tex.width * tex.height; i++)
        {
            tex.SetPixel(i % tex.width, i / tex.width, c);
        }
        tex.Apply();
        return tex;
    }

    /// <summary>
    /// Get world position for a grid coordinate.
    /// </summary>
    public Vector3 GetWorldPosition(int gridX, int gridY)
    {
        if (gridX < 0 || gridX >= boardWidth || gridY < 0 || gridY >= boardHeight)
        {
            return Vector3.zero;
        }

        if (gridCells[gridX, gridY] != null)
        {
            return gridCells[gridX, gridY].transform.position;
        }

        float startX = -(boardWidth - 1) * cellSize / 2f;
        float startY = (boardHeight - 1) * cellSize / 2f;
        return new Vector3(startX + gridX * cellSize, startY - gridY * cellSize, 0f);
    }

    /// <summary>
    /// Place a unit on the board at the given grid position.
    /// </summary>
    public bool PlaceUnit(Unit unit, int gridX, int gridY)
    {
        if (!IsValidPosition(gridX, gridY)) return false;
        if (IsOccupied(gridX, gridY)) return false;

        unit.gridX = gridX;
        unit.gridY = gridY;
        unit.transform.position = GetWorldPosition(gridX, gridY);
        unit.transform.SetParent(transform);

        placedUnits.Add(unit);
        return true;
    }

    /// <summary>
    /// Check if a grid position is within bounds.
    /// </summary>
    public bool IsValidPosition(int gridX, int gridY)
    {
        return gridX >= 0 && gridX < boardWidth && gridY >= 0 && gridY < boardHeight;
    }

    /// <summary>
    /// Check if a grid position is occupied by a unit.
    /// </summary>
    public bool IsOccupied(int gridX, int gridY)
    {
        return placedUnits.Exists(u => u.gridX == gridX && u.gridY == gridY && u.IsAlive());
    }

    /// <summary>
    /// Get all placed units on the board.
    /// </summary>
    public List<Unit> GetPlacedUnits() => new List<Unit>(placedUnits);

    /// <summary>
    /// Remove a unit from the board.
    /// </summary>
    public void RemoveUnit(Unit unit)
    {
        placedUnits.Remove(unit);
    }

    /// <summary>
    /// Clear all units from the board.
    /// </summary>
    public void ClearBoard(bool destroyUnits = false)
    {
        foreach (var unit in placedUnits)
        {
            if (destroyUnits && unit.gameObject != null)
            {
                Destroy(unit.gameObject);
            }
        }
        placedUnits.Clear();
    }

    /// <summary>
    /// Get all empty positions on the board for a given team's side.
    /// </summary>
    public List<Vector2Int> GetEmptyPositions(Enums.Team team)
    {
        var positions = new List<Vector2Int>();
        for (int x = 0; x < boardWidth; x++)
        {
            for (int y = 0; y < boardHeight; y++)
            {
                if (!IsOccupied(x, y))
                {
                    // Player places on top rows, enemy on bottom rows
                    bool validSide = (team == Enums.Team.Player && y <= 1) ||
                                     (team == Enums.Team.Enemy && y >= 1);
                    if (validSide)
                    {
                        positions.Add(new Vector2Int(x, y));
                    }
                }
            }
        }
        return positions;
    }

    /// <summary>
    /// Spawn a unit at a random valid position for their team.
    /// </summary>
    public Unit SpawnUnit(UnitData data, Enums.Team team, int level = 1)
    {
        GameObject go = new GameObject($"Unit_{data.unitName}_{team}");
        var unit = go.AddComponent<Unit>();
        unit.Initialize(data, team, level);

        // Find random empty position
        var emptyPositions = GetEmptyPositions(team);
        if (emptyPositions.Count > 0)
        {
            var pos = emptyPositions[Random.Range(0, emptyPositions.Count)];
            PlaceUnit(unit, pos.x, pos.y);
        }
        else
        {
            // Fallback: place at first available cell
            for (int x = 0; x < boardWidth; x++)
            {
                for (int y = 0; y < boardHeight; y++)
                {
                    if (!IsOccupied(x, y))
                    {
                        PlaceUnit(unit, x, y);
                        goto done;
                    }
                }
            }
        }

        done:
        unit.Initialize(); // Set sprite color etc.

        // Add HP bar if not present
        if (unit.GetComponent<UnitHPBar>() == null)
        {
            unit.gameObject.AddComponent<UnitHPBar>();
        }

        // Add basic sprite if missing
        if (unit.GetComponent<SpriteRenderer>() == null)
        {
            var sr = unit.gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = CreateDefaultUnitSprite(unit.team);
            sr.size = new Vector2(0.8f, 0.8f);
        }

        TurnManager.Instance?.RegisterUnit(unit);
        return unit;
    }

    /// <summary>
    /// Create a simple square sprite for units without custom sprites.
    /// </summary>
    private Sprite CreateDefaultUnitSprite(Enums.Team team)
    {
        Texture2D tex = new Texture2D(32, 32);
        Color c = team == Enums.Team.Player
            ? new Color(0.2f, 0.5f, 0.9f, 1f)
            : new Color(0.9f, 0.3f, 0.2f, 1f);

        for (int i = 0; i < tex.width * tex.height; i++)
        {
            tex.SetPixel(i % tex.width, i / tex.width, c);
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
}
