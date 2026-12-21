using Katheris.Controller.Animation;
using Katheris.Controller.Core;
using UnityEngine;

namespace Katheris.Controller.States.SubState
{
    public class JumpState : State
    {
        public JumpState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public override void Enter()
        {
            SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Jump, 0.1f, 0);

            SM.Motor.Jump();
            Debug.Log("Jump");
        }

        public override void Exit()
        {
        }

        public override void Tick(float deltaTime)
        {
            if (SM.Motor.VerticalVelocity <= 0)
                SM.CurrentSuperState.ChangeSubState(SM.FallState);
        }
    }
}