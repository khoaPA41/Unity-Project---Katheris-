using Katheris.Controller.Animation;
using Katheris.Controller.Core;
using UnityEngine;


namespace Katheris.Controller.States.SubState
{
    public class HurtState : State
    {
        public HurtState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public override void Enter()
        {
            SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Hurt, 0.1f, 0);
            Debug.Log("Hurt");
        }

        public override void Exit()
        {
        }

        public override void Tick(float deltaTime)
        {
        }
    }
}