using UnityEngine;
using Fusion;
using System.Collections.Generic;

public class CombatTurnManager : NetworkBehaviour
{
    [Networked] public int CurrentTurnIndex { get; set; }
    [Networked] public bool IsCombatActive { get; set; }

    public List<PlayerRef> combatants = new();
    public NetworkButtons playerInput;

    public override void Spawned()
    {
        if (Object.HasStateAuthority)
        {
            CurrentTurnIndex = 0;
            IsCombatActive = true;
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!IsCombatActive || combatants.Count == 0) return;

        var current = combatants[CurrentTurnIndex];
 

    }

    private void AdvanceTurn()
    {
        CurrentTurnIndex = (CurrentTurnIndex + 1) % combatants.Count;
    }


}