using System;
using UnityEngine;

[CreateAssetMenu(fileName = "AbilityData", menuName = "Scriptable Objects/AbilityData")]

public class AbilityData : ScriptableObject
{
    [Header("Animation")]
    public string stateName;
    public float fadeDuration;

    [Header("Combat")]
    public float duration;
    public float cancelWindowStart;
    public AnimationCurve animationCurve;


    // Cached State
    private int state;
    public int State => state != 0 ? state : (state = Animator.StringToHash(stateName));
}
