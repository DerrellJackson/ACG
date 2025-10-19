using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoveSelectionUI : MonoBehaviour
{
    public PlayerMoveSet playerMoveSet;
    public Transform availableMoveContainer;
    public Transform selectedMoveContainer;
    public GameObject moveButtonPrefab;

    void Start()
    {
        PopulateAvailableMoves();
        PopulateSelectedMoves();
    }

    void PopulateAvailableMoves()
    {
        foreach (Transform child in availableMoveContainer)
            Destroy(child.gameObject);

        var availableMoves = playerMoveSet.GetAvailableMoves();
        foreach (var move in availableMoves)
        {
            GameObject buttonObj = Instantiate(moveButtonPrefab, availableMoveContainer);
            buttonObj.GetComponentInChildren<Text>().text = move.moveName;
            buttonObj.GetComponent<Button>().onClick.AddListener(() => TrySelectMove(move));
        }
    }

    void PopulateSelectedMoves()
    {
        foreach (Transform child in selectedMoveContainer)
            Destroy(child.gameObject);

        foreach (var move in playerMoveSet.selectedMoves)
        {
            GameObject buttonObj = Instantiate(moveButtonPrefab, selectedMoveContainer);
            buttonObj.GetComponentInChildren<Text>().text = move.moveName;
            buttonObj.GetComponent<Button>().onClick.AddListener(() => DeselectMove(move));
        }
    }

    void TrySelectMove(CombatMove move)
    {
        playerMoveSet.SelectMove(move);
        PopulateAvailableMoves();
        PopulateSelectedMoves();
    }

    void DeselectMove(CombatMove move)
    {
        playerMoveSet.DeselectMove(move);
        PopulateAvailableMoves();
        PopulateSelectedMoves();
    }

    //I still need to define this in the InterfaceManager
    //public void ShowTooltip(CombatMove move)
    //{
    //    moveDetailPanel.SetActive(true);
    //    moveName.text = move.moveName;
    //    description.text = move.description;
    //    moveType.text = move.type.ToString();
    //}
}