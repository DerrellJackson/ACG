using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class TreeEntity : Entity
{
    [field: SerializeField] public Entity StumpPrefab { get; private set; }
    [field: SerializeField] public InventoryItem DugUpItem { get; private set; }

    public void Chop()
    {
        Rpc_Chop();
    }

    public void Shake()
    {
        Rpc_Shake();
    }

    public void DigUp()
    {
        if (!DugUpItem)
        {
            Debug.LogWarning($"{this} has no assigned item to be dug up", gameObject);
            return;
        }
        Rpc_DigUp();
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    protected void Rpc_Chop()
    {
        Debug.Log("Rpc_Chop");
        Spawn(StumpPrefab, transform.position);
        PhysicsUtil.GetAvailablePosition(transform.position, out Vector3 dropPos);
        Spawn(ResourcesManager.instance.logsEntity, dropPos);
        DropContents();
        Runner.Despawn(Object);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    protected void Rpc_Shake()
    {
        DropContents();
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    protected void Rpc_DigUp(RpcInfo info = default)
    {
        if (Runner.GetPlayerObject(info.Source).TryGetBehaviour(out Inventory inv))
        {
            inv.Rpc_AddOrDrop(InventoryItem.GetKey(DugUpItem), 1);
            Runner.Despawn(Object);
        }
    }

    protected virtual void DropContents()
    {
        
    }
}
