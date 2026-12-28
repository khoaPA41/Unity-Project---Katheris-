using Katheris.Controller.Animation;
using Katheris.Controller.Core;
using UnityEngine;

namespace Katheris.Controller.States.SubState
{
    public class LandingState : State
    {
        private float time;
        public LandingState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public override void Enter()
        {
            time = 0;
            SM.Motor.StopHorizontalVelocity();
            SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Landing, 0.1f, 0);
            Debug.Log("Landing");
        }

        public override void Exit()
        {
        }

        public override void Tick(float deltaTime)
        {
            time += deltaTime;

            if (SM.Motor.IsGrounded && SM.Motor.VerticalVelocity <= 0 && time >= .5f)
            {
                SM.CurrentSuperState.ChangeSubState(SM.MovementState);
            }
        }
    }
}