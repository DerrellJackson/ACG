using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Data used by <see cref="Equipment"/> 
/// </summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Equipment Data")]
public class EquipmentData : ScriptableObject
{
    /// <summary>
    /// Sprite to be displayed on the equipment wheel.
    /// </summary>
    [field: SerializeField] public Sprite Icon { get; private set; }
    
    /// <summary>
    /// Fallback animation if one is not provided by an interaction.
    /// </summary>
    [field: SerializeField] public AnimationResponse AnimationResponse { get; private set; }
    
    /// <summary>
    /// An animation to play on the upper body while equipped.
    /// Will be ignored if empty.
    /// </summary>
    [field: SerializeField] public string IdleAnimation { get; private set; }
}
