using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Contains data describing what animation to play and when to perform an action.
/// Used by <see cref="InteractionBase"/> and <see cref="EquipmentData"/> 
/// </summary>
[CreateAssetMenu(menuName = "ScriptableObjects/Animation Response")]
public class AnimationResponse : ScriptableObject
{
    /// <summary>
    /// The name of the animator state to be played.
    /// </summary>
    [field: SerializeField] public string Animation { get; private set; }

    /// <summary>
    /// How many seconds the animation takes to finish.
    /// </summary>
    [field: SerializeField] public float AnimationDuration { get; private set; }

    /// <summary>
    /// How many seconds after starting the animation until an action should be performed.
    /// </summary>
    [field: SerializeField] public float ActionDelay { get; private set; }
}
