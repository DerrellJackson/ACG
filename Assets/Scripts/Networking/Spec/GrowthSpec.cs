using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Spec/Growth")]
public class GrowthSpec : ScriptableObject
{
    [field: SerializeField] public int GrowthMinInterval { get; private set; }
    [field: SerializeField] public int GrowthMaxInterval { get; private set; }
    [field: SerializeField, Range(byte.MinValue, byte.MaxValue)] public byte MaxAge { get; private set; }
    [field: SerializeField, Range(sbyte.MinValue, sbyte.MaxValue)] public sbyte MinHealthyHydration { get; private set; }
    [field: SerializeField, Range(sbyte.MinValue, sbyte.MaxValue)] public sbyte MaxHealthyHydration { get; private set; }
    [field: SerializeField, Range(byte.MinValue, byte.MaxValue)] public byte MaxDamage { get; private set; }
    [field: SerializeField] public Entity GrownEntity { get; private set; }
    [field: SerializeField] public Entity WitheredEntity { get; private set; }
}
