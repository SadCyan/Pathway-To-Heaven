using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Core unit component. Handles stats, actions, targeting, and combat.
/// Attached to unit game objects on the board.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Unit : MonoBehaviour
{
    [Header("References")]
    public UnitData data;

    // Runtime stats
    public Enums.Team team;
    public int currentHp;
    public int level = 1;

    // Position on board grid
    public int gridX;
    public int gridY;

    // Combat state
    private int specialCooldownTimer = 0;
    private bool hasActedThisTurn = false;

    // Visual feedback
    private SpriteRenderer spriteRenderer;
    private Coroutine hpBarCoroutine;

    public event System.Action<Unit> OnUnitDied;
    public event System.Action<Unit, int, DamageType> OnDamaged;

    public enum DamageType
    {
        Physical,
        Magic,
        Heal
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Initialize();
    }

    /// <summary>
    /// Initialize or reinitialize this unit. Call after setting team/data.
    /// </summary>
    public void Initialize(UnitData data, Enums.Team team, int level = 1)
    {
        this.data = data;
        this.team = team;
        this.level = level;

        var stats = data.GetStatsAtLevel(level);
        currentHp = stats.maxHp;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = team == Enums.Team.Player ? Color.blue : Color.red;
        }

        specialCooldownTimer = 0;
        hasActedThisTurn = false;
    }

    public void Initialize()
    {
        if (data == null) return;
        var stats = data.GetStatsAtLevel(level);
        currentHp = stats.maxHp;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = team == Enums.Team.Player ? Color.blue : Color.red;
        }
        specialCooldownTimer = 0;
        hasActedThisTurn = false;
    }

    /// <summary>
    /// Reset unit state for a new turn.
    /// </summary>
    public void OnTurnStart()
    {
        hasActedThisTurn = false;
        if (specialCooldownTimer > 0) specialCooldownTimer--;
    }

    /// <summary>
    /// Whether this unit can act (alive and hasn't acted yet).
    /// </summary>
    public bool CanAct()
    {
        return currentHp > 0 && !hasActedThisTurn;
    }

    /// <summary>
    /// Check if unit is alive.
    /// </summary>
    public bool IsAlive() => currentHp > 0;

    /// <summary>
    /// Get the unit's current speed stat. Used for turn ordering.
    /// </summary>
    public int GetSpeed()
    {
        return data.GetStatsAtLevel(level).speed;
    }

    /// <summary>
    /// Get the unit's attack stat.
    /// </summary>
    public int GetAttack()
    {
        return data.GetStatsAtLevel(level).attack;
    }

    /// <summary>
    /// Get the unit's defense stat.
    /// </summary>
    public int GetDefense()
    {
        return data.GetStatsAtLevel(level).defense;
    }

    /// <summary>
    /// Get the unit's max HP.
    /// </summary>
    public int GetMaxHp()
    {
        return data.GetStatsAtLevel(level).maxHp;
    }

    /// <summary>
    /// Get the unit's range.
    /// </summary>
    public int GetRange()
    {
        return data.GetStatsAtLevel(level).range;
    }

    /// <summary>
    /// Main action for this unit's turn. Chooses target, decides ability, executes.
    /// Returns true if action was successful.
    /// </summary>
    public bool TakeAction(List<Unit> allUnits, ref System.Text.StringBuilder combatLog)
    {
        if (!CanAct()) return false;

        // Choose target based on unit's targeting preference
        Unit target = SelectTarget(allUnits);
        if (target == null || !target.IsAlive()) return false;

        // Decide whether to use special ability or basic attack
        bool useSpecial = ShouldUseSpecial(target);

        if (useSpecial && specialCooldownTimer <= 0)
        {
            ExecuteSpecial(target, ref combatLog);
            specialCooldownTimer = data.stats.abilityCooldown;
        }
        else
        {
            ExecuteBasicAttack(target, ref combatLog);
        }

        hasActedThisTurn = true;
        return true;
    }

    /// <summary>
    /// Select a target based on the unit's targeting preference.
    /// </summary>
    private Unit SelectTarget(List<Unit> allUnits)
    {
        var enemies = GetEnemies(allUnits);
        if (enemies.Count == 0) return null;

        Enums.TargetType targetPref = data.targetType;

        return targetPref switch
        {
            Enums.TargetType.Nearest => FindNearestTarget(enemies),
            Enums.TargetType.Random => enemies[Random.Range(0, enemies.Count)],
            Enums.TargetType.Frontline => FindTankiestTarget(enemies),
            Enums.TargetType.Backline => FindWeakestTarget(enemies),
            _ => FindNearestTarget(enemies)
        };
    }

    /// <summary>
    /// Execute a basic attack on the target.
    /// </summary>
    public void ExecuteBasicAttack(Unit target, ref System.Text.StringBuilder combatLog)
    {
        if (!IsInRange(target))
        {
            combatLog.AppendLine($"{data.unitName} {name} cannot reach target!");
            return;
        }

        int damage = CalculateDamage(target, 1f);
        target.TakeDamage(damage, DamageType.Physical, this);
        combatLog.AppendLine($"{data.unitName} {name} attacks {target.name} for {damage} damage!");
    }

    /// <summary>
    /// Execute a special ability on the target.
    /// </summary>
    private void ExecuteSpecial(Unit target, ref System.Text.StringBuilder combatLog)
    {
        if (!IsInRange(target))
        {
            combatLog.AppendLine($"{data.unitName} {name} cannot reach target for special!");
            return;
        }

        int damage = CalculateDamage(target, data.specialMultiplier);
        target.TakeDamage(damage, DamageType.Magic, this);
        combatLog.AppendLine($"{data.unitName} {name} uses {data.abilityName} on {target.name} for {damage} damage!");
    }

    /// <summary>
    /// Decide whether to use special ability this turn.
    /// </summary>
    private bool ShouldUseSpecial(Unit target)
    {
        if (specialCooldownTimer > 0) return false;

        // Use special if it could kill the target
        float specialDamage = GetAttack() * data.specialMultiplier;
        return specialDamage >= target.currentHp;
    }

    /// <summary>
    /// Apply damage to this unit.
    /// </summary>
    public void TakeDamage(int damage, DamageType type, Unit attacker)
    {
        int actualDamage = Mathf.Max(1, damage - GetDefense());
        currentHp -= actualDamage;

        OnDamaged?.Invoke(this, actualDamage, type);

        if (currentHp <= 0)
        {
            currentHp = 0;
            Die(attacker);
        }
    }

    /// <summary>
    /// Heal this unit.
    /// </summary>
    public int Heal(int amount, Unit healer)
    {
        int before = currentHp;
        currentHp = Mathf.Min(currentHp + amount, GetMaxHp());
        int actualHeal = currentHp - before;
        OnDamaged?.Invoke(this, actualHeal, DamageType.Heal);
        return actualHeal;
    }

    /// <summary>
    /// Unit death logic.
    /// </summary>
    private void Die(Unit killer)
    {
        OnUnitDied?.Invoke(this);
        // Visual feedback
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        }
    }

    /// <summary>
    /// Upgrade unit level.
    /// </summary>
    public void Upgrade()
    {
        level++;
        currentHp = Mathf.Min(currentHp + 10, GetMaxHp()); // Partial heal on level up
    }

    /// <summary>
    /// Set the unit's team.
    /// </summary>
    public void SetTeam(Enums.Team newTeam)
    {
        team = newTeam;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = team == Enums.Team.Player ? Color.blue : Color.red;
        }
    }

    /// <summary>
    /// Set the unit's position in world space.
    /// </summary>
    public void SetPosition(float x, float y)
    {
        transform.position = new Vector3(x, y, 0);
    }

    /// <summary>
    /// Get a display name for this unit.
    /// </summary>
    public string GetDisplayName()
    {
        return data?.unitName ?? name;
    }

    /// <summary>
    /// Get current HP as a percentage (0-1).
    /// </summary>
    public float GetHpPercentage()
    {
        if (data == null) return 1f;
        return (float)currentHp / data.GetStatsAtLevel(level).maxHp;
    }

    /// <summary>
    /// Get current HP value.
    /// </summary>
    public int GetCurrentHp()
    {
        return currentHp;
    }

    /// <summary>
    /// Reset unit state for a new turn.
    /// </summary>
    public void ResetTurn()
    {
        hasActedThisTurn = false;
        if (specialCooldownTimer > 0) specialCooldownTimer--;
    }

    #region Helper Methods

    private List<Unit> GetEnemies(List<Unit> allUnits)
    {
        var enemies = new List<Unit>();
        foreach (var u in allUnits)
        {
            if (u != this && u.team != team && u.IsAlive())
            {
                enemies.Add(u);
            }
        }
        return enemies;
    }

    private Unit FindNearestTarget(List<Unit> enemies)
    {
        Unit nearest = null;
        float nearestDist = float.MaxValue;
        foreach (var e in enemies)
        {
            float dist = GetGridDistance(e);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = e;
            }
        }
        return nearest;
    }

    private Unit FindTankiestTarget(List<Unit> enemies)
    {
        return enemies.Find(e => e.currentHp == enemies.Max(t => t.currentHp));
    }

    private Unit FindWeakestTarget(List<Unit> enemies)
    {
        return enemies.Find(e => e.currentHp == enemies.Min(t => t.currentHp));
    }

    private float GetGridDistance(Unit other)
    {
        return Mathf.Abs(gridX - other.gridX) + Mathf.Abs(gridY - other.gridY);
    }

    private bool IsInRange(Unit target)
    {
        return GetGridDistance(target) <= GetRange();
    }

    private int CalculateDamage(Unit target, float multiplier)
    {
        int baseDamage = (int)(GetAttack() * multiplier);
        return Mathf.Max(1, baseDamage - target.GetDefense());
    }

    #endregion

    private void OnDrawGizmosSelected()
    {
        // Debug: show range circle
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, GetRange());
    }
}
