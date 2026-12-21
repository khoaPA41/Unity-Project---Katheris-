using Katheris.Controller.Animation;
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
            SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Locomotion, 0.1f, 0);

            // Tránh trượt thêm 1 frame nếu vừa tiếp đất (từ Airborne) mà không giữ phím di chuyển
            if (IsNotMove(SM.Brain.MovementDirection))
            {
                SM.Motor.StopHorizontalVelocity();
            }
        }

        public override void Tick(float deltaTime)
        {
            var moveDir = SM.Brain.MovementDirection;

            // Tránh trượt thêm 1 frame nếu vừa tiếp đất (từ Airborne) mà không giữ phím di chuyển
            if (IsNotMove(moveDir))
            {
                PlayMoveAnimation(0f, 0f, deltaTime);
                SM.Motor.StopHorizontalVelocity();
                return;
            }

            SM.Motor.SetHorizontalVelocity(moveDir, SM.RunSpeed);
            SM.Motor.RotateTowards(moveDir, deltaTime);

            var localDir = SM.transform.InverseTransformDirection(moveDir);
            PlayMoveAnimation(localDir.x, localDir.z, deltaTime);
        }

        public override void Exit()
        {

        }

        private void PlayMoveAnimation(float movementX, float movementY, float deltaTime) // Use for target state
        {
            SM.CharacterAnimation.SetTargetMovementAnimationParams(movementX, movementY, deltaTime);
        }

        private bool IsNotMove(Vector3 movementDir)
        {
            return movementDir.sqrMagnitude <= 0.001f;
        }
    }
}