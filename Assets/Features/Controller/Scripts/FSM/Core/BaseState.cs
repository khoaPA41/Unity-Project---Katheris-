
namespace Katheris.Controller.Core
{
    public abstract class BaseState : State
    {
        protected readonly CharacterStateMachine SM;

        protected BaseState(CharacterStateMachine characterStateMachine)
        {
            SM = characterStateMachine;
        }
    }
}