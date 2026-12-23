using UnityEngine;
using Katheris.Controller.Animation;
using Katheris.Controller.Core;
namespace Katheris.Controller.States.SubState
{
    public class HeavyAttackState : State
    {
        private float elapsedTime;
        private AbilityData currentAbility;
        public HeavyAttackState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public override void Enter()
        {
            currentAbility = SM.CharacterCombatProfile.heavyAttack;
            elapsedTime = 0;
            SM.CharacterAnimation.PlayAnimation(currentAbility.State, currentAbility.fadeDuration, 0);
            var dir = SM.Brain.MovementDirection;
            if (dir.sqrMagnitude > 0.01f)
                SM.Motor.RotateTowards(dir, 1f, 999f);
        }

        public override void Exit()
        {
        }

        public override void Tick(float deltaTime)
        {
            elapsedTime += deltaTime;
            var normalizedTime = Mathf.Clamp01(elapsedTime / currentAbility.duration);

            var dashSpeed = currentAbility.animationCurve.Evaluate(normalizedTime);
            SM.Motor.SetHorizontalVelocity(SM.transform.forward, dashSpeed);
            SM.Motor.ApplyGravity(deltaTime);

            if (elapsedTime >= currentAbility.duration)
            {
                SM.CurrentSuperState.ChangeSubState(SM.MovementState, true);
                return;
            }
        }
    }
}