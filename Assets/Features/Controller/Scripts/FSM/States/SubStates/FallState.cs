using Katheris.Controller.Animation;
using Katheris.Controller.Core;
using UnityEngine;

namespace Katheris.Controller.States.SubState
{
    public class FallState : State
    {
        public FallState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public override void Enter()
        {
            SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Fall, 0.1f, 0);
            Debug.Log("Fall");
        }

        public override void Exit()
        {
        }

        public override void Tick(float deltaTime)
        {
            if (SM.Motor.IsGrounded && SM.Motor.VerticalVelocity <= 0f)
            {
                SM.ChangeSuperState(SM.GroundedSuperState, SM.LandingState);
                return;
            }
        }
    }
}