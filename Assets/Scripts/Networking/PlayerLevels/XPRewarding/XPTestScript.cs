using UnityEngine;

public class XPTestScript : MonoBehaviour
{
    [SerializeField] private XPManager xpManager;

    [Header("XP Settings")]
     private XPType xpType = XPType.Social;
     private XPType xpType2 = XPType.Medical;
     private XPType xpType3 = XPType.Hunting;
    [SerializeField] private int xpAmount = 10;

    [Header("Target")]
    [SerializeField] private Character targetCharacter; // Assign via inspector or dynamically

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) // Interact key
        {
            GrantXPOnInteract();
        }
        if (Input.GetKeyDown(KeyCode.R)) // Interact key
        {
            GrantOtherXPOnInteract();
        }
        if (Input.GetKeyDown(KeyCode.T)) // Interact key
        {
            GrantOtherOtherXPOnInteract();
        }
    }

    private void GrantXPOnInteract()
    {
        if (targetCharacter == null || xpManager == null)
        {
            Debug.LogWarning("Missing targetCharacter or XPManager reference.");
            return;
        }

        xpManager.GiveXP(targetCharacter, xpType, xpAmount);
        Debug.Log($"Granted {xpAmount} XP to {xpType} for {targetCharacter.name}");
    }
    private void GrantOtherXPOnInteract()
    {
        if (targetCharacter == null || xpManager == null)
        {
            Debug.LogWarning("Missing targetCharacter or XPManager reference.");
            return;
        }

        xpManager.GiveXP(targetCharacter, xpType2, xpAmount);
        Debug.Log($"Granted {xpAmount} XP to {xpType2} for {targetCharacter.name}");
    }
    private void GrantOtherOtherXPOnInteract()
    {
        if (targetCharacter == null || xpManager == null)
        {
            Debug.LogWarning("Missing targetCharacter or XPManager reference.");
            return;
        }

        xpManager.GiveXP(targetCharacter, xpType3, xpAmount);
        Debug.Log($"Granted {xpAmount} XP to {xpType3} for {targetCharacter.name}");
    }
}