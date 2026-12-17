
namespace Katheris.Controller.Core
{
    public abstract class SuperState : State
    {
        public State CurrentSubState { get; private set; }


        /// <summary>
        /// Change Sub state (child state)
        /// </summary>
        /// <param name="newSub"></param>
        public void ChangeSubState(State newSub)
        {
            if (CurrentSubState == newSub) return;
            CurrentSubState?.Exit();
            CurrentSubState = newSub;
            CurrentSubState?.Enter();
        }


        #region Overide State Method
        public override void Enter() => ChangeSubState(GetDefaultSubState());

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