using UnityEngine;

/// <summary>
/// Data for a single space on the board track.
/// </summary>
[System.Serializable]
public class SpaceData
{
    public Enums.SpaceType type;
    public string description;
    
    // For battle spaces: enemy difficulty (higher = tougher enemies)
    [Range(1, 10)]
    public int battleDifficulty = 3;
    
    // For shop spaces: gold cost multiplier
    [Range(0.5f, 2f)]
    public float shopCostMultiplier = 1f;
    
    // For treasure spaces: gold amount
    public int treasureGold = 50;
    
    // For trap spaces: damage amount
    public int trapDamage = 20;
}

/// <summary>
/// Represents a single space on the board track at runtime.
/// </summary>
public class Space : MonoBehaviour
{
    public int index;
    public SpaceData data;
    
    // Visual components
    public Transform visualTransform;
    public UnityEngine.UI.Image spaceBackground;
    public UnityEngine.UI.Text spaceLabel;
    public UnityEngine.UI.Text spaceNumber;
    
    // State
    public bool isOccupied = false;
    public bool isVisited = false;
    
    private void Awake()
    {
        if (data == null) data = new SpaceData();
        UpdateVisuals();
    }
    
    public void SetAsOccupied()
    {
        isOccupied = true;
        isVisited = true;
        UpdateVisuals();
    }
    
    public void ClearOccupied()
    {
        isOccupied = false;
        UpdateVisuals();
    }
    
    public void UpdateVisuals()
    {
        if (spaceBackground == null) return;
        
        Color baseColor = data.type switch
        {
            Enums.SpaceType.Start => new Color(0.3f, 0.7f, 0.3f),
            Enums.SpaceType.Battle => new Color(0.8f, 0.3f, 0.3f),
            Enums.SpaceType.Shop => new Color(0.8f, 0.7f, 0.3f),
            Enums.SpaceType.Rest => new Color(0.3f, 0.5f, 0.8f),
            Enums.SpaceType.RandomEvent => new Color(0.8f, 0.5f, 0.2f),
            Enums.SpaceType.BossBattle => new Color(0.5f, 0.2f, 0.5f),
            Enums.SpaceType.Treasure => new Color(0.9f, 0.8f, 0.1f),
            Enums.SpaceType.Trap => new Color(0.6f, 0.2f, 0.4f),
            _ => Color.gray
        };
        
        spaceBackground.color = isVisited ? baseColor * 0.8f : baseColor;
        spaceBackground.color = isOccupied ? new Color(1f, 1f, 0.8f, 1f) : spaceBackground.color;
        
        if (spaceLabel != null)
        {
            spaceLabel.text = data.description;
        }
        
        if (spaceNumber != null)
        {
            spaceNumber.text = (index + 1).ToString();
        }
    }
}
