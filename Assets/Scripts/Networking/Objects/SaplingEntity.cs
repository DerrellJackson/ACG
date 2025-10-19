using System;
using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public unsafe class SaplingEntity : Entity
{
    [field: SerializeField] public GrowthSpec GrowthSpec { get; private set; }
    [field: SerializeField] public GameObject DryVisual { get; private set; }
    [field: SerializeField] public GameObject DampVisual { get; private set; }
    [field: SerializeField] public GameObject WetVisual { get; private set; }

    [Networked] NetworkRNG* RNG { get; }
    [Networked] TickTimer GrowthTimer { get; set; }

    [Networked] public SafeByte Age { get; set; }
    [Networked, OnChangedRender(nameof(HydrationChanged))] public SafeSByte Hydration { get; set; }

    public override void Spawned()
    {
        base.Spawned();
        *RNG = new NetworkRNG((int)Object.Id.Raw);
        SetGrowthTimer();
    }

    private void HydrationChanged(NetworkBehaviourBuffer previous)
    {
        var prevValue = GetPropertyReader<SafeSByte>(nameof(Hydration)).Read(previous);

        (prevValue switch
        {
            { Value: var v } when v < GrowthSpec.MinHealthyHydration => DryVisual,
            { Value: var v } when v > GrowthSpec.MaxHealthyHydration => WetVisual,
            _ => DampVisual
        }).SetActive(false);
        (Hydration switch
        {
            { Value: var v } when v < GrowthSpec.MinHealthyHydration => DryVisual,
            { Value: var v } when v > GrowthSpec.MaxHealthyHydration => WetVisual,
            _ => DampVisual
        }).SetActive(true);
    }

    [Networked] public SafeByte Damage { get; set; }

    public void Dig()
    {
        Debug.LogWarning("TODO");
    }

    public void Water()
    {
        Rpc_Water();
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    void Rpc_Water()
    {
        Hydration++;
    }

    public override void FixedUpdateNetwork()
    {
        if (GrowthTimer.Expired(Runner))
        {
            if (Hydration >= GrowthSpec.MinHealthyHydration && Hydration <= GrowthSpec.MaxHealthyHydration)
            {
                Age++;
                Hydration--;
                if (Age >= GrowthSpec.MaxAge)
                {
                    Spawn(GrowthSpec.GrownEntity, transform.position);
                    Runner.Despawn(Object);
                    return;
                }
            }
            else
            {
                Damage++;
                Hydration--;
                if (Damage >= GrowthSpec.MaxDamage)
                {
                    if (GrowthSpec.WitheredEntity) Spawn(GrowthSpec.WitheredEntity, transform.position);
                    Runner.Despawn(Object);
                    return;
                }
            }

            SetGrowthTimer();
        }
    }

    void SetGrowthTimer()
    {
        GrowthTimer = TickTimer.CreateFromSeconds(Runner, RNG->RangeInclusive(GrowthSpec.GrowthMinInterval, GrowthSpec.GrowthMaxInterval));
    }
}
