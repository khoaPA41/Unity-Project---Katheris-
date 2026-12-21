
namespace Katheris.Controller.Core
{
    public abstract class SuperState : State
    {
        protected SuperState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
        {
        }

        public State CurrentSubState { get; private set; }


        /// <summary>
        /// Change Sub state (child state)
        /// </summary>
        /// <param name="newSub"></param>
        public void ChangeSubState(State newSub, bool forceReenter = false)
        {
            if (!forceReenter && CurrentSubState == newSub) return;
            CurrentSubState?.Exit();
            CurrentSubState = newSub;
            CurrentSubState?.Enter();
        }


        #region Overide State Method
        public override void Enter() => ChangeSubState(GetDefaultSubState());

        public virtual void Enter(State entrySubState)
        {
            ChangeSubState(entrySubState ?? GetDefaultSubState());
        }

        // Tick off super state will call tick off sub state
        public override void Tick(float deltaTime) => CurrentSubState?.Tick(deltaTime);

        public override void Exit()
        {
            CurrentSubState?.Exit();
            CurrentSubState = null;
        }
        #endregion

        protected abstract State GetDefaultSubState();
    }
}