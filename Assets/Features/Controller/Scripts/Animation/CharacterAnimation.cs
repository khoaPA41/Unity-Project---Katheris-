using System;
using UnityEngine;

namespace Katheris.Controller.Animation
{
    public class CharacterAnimation : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private float animationDamping = .08f;

        private readonly int MovementXHash = Animator.StringToHash("MovementX");
        private readonly int MovementYHash = Animator.StringToHash("MovementY");


        public void PlayAnimation(int animationHash, float fixedTransitionDuration, int layer)
        {
            animator.CrossFadeInFixedTime(animationHash, fixedTransitionDuration, layer);
        }

        public void SetAnimationParams()
        {

        }

        public void SetTargetMovementAnimationParams(float xValue, float yValue, float deltaTime)
        {
            animator.SetFloat(MovementXHash, xValue, animationDamping, deltaTime);
            animator.SetFloat(MovementYHash, yValue, animationDamping, deltaTime);
        }
    }
}