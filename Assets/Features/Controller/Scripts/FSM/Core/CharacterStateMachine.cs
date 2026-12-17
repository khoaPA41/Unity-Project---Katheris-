using UnityEngine;

namespace Katheris.Controller.Core
{
    public class CharacterStateMachine : MonoBehaviour
    {
        public SuperState CurrentSuperState { get; private set; }


        /// <summary>
        /// Change Super state (child state)
        /// </summary>
        /// <param name="newSuper"></param>
        public void ChangeSuperState(SuperState newSuper)
        {
            if (CurrentSuperState == newSuper) return;
            CurrentSuperState?.Exit();
            CurrentSuperState = newSuper;
            CurrentSuperState?.Enter();
        }

        private void Update()
        {
            CurrentSuperState?.Tick(Time.deltaTime);
        }
    }
}