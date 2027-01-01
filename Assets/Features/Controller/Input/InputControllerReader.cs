using System;
using Katheris.Controller.Brain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Katheris.Controller.Input
{
    /// <summary>
    /// Reads raw hardware signals from Unity's Input System (keyboard, mouse, gamepad).
    /// Exposes continuous axis/button states and dispatches discrete action press events without holding gameplay logic.
    /// </summary>
    public class InputControllerReader : MonoBehaviour, global::Controller.IPlayerActions
    {
        /// <summary>Raw 2D movement vector (WASD / Left Stick).</summary>
        public Vector2 MoveInput { get; private set; }

        /// <summary>Raw 2D camera look vector (Mouse Delta / Right Stick).</summary>
        public Vector2 LookInput { get; private set; }

        /// <summary>True while the sprint button is held down.</summary>
        public bool IsSprintHeld { get; private set; }

        /// <summary>True while the attack button is held down.</summary>
        public bool IsAttackHeld { get; private set; }

        /// <summary>True while the attack button is held down.</summary>
        public bool IsHeavyAttackHeld { get; private set; }

        /// <summary>
        /// Raised immediately when a discrete gameplay button is pressed (used to populate the input buffer).
        /// </summary>
        public event Action<CharacterAction> ActionPressed;

        private global::Controller controller;

        private void Awake()
        {
            // Instantiate the generated InputAction wrapper and bind callbacks to the "Player" action map
            controller = new();
            controller.Player.SetCallbacks(this);
            LookMouse();
        }

        private void OnEnable() => controller.Enable();
        private void OnDisable()
        {
            HardReset();
            controller.Disable();
        }

        // Dispose unmanaged Input System resources on destruction to prevent memory leaks
        private void OnDestroy() => controller?.Dispose();

        #region Interface IPlayerActions

        public void OnMove(InputAction.CallbackContext context) => MoveInput = context.ReadValue<Vector2>();

        public void OnAttack(InputAction.CallbackContext context)
        {
            // started: initial button press -> mark held state and notify listeners for input buffering
            if (context.started)
            {
                IsAttackHeld = true;
                ActionPressed?.Invoke(CharacterAction.Attack);
            }
            // canceled: button released -> clear held state
            else if (context.canceled)
            {
                IsAttackHeld = false;
            }
        }
        public void OnHeavyAttack(InputAction.CallbackContext context)
        {
            // started: initial button press -> mark held state and notify listeners for input buffering
            if (context.started)
            {
                IsHeavyAttackHeld = true;
                ActionPressed?.Invoke(CharacterAction.HeavyAttack);
            }
            // canceled: button released -> clear held state
            else if (context.canceled)
            {
                IsHeavyAttackHeld = false;
            }
        }
        public void OnCrouch(InputAction.CallbackContext context)
        {
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started) ActionPressed?.Invoke(CharacterAction.Jump);
        }

        public void OnDodge(InputAction.CallbackContext context)
        {
            Debug.Log("Dodge");
            if (context.started) ActionPressed?.Invoke(CharacterAction.Dodge);
        }

        public void OnLook(InputAction.CallbackContext context) => LookInput = context.ReadValue<Vector2>();

        public void OnNext(InputAction.CallbackContext context)
        {
        }

        public void OnPrevious(InputAction.CallbackContext context)
        {
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                IsSprintHeld = true;
            }
            else if (context.canceled)
            {
                IsSprintHeld = false;
            }
        }
        #endregion

        private void HardReset()
        {
            MoveInput = Vector2.zero;
            LookInput = Vector2.zero;
            IsSprintHeld = false;
            IsAttackHeld = false;
            IsHeavyAttackHeld = false;
        }

        public void OnLockTarget(InputAction.CallbackContext context)
        {
            Debug.Log("Target");
            if (context.started) ActionPressed?.Invoke(CharacterAction.LockTarget);
        }

        private void LookMouse()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}