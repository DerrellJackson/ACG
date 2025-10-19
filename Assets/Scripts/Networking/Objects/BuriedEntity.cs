using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class BuriedEntity : Entity
{
    [Networked] public short ItemKey { get; set; } = -1;

    public void Dig()
    {
        Rpc_Dig();
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    void Rpc_Dig(RpcInfo info = default)
    {
        var collector = Runner.GetPlayerObject(info.Source).GetBehaviour<Inventory>();
        collector.Rpc_AddOrDrop(ItemKey, 1);
        Spawn(ResourcesManager.instance.holePrefab, transform.position);
        Runner.Despawn(Object);
    }
}
