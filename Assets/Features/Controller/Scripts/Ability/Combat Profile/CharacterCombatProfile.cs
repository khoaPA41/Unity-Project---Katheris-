using UnityEngine;

[CreateAssetMenu(fileName = "CharacterCombatProfile", menuName = "Scriptable Objects/CharacterCombatProfile")]
public class CharacterCombatProfile : ScriptableObject
{
    public AbilityData[] lightAttack;
    public AbilityData heavyAttack;
}
