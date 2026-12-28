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
            // Tránh trượt thêm 1 frame nếu vừa tiếp đất (từ Airborne) mà không giữ phím di chuyển
            if (IsNotMove(SM.Brain.MovementDirection))
            {
                SM.Motor.StopHorizontalVelocity();
            }
        }

        public override void Exit()
        {

        }

        public override void Tick(float deltaTime)
        {
            time += deltaTime;

            if (time >= 1.5f)
            {
                SM.CurrentSuperState.ChangeSubState(SM.MovementState);
            }
        }

        private bool IsNotMove(Vector3 movementDir)
        {
            return movementDir.sqrMagnitude <= 0.001f;
        }
    }
}