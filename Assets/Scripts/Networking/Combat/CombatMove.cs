using UnityEngine;

[CreateAssetMenu(fileName = "NewCombatMove", menuName = "Combat/Move")]
public class CombatMove : ScriptableObject
{
    public string moveName;
    public string description;
    public MoveType type;
    public Target targets;

    [Header("Stat Modifiers")]
    public float baseDamage;
    public int healAmount;
    public int evasionBoost;
    public float defenseBoost;
    public int attackSpeedBoost;

    [Header("Usage Requirements")]
    public int requiredLevel;
    public bool isUnlockedByDefault;
    public Race allowedRaces;

    [Header("Visuals")]
    public Color buttonColor = Color.white;
    
    [System.Flags]
    public enum Race
    {
        None = 0,
        Human = 1 << 0,
        Elf = 1 << 1,
        Goblin = 1 << 2,
        Dwarf = 1 << 3,
        Vampire = 1 << 4,
        Ghost = 1 << 5,
        Merling = 1 << 6
    }

    [System.Flags]
    public enum MoveType
    {
        None = 0,
        Offensive = 1 << 0,
        Defensive = 1 << 2,
        Healing = 1 << 3,
        Utility = 1 << 4
    }

    [System.Flags]
    public enum Target
    {
        None = 0,
        Self = 1 << 0,
        SelfEnemy = 1 << 2,
        PlayerFromEnemy = 1 << 3,
        EnemyFromPlayer = 1 << 4
    }

    public bool CanUse(int playerLevel)
    {
        return playerLevel >= requiredLevel;
    }
    public bool IsRaceAllowed(Race playerRace)
    {
        return (allowedRaces & playerRace) != 0;
    }

    public void ApplyMoveOnCorrectEntity(Enemy enemy, Character player)
    {
        if ((targets & Target.Self) != 0)
        {
            ApplyMoveOnSelf(player, player);
        }

        if((targets & Target.SelfEnemy) != 0)
        {
            ApplyMoveOnSelfEnemy(enemy, enemy);
        }

        if ((targets & Target.PlayerFromEnemy) != 0)
        {
            ApplyMoveOnPlayer(player, enemy);
        }

        if((targets & Target.EnemyFromPlayer) != 0)
        {
            ApplyMoveOnEnemy(enemy, player);
        }
    }

    public void ApplyMoveOnEnemy(Enemy target, Character user)
    {
        if ((type & MoveType.Offensive) != 0)
        {
            float damage = Mathf.Max(0, baseDamage + user.Damage - target.stats.defenseMultiplier);
            target.stats.currentHealth -= damage;
        }

        if ((type & MoveType.Defensive) != 0)
        {
            target.stats.defenseMultiplier -= Mathf.RoundToInt(defenseBoost);
        }

        if ((type & MoveType.Healing) != 0)
        {
            target.stats.currentHealth -= healAmount;
        }

        if ((type & MoveType.Utility) != 0)
        {
            target.stats.evasion -= evasionBoost;
            target.stats.speed -= attackSpeedBoost;
        }
    }

    public void ApplyMoveOnPlayer(Character target, Enemy user)
    {
        if ((type & MoveType.Offensive) != 0)
        {
            float damage = Mathf.Max(0, baseDamage + user.stats.damageMultiplier - target.Defense);
            target.currentHealth -= damage;
        }

        if ((type & MoveType.Defensive) != 0)
        {
            target.Defense -= Mathf.RoundToInt(defenseBoost);
        }

        if ((type & MoveType.Healing) != 0)
        {
            target.currentHealth -= healAmount;
        }

        if ((type & MoveType.Utility) != 0)
        {
            target.Evasion -= evasionBoost;
            target.Speed -= attackSpeedBoost;
        }
    }
    public void ApplyMoveOnSelf(Character target, Character user)
    {
        if ((type & MoveType.Offensive) != 0)
        {
            float damage = Mathf.Max(0, baseDamage + user.Damage - target.Defense);
            target.currentHealth -= damage;
        }

        if ((type & MoveType.Defensive) != 0)
        {
            target.Defense += Mathf.RoundToInt(defenseBoost);
        }

        if ((type & MoveType.Healing) != 0)
        {
            target.currentHealth += healAmount;
        }

        if ((type & MoveType.Utility) != 0)
        {
            target.Evasion += evasionBoost;
            target.Speed += attackSpeedBoost;
        }
    }
    public void ApplyMoveOnSelfEnemy(Enemy target, Enemy user)
    {
        if ((type & MoveType.Offensive) != 0)
        {
            float damage = Mathf.Max(0, baseDamage + user.stats.damageMultiplier - target.stats.defenseMultiplier);
            target.stats.currentHealth -= damage;
        }

        if ((type & MoveType.Defensive) != 0)
        {
            target.stats.defenseMultiplier += Mathf.RoundToInt(defenseBoost);
        }

        if ((type & MoveType.Healing) != 0)
        {
            target.stats.currentHealth += healAmount;
        }

        if ((type & MoveType.Utility) != 0)
        {
            target.stats.evasion += evasionBoost;
            target.stats.speed += attackSpeedBoost;
        }
    }
}