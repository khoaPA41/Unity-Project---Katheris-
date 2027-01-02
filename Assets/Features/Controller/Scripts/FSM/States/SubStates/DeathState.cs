using Katheris.Controller.Animation;
using Katheris.Controller.Core;
using UnityEngine;


namespace Katheris.Controller.States.SubState
{
    public class DeathState : State
    {
        public DeathState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public override void Enter()
        {
            SM.CharacterAnimation.PlayAnimation(AnimationBaseHash.Death, 0.1f, 0);
            Debug.Log("Death");
        }

        public override void Exit()
        {
        }

        public override void Tick(float deltaTime)
        {
        }
    }
}