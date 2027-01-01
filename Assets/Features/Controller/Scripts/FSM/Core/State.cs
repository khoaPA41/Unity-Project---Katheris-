
using UnityEngine;

namespace Katheris.Controller.Core
{
    public abstract class State
    {
        protected CharacterStateMachine SM;
        protected State(CharacterStateMachine characterStateMachine)
        {
            SM = characterStateMachine;
        }

        public abstract void Enter();
        public abstract void Tick(float deltaTime);
        public abstract void Exit();
    }
}

