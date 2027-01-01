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
            // Changed Animation blend tree
            SM.PlayerLockOn.OnChangedTarget += ChangeAnimation;

            // Play Animation
            ChangeAnimation(SM.IsLockedTarget);

            // Tránh trượt thêm 1 frame nếu vừa tiếp đất (từ Airborne) mà không giữ phím di chuyển
            if (IsNotMove(SM.Brain.MovementDirection))
            {
                SM.Motor.StopHorizontalVelocity();
            }
        }

        public override void Tick(float deltaTime)
        {
            var moveDir = SM.Brain.MovementDirection;

            if (SM.IsLockedTarget)
            {
                var toTarget = SM.PlayerLockOn.CurrentTarget.position - SM.transform.position;
                SM.Motor.RotateTowards(toTarget, deltaTime);
            }


            // Tránh trượt thêm 1 frame nếu vừa tiếp đất (từ Airborne) mà không giữ phím di chuyển
            if (IsNotMove(moveDir))
            {
                PlayMoveAnimation(0f, 0f, deltaTime);
                SM.Motor.StopHorizontalVelocity();
                return;
            }

            SM.Motor.SetHorizontalVelocity(moveDir, SM.runSpeed);

            if (!SM.IsLockedTarget)
            {
                SM.Motor.RotateTowards(moveDir, deltaTime);
            }

            var localDir = SM.transform.InverseTransformDirection(moveDir);
            PlayMoveAnimation(localDir.x, localDir.z, deltaTime);
        }

        public override void Exit()
        {
            SM.PlayerLockOn.OnChangedTarget -= ChangeAnimation;
        }

        private void PlayMoveAnimation(float movementX, float movementY, float deltaTime) // Use for target state
        {
            SM.CharacterAnimation.SetTargetMovementAnimationParams(movementX, movementY, deltaTime);
        }

        private bool IsNotMove(Vector3 movementDir)
        {
            return movementDir.sqrMagnitude <= 0.001f;
        }

        private void ChangeAnimation(bool isTargetState)
        {
            if (isTargetState)
            {
                SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Target, 0.1f, 0);
                return;
            }
            SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Locomotion, 0.1f, 0);
        }
    }
}