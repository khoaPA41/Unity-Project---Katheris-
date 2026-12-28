using UnityEngine;
using Katheris.Controller.Core;
using Katheris.Controller.Animation;
namespace Katheris.Controller.States.SubState
{
    public class DodgeState : State
    {
        private float time;

        public DodgeState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public override void Enter()
        {
            time = 0f;
            SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Dodge, 0.1f, 0);
        }

        public override void Exit()
        {

        }

        public override void Tick(float deltaTime)
        {
            time += deltaTime;

            if (time >= 3f)
            {
                SM.CurrentSuperState.ChangeSubState(SM.MovementState);
            }
        }
    }
}