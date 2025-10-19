using Fusion;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryHandler : MonoBehaviour
{
    public UIScreen screen;
    public InventorySlotUI[] inventorySlots;

    public GameObject contextMenu;
    public Button[] buttons;

    public enum ContextState { Use, Sell, Buy }
    public ContextState contextState;

    Inventory inventory = null;
    InventoryItem activeItemContext = null;

    public void PopulateSlots(ContextState context, Inventory inventory)
    {
        contextState = context;
        this.inventory = inventory;
        int i = 0;
        foreach (Inventory.SlotData data in inventory.EnumerateSlots())
        {
            AddItem(data, i);
            i++;
        }
        
        for (; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i].heldItem != null)
            {
                Destroy(inventorySlots[i].heldItem.gameObject);
                inventorySlots[i].heldItem = null;
            }
        }
    }

    void Repopulate()
    {
        Debug.Log("repopulate");
        PopulateSlots(contextState, inventory);
    }

    public void AddItem(Inventory.SlotData data, int slotIndex)
    {
        if (inventorySlots[slotIndex].heldItem == null)
        {
            ItemUI itemUI = Instantiate(ResourcesManager.instance.itemUIPrefab, inventorySlots[slotIndex].transform);
            inventorySlots[slotIndex].heldItem = itemUI;
        }

        bool interactable = contextState switch
        {
            ContextState.Sell => data.Item.SellValue > 0,
            ContextState.Buy => data.Item.BuyValue > 0,
            _ => true
        };
        inventorySlots[slotIndex].heldItem.Init(data, interactable);
    }

    public void TriggerContextMenu(InventoryItem itemContext = null)
    {
        if (activeItemContext == itemContext)
        {
            CloseContextMenu();
        }
        else
        {
            activeItemContext = itemContext;
            contextMenu.SetActive(true);
            contextMenu.transform.position = Input.mousePosition;
            if (itemContext != null)
            {
                //need to set buttons active based on context from the item
                SetContextMenuButtons(itemContext);
            }
        }
    }

    void CloseContextMenu()
    {
        activeItemContext = null;
        contextMenu.SetActive(false);
    }

    public void CloseScreen()
    {
        CloseContextMenu();
        UIScreen.activeScreen.Back();
    }

    public void FocusFirstElement()
    {
        EventSystem.current.SetSelectedGameObject(screen.GetComponentInChildren<Button>().gameObject);
    }

    void SetContextMenuButtons(InventoryItem itemContext)
    {
        int i;
        for (i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            button.onClick.RemoveAllListeners();
            button.gameObject.SetActive(false);
        }
        
        switch (contextState)
        {
            case ContextState.Use:
                {
                    for (i = 0; i < itemContext.Interactions.Length; i++)
                    {
                        IItemInteraction interaction = itemContext.Interactions[i];
                        Button button = buttons[i];
                        button.gameObject.SetActive(true);
                        button.interactable = interaction.CanPerformInteraction(inventory, itemContext);
                        button.onClick.AddListener(() =>
                        {
                            interaction.PerformInteraction(inventory, itemContext);
                            CloseContextMenu();
                            UIScreen.activeScreen.Back();
                        });
                        button.GetComponentInChildren<TMP_Text>().text = interaction.ActionName;
                    }
                }
                break;

            case ContextState.Sell:
                {
                    // inventory is character
                    Button button = buttons[0];
                    button.gameObject.SetActive(true);
                    button.interactable = true;
                    button.onClick.AddListener(() => 
                    {
                        inventory.Remove(itemContext);
                        inventory.Rpc_AddOrDrop(InventoryItem.GetKey(ResourcesManager.instance.moneyItem), (int)itemContext.SellValue);
                        // InterfaceManager.instance.PrintCurrency(inventory);
                        Debug.Log("sold");
                        Repopulate();
                        if (!inventory.Contains(activeItemContext)) CloseContextMenu();
                    });
                    button.GetComponentInChildren<TMP_Text>().text = $"Sell ({itemContext.SellValue})";
                }
                break;

            case ContextState.Buy:
                {
                    // inventory is shop npc
                    Button button = buttons[0];
                    button.gameObject.SetActive(true);

                    Character character = inventory.Runner.GetPlayerObject(inventory.Runner.LocalPlayer).GetBehaviour<Character>();
                    Inventory characterInventory = character.GetBehaviour<Inventory>();

                    button.interactable = EvaluateInteractable();
                    button.onClick.AddListener(() => 
                    {
                        characterInventory.Rpc_AddOrDrop(InventoryItem.GetKey(itemContext), 1);
                        // character.Currency -= itemContext.BuyValue;
                        characterInventory.Remove(ResourcesManager.instance.moneyItem, (int)itemContext.BuyValue);
                        // InterfaceManager.instance.PrintCurrency(inventory);
                        button.interactable = EvaluateInteractable();
                    }
                    );
                    button.GetComponentInChildren<TMP_Text>().text = $"Buy ({itemContext.BuyValue})";

                    bool EvaluateInteractable() => characterInventory.Currency >= itemContext.BuyValue;
                }
                break;
        }
    }
}
