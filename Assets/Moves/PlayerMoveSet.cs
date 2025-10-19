using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveSet : MonoBehaviour
{
    //if this script does not work on the player attach it to the InterfaceManager. Be sure to fix the playerLevel, define the playerRace through the characterVisual, and make a UI for this.

    [Header("Move Pool")]
    public List<CombatMove> allUnlockedMoves = new List<CombatMove>();

    [Header("Selected Moves")]
    public List<CombatMove> selectedMoves = new List<CombatMove>();

    [Header("Player Info")]
    public int playerLevel;
    public CombatMove.Race playerRace;

    public int maxSelectedMoves = 6;

    public void SelectMove(CombatMove move)
    {
        if (!move.CanUse(playerLevel)) return;
        if (!move.IsRaceAllowed(playerRace)) return;
        if (!allUnlockedMoves.Contains(move)) return;
        if (selectedMoves.Contains(move)) return;
        if (selectedMoves.Count >= maxSelectedMoves) return;

        selectedMoves.Add(move);
    }

    public void DeselectMove(CombatMove move)
    {
        if (selectedMoves.Contains(move))
            selectedMoves.Remove(move);
    }

    public bool CanUseMove(CombatMove move)
    {
        return selectedMoves.Contains(move);
    }

    public List<CombatMove> GetAvailableMoves()
    {
        List<CombatMove> available = new List<CombatMove>();
        foreach (var move in allUnlockedMoves)
        {
            if (move.CanUse(playerLevel) && move.IsRaceAllowed(playerRace))
                available.Add(move);
        }
        return available;
    }
}