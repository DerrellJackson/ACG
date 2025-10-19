using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

/// <summary>
/// The interface for actions performed on the inventory screen.
/// Used by <see cref="InventoryItem"/> scriptable objects.
/// </summary>
public interface IItemInteraction
{
    public string ActionName { get; }
    public bool CanPerformInteraction(Inventory inventory, InventoryItem item);
    public void PerformInteraction(Inventory inventory, InventoryItem item);
}

[System.Serializable, AddTypeMenu("Drop")]
public class DropItemInteraction : IItemInteraction
{
    public string ActionName => "Drop";

    public bool CanPerformInteraction(Inventory inventory, InventoryItem item) => true;

    public void PerformInteraction(Inventory inventory, InventoryItem item)
    {
        inventory.Remove(item);
        Entity.Spawn(inventory.Runner, item.EntityPrefab, inventory.transform.position);
    }
}

[System.Serializable, AddTypeMenu("Drop Amount")]
public class DropItemAmountInteraction : IItemInteraction
{
    public int Amount = 1;
    public string ActionName => $"Drop {Amount}";

    public bool CanPerformInteraction(Inventory inventory, InventoryItem item) => inventory.Contains(item, Amount);

    public void PerformInteraction(Inventory inventory, InventoryItem item)
    {
        inventory.Remove(item, Amount);
        Entity.Spawn(inventory.Runner, item.EntityPrefab, inventory.transform.position, BeforeSpawned);

        void BeforeSpawned(NetworkRunner runner, NetworkObject obj)
        {
            obj.GetBehaviour<CollectableEntity>().Count = Amount;
        }
    }
}

[System.Serializable, AddTypeMenu("Plant")]
public class PlantItemInteraction : IItemInteraction
{
    [field: SerializeField] public Entity PlantedEntity { get; private set; }

    public string ActionName => "Plant";

    public bool CanPerformInteraction(Inventory inventory, InventoryItem item)
    {
        if (!inventory.TryGetComponent(out Character character)) return false;
        return TryFindHole(character, out _);
    }

    public void PerformInteraction(Inventory inventory, InventoryItem item)
    {
        if (inventory.TryGetBehaviour(out Character character) && TryFindHole(character, out HoleEntity hole))
        {
            inventory.Remove(item);
            Entity.Spawn(inventory.Runner, PlantedEntity, hole.transform.position);
            // inventory.Runner.Despawn(hole.Object);
            hole.GetBehaviour<AuthorityHandler>().Rpc_Despawn();
        }
    }

    bool TryFindHole(Character character, out HoleEntity hole)
    {
        var hits = Physics.OverlapSphere(character.InteractionPoint.position, character.InteractionRadius);
        foreach (var hit in hits)
        {
            hole = hit.GetComponentInParent<HoleEntity>();
            if (hole) return true;
        }
        hole = null;
        return false;
    }
}

[System.Serializable, AddTypeMenu("Place")]
public class PlaceItemInteraction : IItemInteraction
{
    [field: SerializeField] public Entity PlacedEntity { get; private set; }

    public string ActionName => "Place";

    public bool CanPerformInteraction(Inventory inventory, InventoryItem item)
    {
        if (!inventory.TryGetComponent<Character>(out _)) return false;
        return PhysicsUtil.GetAvailablePosition(inventory.transform.position, out _, 0);
    }

    public void PerformInteraction(Inventory inventory, InventoryItem item)
    {
        if (PhysicsUtil.GetAvailablePosition(inventory.transform.position, out Vector3 pos, 0))
        {
            inventory.Remove(item);
            Entity.Spawn(inventory.Runner, PlacedEntity, pos);
        }
    }
}

[System.Serializable, AddTypeMenu("Bury")]
public class BuryItemInteraction : IItemInteraction
{
    public string ActionName => "Bury";

    public bool CanPerformInteraction(Inventory inventory, InventoryItem item)
    {
        if (!inventory.TryGetComponent(out Character character)) return false;
        return TryFindHole(character, out _);
    }

    public void PerformInteraction(Inventory inventory, InventoryItem item)
    {
        if (inventory.TryGetBehaviour(out Character character) && TryFindHole(character, out HoleEntity hole))
        {
            inventory.Remove(item);
            inventory.Runner.Spawn(
                ResourcesManager.instance.buriedEntityPrefab, hole.transform.position,
                onBeforeSpawned: (runner, obj) => obj.GetBehaviour<BuriedEntity>().ItemKey = InventoryItem.GetKey(item));
            // inventory.Runner.Despawn(hole.Object);
            hole.GetBehaviour<AuthorityHandler>().Rpc_Despawn();
        }
    }

    bool TryFindHole(Character character, out HoleEntity hole)
    {
        var hits = Physics.OverlapSphere(character.InteractionPoint.position, character.InteractionRadius);
        foreach (var hit in hits)
        {
            hole = hit.GetComponentInParent<HoleEntity>();
            if (hole) return true;
        }
        hole = null;
        return false;
    }
}