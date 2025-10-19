using System;
using UnityEngine;

[Serializable]
public class LevelBase
{
    public string categoryName = "Unknown";

    public int currentXP;
    public int xpToNextLevel = 100;
    public float xpMultiplier = 1.25f;
    public int currentLevel = 1;

    public event Action<int> OnLevelUp;
    public event Action OnXPChanged;

    public void AddXP(int amount)
    {
        currentXP += amount;
        bool leveledUp = CheckLevelUp();
        OnXPChanged?.Invoke();

        if (leveledUp)
        {
            Debug.Log($"[{categoryName}] Leveled up to {currentLevel}");
        }
    }

    private bool CheckLevelUp()
    {
        bool leveledUp = false;
        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            currentLevel++;
            xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * xpMultiplier);
            leveledUp = true;
            OnLevelUp?.Invoke(currentLevel);
        }
        return leveledUp;
    }
}