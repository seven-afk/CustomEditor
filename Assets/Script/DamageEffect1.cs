using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DamageEffect1 : EffectBase
{
    [SerializeField] public int damageAmount = 10; // Example damage amount
    List<GameObject> affectedObjects = new List<GameObject>(); // List to keep track of affected objects

    [SerializeField] string effectName = "DamageEffect1"; // Name of the effect

    public override void ApplyEffect()
    {
        // Implement the damage effect logic here
        Debug.Log("Damage effect applied!");
    }
}
