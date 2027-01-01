using Katheris.Controller.Animation;
using Katheris.Controller.Core;

namespace Katheris.Controller.States.SuperStates
{
    public class GroundedSuperState : SuperState
    {
        public GroundedSuperState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        protected override State GetDefaultSubState() => SM.MovementState;


        public override void Tick(float deltaTime)
        {
            /*Check Input*/

            if (SM.Brain.TryConsume(Brain.CharacterAction.Jump))
            {
                SM.ChangeSuperState(SM.InAirSuperState, SM.JumpState);
                return;
            }

            if (SM.Brain.TryConsume(Brain.CharacterAction.Dodge))
            {
                SM.CurrentSuperState.ChangeSubState(SM.DodgeState);
                return;
            }

            // Ưu tiên 2: Rời khỏi mặt đất (bước hụt khỏi mép bục)
            if (!SM.Motor.IsGrounded)
            {
                SM.ChangeSuperState(SM.InAirSuperState, SM.FallState);
                return;
            }

            // Attack

            if (CurrentSubState != SM.AbilityState && SM.Brain.TryConsume(Brain.CharacterAction.Attack))
            {
                SM.StartAbility(SM.CharacterCombatProfile.lightAttack[0], 0);
                return;
            }

            if (CurrentSubState != SM.AbilityState && SM.Brain.TryConsume(Brain.CharacterAction.HeavyAttack))
            {
                SM.CurrentSuperState.ChangeSubState(SM.HeavyAttackState);
                return;
            }

            // 2. General physics laws when standing on the ground
            SM.Motor.ApplyGroundDownwardForce();

            // 3. Run the child SubState
            base.Tick(deltaTime);
        }

    }
}