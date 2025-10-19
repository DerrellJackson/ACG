using UnityEngine;

public class SocialXP : MonoBehaviour
{
    public LevelBase levelBase = new LevelBase();

    public void AddXP(int amount)
    {
        levelBase.AddXP(amount);
        switch (levelBase.currentLevel)
        {
            case 2: Debug.Log("Unlocked Social Emote Pack"); break;
            case 5: Debug.Log("Unlocked Group Buff"); break;
                // Add more cases as needed
        }
    }
}