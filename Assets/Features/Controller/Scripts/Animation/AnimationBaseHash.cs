using UnityEngine;

namespace Katheris.Controller.Animation
{
    public static class AnimationBaseHash
    {
        // State Names in Base layer
        public static readonly int Locomotion = Animator.StringToHash("Locomotion");
        public static readonly int Target = Animator.StringToHash("Target");
        public static readonly int Jump = Animator.StringToHash("Jump");
        public static readonly int Fall = Animator.StringToHash("Fall");
        public static readonly int Landing = Animator.StringToHash("Landing");
        public static readonly int Dodge = Animator.StringToHash("Dodge");
        public static readonly int Hurt = Animator.StringToHash("Hurt");
        public static readonly int Death = Animator.StringToHash("Death");


        // State Names in Camera layer
        public static readonly int FreeLookCamera = Animator.StringToHash("FreeLookCamera");
        public static readonly int TargetCamera = Animator.StringToHash("TargetCamera");
    }
}