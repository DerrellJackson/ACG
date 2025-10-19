using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyEntity : Entity
{
   // [Networked] EnemyStats stats { get; set; }
   // [field: SerializeField] public EnemyStats EnemyStats { get; private set; }
    //[Networked, OnChangedRender(nameof(DeathState))] public SafeByte Death { get; set; }

    public override void Spawned()
    {
        base.Spawned();
        SetStats();
    }
    void SetStats()
    {
     //   stats = EnemyStats;
    }
}
