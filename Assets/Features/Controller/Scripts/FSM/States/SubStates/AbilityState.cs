using Katheris.Controller.Core;
using UnityEngine;

namespace Katheris.Controller.States.SubState
{
    public class AbilityState : State
    {
        private AbilityData currentAbility;
        private int comboIndex;
        private float elapsedTime;
        public AbilityState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public void Setup(AbilityData abilityData, int comboIndex)
        {
            currentAbility = abilityData;
            this.comboIndex = comboIndex;
        }

        public override void Enter()
        {
            elapsedTime = 0f;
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

            float dashSpeed = currentAbility.animationCurve.Evaluate(normalizedTime);
            SM.Motor.SetHorizontalVelocity(SM.transform.forward, dashSpeed);
            SM.Motor.ApplyGravity(deltaTime);

            if (elapsedTime >= currentAbility.cancelWindowStart && SM.Brain.TryConsume(Brain.CharacterAction.Attack))
            {
                var comboList = SM.CharacterCombatProfile.lightAttack;
                if (comboIndex + 1 < comboList.Length)
                {
                    SM.StartAbility(comboList[comboIndex + 1], comboIndex + 1);
                    return;
                }
            }

            if (elapsedTime >= currentAbility.duration)
            {
                SM.CurrentSuperState.ChangeSubState(SM.MovementState, true);
                return;
            }
        }

        private void TryCombo(float elapsedTime)
        {
            if (elapsedTime >= currentAbility.cancelWindowStart && SM.Brain.TryConsume(Brain.CharacterAction.Attack))
            {
                var comboList = SM.CharacterCombatProfile.lightAttack;
                if (comboIndex + 1 < comboList.Length)
                {
                    SM.StartAbility(comboList[comboIndex + 1], comboIndex + 1);
                    return;
                }
            }
        }

    }
}