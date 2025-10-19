using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShovelEquipment : Equipment<ShovelInteraction>
{
    [field: SerializeField] public LayerMask DiggableMask { get; private set; } = ~0;

    // public override Type InteractionType => typeof(ShovelInteraction);

    public override bool RequiresInteractable => false;

    protected override void OnUsed(InteractionBase usedOn)
    {
        if (usedOn == null)
        {
            var character = Runner.GetPlayerObject(Object.StateAuthority).GetBehaviour<Character>();
            Vector3 pos = character.InteractionPoint.position;
            pos.Set(Mathf.Round(pos.x), Mathf.Floor(pos.y), Mathf.Round(pos.z));

            Vector3 p0 = pos + new Vector3(+0.5f, 0.5f, +0.5f);
            Vector3 p1 = pos + new Vector3(-0.5f, 0.5f, +0.5f);
            Vector3 p2 = pos + new Vector3(-0.5f, 0.5f, -0.5f);
            Vector3 p3 = pos + new Vector3(+0.5f, 0.5f, -0.5f);

            Vector3 d0 = new(-1, -0.5f, -1);
            Vector3 d1 = new(+1, -0.5f, -1);
            Vector3 d2 = new(+1, -0.5f, +1);
            Vector3 d3 = new(-1, -0.5f, +1);

            float len = 1.51f;

            if (!Physics.Raycast(p0, d0, out RaycastHit h0, len, DiggableMask)) return;
            if (!Physics.Raycast(p1, d1, out RaycastHit h1, len, DiggableMask)) return;
            if (!Physics.Raycast(p2, d2, out RaycastHit h2, len, DiggableMask)) return;
            if (!Physics.Raycast(p3, d3, out RaycastHit h3, len, DiggableMask)) return;

            if (h0.point.y != h1.point.y) return;
            if (h2.point.y != h3.point.y) return;
            if (h0.point.y != h2.point.y) return;
            if (Mathf.Abs(h0.point.y - pos.y) > 0.1f) return;

            Entity.Spawn(Runner, ResourcesManager.instance.holePrefab, pos);
        }
    }
}
