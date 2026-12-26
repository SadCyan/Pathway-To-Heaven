using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Visual HP bar that appears above a unit. Auto-creates UI if not provided.
/// </summary>
public class UnitHPBar : MonoBehaviour
{
    [SerializeField] private Image hpBarFill;
    [SerializeField] private GameObject hpBarPanel;

    private Unit unit;
    private RectTransform rectTransform;

    private void Awake()
    {
        unit = GetComponent<Unit>();
        if (unit == null) unit = GetComponentInParent<Unit>();

        if (hpBarPanel == null)
        {
            CreateHPBar();
        }

        rectTransform = hpBarPanel.GetComponent<RectTransform>();

        if (unit != null)
        {
            unit.OnDamaged += OnUnitDamaged;
            UpdateHPBar();
        }
    }

    private void OnDestroy()
    {
        if (unit != null) unit.OnDamaged -= OnUnitDamaged;
    }

    private void CreateHPBar()
    {
        // Create UI panel
        GameObject panel = new GameObject("HPBar");
        panel.transform.SetParent(transform, false);
        panel.layer = LayerMask.NameToLayer("UI");

        // Position above unit
        var rt = panel.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(60, 8);
        rt.anchoredPosition = new Vector2(0, 0.6f);

        // Image background
        var bg = new GameObject("Background");
        bg.transform.SetParent(rt);
        var bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0, 0, 0, 0.6f);
        bg.AddComponent<RectTransform>().sizeDelta = new Vector2(60, 8);

        // HP fill
        var fillGo = new GameObject("Fill");
        fillGo.transform.SetParent(rt);
        hpBarFill = fillGo.AddComponent<Image>();
        hpBarFill.color = Color.green;
        hpBarFill.fillMethod = Image.FillMethod.Horizontal;
        hpBarFill.fillOrigin = 0; // Fill from left
        hpBarFill.fillAmount = 1f;
        var fillRT = fillGo.AddComponent<RectTransform>();
        fillRT.sizeDelta = new Vector2(58, 6);
        fillRT.anchoredPosition = new Vector2(0, 0);

        hpBarPanel = panel;
    }

    private void OnUnitDamaged(Unit u, int amount, Unit.DamageType type)
    {
        UpdateHPBar();
    }

    private void UpdateHPBar()
    {
        if (unit == null || hpBarFill == null || !unit.IsAlive()) return;

        float hpPercent = (float)unit.currentHp / unit.GetMaxHp();
        hpBarFill.fillAmount = hpPercent;

        // Color changes based on HP
        if (hpPercent > 0.6f)
            hpBarFill.color = Color.green;
        else if (hpPercent > 0.3f)
            hpBarFill.color = Color.yellow;
        else
            hpBarFill.color = Color.red;
    }
}
