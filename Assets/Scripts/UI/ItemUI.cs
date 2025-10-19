using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    public TMP_Text itemNameText;
    public TMP_Text amountText;
    public Image itemIcon;
    public Button button;

    protected InventoryItem item;

    public virtual void Init(Inventory.SlotData data, bool interactable)
    {
        item = data.Item;
        itemIcon.sprite = data.Item.Icon;
        itemNameText.text = data.Item.DisplayName;
        amountText.text = data.Count == 1 ? "" : $"x{data.Count}";
        button.interactable = interactable;
    }

    public virtual void Press()
    {
        UIScreen.activeScreen.GetComponent<InventoryHandler>().TriggerContextMenu(item);
    }
}
