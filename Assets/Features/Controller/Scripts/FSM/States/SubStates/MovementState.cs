using Katheris.Controller.Core;
using UnityEngine;


namespace Katheris.Controller.States.SubState
{
    public class MovementState : State
    {
        public MovementState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public override void Enter()
        {
            // Play Animation
            Debug.Log("Move");

            // Tránh trượt thêm 1 frame nếu vừa tiếp đất (từ Airborne) mà không giữ phím di chuyển
            if (SM.Brain.MovementDirection.sqrMagnitude <= 0.01f)
            {
                SM.Motor.StopHorizontalVelocity();
            }
        }

        public override void Tick(float deltaTime)
        {
            var moveDir = SM.Brain.MovementDirection;

            // Tránh trượt thêm 1 frame nếu vừa tiếp đất (từ Airborne) mà không giữ phím di chuyển
            if (moveDir.magnitude <= 0.01f)
            {
                SM.Motor.StopHorizontalVelocity();
                return;
            }

            SM.Motor.SetHorizontalVelocity(moveDir, SM.RunSpeed);
            SM.Motor.RotateTowards(moveDir, deltaTime);
        }

        public override void Exit()
        {

        }
    }
}