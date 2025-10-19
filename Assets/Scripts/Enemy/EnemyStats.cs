using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyStats
{
    public string enemyName;
    public int enemyLevel;
    public float maxHealth = 100;
    public float currentHealth = 100;

    public int speed = 10;
    public int accuracy = 80;
    public int evasion = 20;

    public float damageMultiplier = 1f;
    public float defenseMultiplier = 1f;

    public Entity deadEnemy;
    public Sprite enemyIcon;
    public bool isBoss;

    public void ApplyDamage(float baseDamage)
    {
        float mitigated = baseDamage * (1f - defenseMultiplier);
        currentHealth -= Mathf.RoundToInt(mitigated);
        currentHealth = Mathf.Max(currentHealth, 0);
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    public bool IsKO => currentHealth <= 0;

}
