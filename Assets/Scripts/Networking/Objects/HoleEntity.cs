using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class HoleEntity : Entity
{
    public void Fill()
    {
        Rpc_Fill();
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void Rpc_Fill()
    {
        Runner.Despawn(Object);
    }
}
