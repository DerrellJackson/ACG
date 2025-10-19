using UnityEngine;

public class XPManager : MonoBehaviour
{
    public static XPManager instance;

    private void Awake()
    {
        instance = this;
    }

    public void GiveXP(Character target, XPType type, int amount)
    {
        target.playerLevel.AddXP(type, amount);
    }
}