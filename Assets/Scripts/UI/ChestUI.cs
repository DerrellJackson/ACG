using UnityEngine;

public class ChestUI : MonoBehaviour
{
    [SerializeField] private Transform slotParent;
    [SerializeField] private GameObject slotPrefab;

    private SharedChest chest;

    public void Bind(SharedChest chest)
    {
        this.chest = chest;
        RefreshSlots();
    }

    private void RefreshSlots()
    {
        foreach (Transform child in slotParent) Destroy(child.gameObject);

        foreach (var slot in chest.ChestSlots)
        {
            var uiSlot = Instantiate(slotPrefab, slotParent);
        }
    }

    public void OnCloseButton()
    {
        chest.CloseChestUI();
    }
}