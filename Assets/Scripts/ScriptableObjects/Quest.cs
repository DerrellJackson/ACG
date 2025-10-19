using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Simple representation of a quest which is fulfilled by collecting a specific item.
/// Quests are displayed on the right side of the inventory screen.
/// </summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Quest")]
public class Quest : ScriptableObject
{
    /// <summary>
    /// Description shown on the inventory screen.
    /// </summary>
    [field: SerializeField] public string DisplayText { get; private set; }
    /// <summary>
    /// Item required to be collected for quest completion.
    /// </summary>
    [field: SerializeField] public InventoryItem QuestItem { get; private set; }
}
