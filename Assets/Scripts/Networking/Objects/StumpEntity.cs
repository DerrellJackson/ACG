using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class StumpEntity : Entity
{
    public void DigUp()
    {
        Rpc_DigUp();
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    protected void Rpc_DigUp()
    {
        Runner.Despawn(Object);
    }
}
