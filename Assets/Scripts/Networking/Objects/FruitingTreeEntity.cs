using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public unsafe class FruitingTreeEntity : TreeEntity
{
    [field: SerializeField] public GameObject[] FruitVisuals { get; private set; }
    [field: SerializeField] public FruitingSpec FruitingSpec { get; private set; }
    [Networked, OnChangedRender(nameof(FruitGrownChanged))] public SafeByte FruitGrown { get; set; }
    [Networked] NetworkRNG* RNG { get; }
    [Networked] TickTimer FruitTimer { get; set; }

    public override void Spawned()
    {
        base.Spawned();
        *RNG = new NetworkRNG((int)Object.Id.Raw);
        SetFruitTimer();
        FruitGrownChanged();
    }

    public override void FixedUpdateNetwork()
    {
        base.FixedUpdateNetwork();
        if (FruitTimer.Expired(Runner))
        {
            FruitGrown++;
            SetFruitTimer();
        }
    }

    protected override void DropContents()
    {
        for (int i = 0; i < FruitGrown; i++)
        {
            PhysicsUtil.GetAvailablePosition(transform.position, out Vector3 dropPos);
            Spawn(FruitingSpec.Fruit.EntityPrefab, dropPos);
        }

        FruitGrown = 0;
        SetFruitTimer();
    }

    void FruitGrownChanged()
    {
        for (int i = 0; i < FruitVisuals.Length; i++)
        {
            FruitVisuals[i].SetActive(i < FruitGrown);
        }
    }

    void SetFruitTimer()
    {
        if (FruitGrown < FruitingSpec.MaxFruit)
            FruitTimer = TickTimer.CreateFromSeconds(Runner, RNG->RangeInclusive(FruitingSpec.GrowthMinInterval, FruitingSpec.GrowthMaxInterval));
        else
            FruitTimer = TickTimer.None;
    }
}
