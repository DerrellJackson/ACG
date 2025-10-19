using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

/// <summary>
/// A networked chest that stores shared items and optionally displays them in the world.
/// Players can interact to open the chest UI.
/// </summary>
public class SharedChest : NetworkBehaviour
{
    [Header("Chest Settings")]
    [SerializeField] private bool showItemsInWorld = false;
    [SerializeField, Range(1, 32)] private byte capacity = 16;

    [Header("Display Points")]
    [SerializeField] private Transform[] displayPoints;

    [Header("UI")]
    [SerializeField] private GameObject chestUIPrefab;

    [Networked, Capacity(32)]
    public NetworkLinkedList<InventorySlot> ChestSlots => default;

    public event System.Action<InventoryItem> OnItemAdded;
    public event System.Action<InventoryItem> OnItemRemoved;

    private GameObject activeUIInstance;

    public override void Spawned()
    {
        if (showItemsInWorld)
        {
            UpdateWorldDisplay();
        }
    }

    public void TryAdd(InventoryItem item, int count)
    {
        if (count <= 0 || item == null) return;

        for (int i = 0; i < ChestSlots.Count; i++)
        {
            var slot = ChestSlots.Get(i);
            if (slot.IsItem(item) && slot.Count < item.MaxStackSize)
            {
                byte amt = (byte)Mathf.Min(count, item.MaxStackSize - slot.Count);
                slot.Count += amt;
                ChestSlots.Set(i, slot);
                count -= amt;
                OnItemAdded?.Invoke(item);
                if (count <= 0)
                {
                    if (showItemsInWorld) UpdateWorldDisplay();
                    return;
                }
            }
        }

        while (count > 0 && ChestSlots.Count < capacity)
        {
            byte amt = (byte)Mathf.Min(count, item.MaxStackSize);
            ChestSlots.Add(InventorySlot.Create(item, amt));
            count -= amt;
            OnItemAdded?.Invoke(item);
        }

        if (showItemsInWorld) UpdateWorldDisplay();
    }

    public void Remove(InventoryItem item, int count)
    {
        if (count <= 0 || item == null) return;

        for (int i = ChestSlots.Count - 1; i >= 0; i--)
        {
            var slot = ChestSlots.Get(i);
            if (slot.IsItem(item))
            {
                byte deduction = (byte)Mathf.Min(count, slot.Count);
                slot.Count -= deduction;
                count -= deduction;

                if (slot.Count == 0)
                    ChestSlots.Remove(slot);
                else
                    ChestSlots.Set(i, slot);

                OnItemRemoved?.Invoke(item);
                if (count <= 0) break;
            }
        }

        if (showItemsInWorld) UpdateWorldDisplay();
    }

    private void UpdateWorldDisplay()
    {
        foreach (Transform point in displayPoints)
        {
            foreach (Transform child in point)
            {
                Destroy(child.gameObject);
            }
        }

        int index = 0;
        foreach (var slot in ChestSlots)
        {
            if (index >= displayPoints.Length) break;

            InventoryItem item = slot.GetItem();
            if (item?.EntityPrefab == null) continue;

            GameObject visual = Instantiate(item.EntityPrefab.gameObject, displayPoints[index].position, Quaternion.identity, displayPoints[index]);

            // Disable interaction logic
            var collectable = visual.GetComponent<CollectableEntity>();
            if (collectable != null) collectable.enabled = false;

            // Disable colliders
            foreach (var col in visual.GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }

            // Optional: assign to non-interactive layer
            visual.layer = LayerMask.NameToLayer("ChestDisplay");

            index++;
        }
    }

    // Called by player interaction system
    public void Interact(PlayerRef player)
    {
        if (player == Runner.LocalPlayer)
        {
            OpenChestUI();
        }
    }

    private void OpenChestUI()
    {
        if (activeUIInstance != null) return;

        activeUIInstance = Instantiate(chestUIPrefab, InterfaceManager.instance.worldCanvas.transform);
        var chestUI = activeUIInstance.GetComponent<ChestUI>();
        chestUI.Bind(this);
    }

    public void CloseChestUI()
    {
        if (activeUIInstance != null)
        {
            Destroy(activeUIInstance);
            activeUIInstance = null;
        }
    }
}