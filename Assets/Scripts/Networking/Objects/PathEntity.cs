using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class PathEntity : Entity
{
    [field: SerializeField] public InventoryItem DigItem { get; private set; }
    [SerializeField] GameObject[] variants;

    [Networked] public byte Variant { get; set; }

    public override void Spawned()
    {
        base.Spawned();
        if (Object.HasStateAuthority)
        {
            Variant = (byte)Random.Range(0, variants.Length);
        }
        variants[Variant].SetActive(true);
    }

    public void Dig(Character character)
    {
        Rpc_Dig();
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    void Rpc_Dig(RpcInfo info = default)
    {
        var itemKey = InventoryItem.GetKey(DigItem);
        Runner.GetPlayerObject(info.Source).GetBehaviour<Inventory>().Rpc_AddOrDrop(itemKey, 1);
        Runner.Spawn(ResourcesManager.instance.holePrefab, transform.position);
        Runner.Despawn(Object);
    }
}
