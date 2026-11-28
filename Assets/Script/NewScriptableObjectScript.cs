using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewScriptableObjectScript", menuName = "Scriptable Objects/NewScriptableObjectScript")]
public class NewScriptableObjectScript : ScriptableObject
{
    [SerializeReference] public List<EffectBase> effect = new List<EffectBase>(); // Reference to the EffectBase script

    public void AddEffect()
    {
        effect.Add(new DamageEffect()); // Add a new instance of DamageEffect to the list
    }
    public void AddEffect1()
    {
        effect.Add(new DamageEffect1()); // Add a new instance of DamageEffect1 to the list
    }
}
