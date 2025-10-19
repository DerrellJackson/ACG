using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Race")]

public class RaceSO : ScriptableObject
{
    /// <summary>
    /// Icon to display on the Character Menu
    /// </summary>
    [field: SerializeField] public Sprite RaceIcon { get; private set; }
    /// <summary>
    /// Icon to display on the Character Menu
    /// </summary>
    [field: SerializeField] public Color CombatMenuColor { get; private set; }
    /// <summary>
    /// Name to display on the Character Menu
    /// </summary>
    [field: SerializeField] public string RaceName { get; private set; }
    /// <summary>
    /// How much health does the Character start at?
    /// </summary>
    [field: SerializeField] public int StartingHealth { get; private set; }
    /// <summary>
    /// How much Damage does the Character start at?
    /// </summary>
    [field: SerializeField] public byte StartingDamage { get; private set; }
    /// <summary>
    /// How much Defence does the Character start at?
    /// </summary>
    [field: SerializeField] public byte StartingDefence { get; private set; }
    /// <summary>
    /// How much Speed does the Character start at?
    /// </summary>
    [field: SerializeField] public byte StartingAttackSpeed { get; private set; }
    /// <summary>
    /// How fast does the character walk?
    /// </summary>
    [field: SerializeField] public byte StartingMovementSpeed { get; private set; }
    /// <summary>
    /// How Accurate is the character?
    /// //Note: Accuracy should be around 0 to start as this will be added onto a current attacks accuracy
    /// </summary>
    [field: SerializeField] public sbyte StartingAccuracy { get; private set; }
    /// <summary>
    /// How much does the character evade attacks? This will add to the enemies Accuracy
    /// </summary>
    [field: SerializeField] public sbyte StartingEvasion { get; private set; }
}
