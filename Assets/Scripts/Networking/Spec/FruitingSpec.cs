using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Spec/Fruiting")]
public class FruitingSpec : ScriptableObject
{
    [field: SerializeField] public InventoryItem Fruit { get; private set; }
    [field: SerializeField] public byte MaxFruit { get; private set; }
    [field: SerializeField] public int GrowthMinInterval { get; private set; }
    [field: SerializeField] public int GrowthMaxInterval { get; private set; }
}
