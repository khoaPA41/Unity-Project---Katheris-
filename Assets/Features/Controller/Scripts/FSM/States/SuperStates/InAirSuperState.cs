using Katheris.Controller.Animation;
using Katheris.Controller.Core;

namespace Katheris.Controller.States.SuperStates
{
    public class InAirSuperState : SuperState
    {
        public InAirSuperState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        protected override State GetDefaultSubState() => SM.FallState;

        public override void Enter()
        {
            base.Enter();
        }

        public override void Tick(float deltaTime)
        {
            if (SM.Motor.IsGrounded && SM.Motor.VerticalVelocity <= 0f)
            {
                SM.ChangeSuperState(SM.GroundedState, SM.LandingState);
                return;
            }

            SM.Motor.ApplyGravity(deltaTime);

            var dir = SM.Brain.MovementDirection;
            SM.Motor.SetHorizontalVelocity(dir, SM.AirMoveSpeed);
            SM.Motor.RotateTowards(dir, deltaTime);

            base.Tick(deltaTime);
        }
    }
}