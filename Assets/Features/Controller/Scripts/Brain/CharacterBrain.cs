using System;
using Katheris.Controller.Input;
using UnityEngine;

namespace Katheris.Controller.Brain
{
    /// <summary>
    /// Player-controlled implementation of <see cref="ICharacterBrain"/>.
    /// Converts raw 2D input into camera-relative world directions and manages timestamp-based input buffering.
    /// </summary>
    public class CharacterBrain : MonoBehaviour, ICharacterBrain
    {
        [Tooltip("Hardware input reader supplying raw player controls.")]
        [SerializeField] InputControllerReader inputControllerReader;

        [Tooltip("Main camera transform used to project 2D movement input onto the horizontal plane.")]
        [SerializeField] Transform cameraTransform;

        [Tooltip("Maximum time (in seconds) a pressed action remains valid inside the input buffer.")]
        [SerializeField] float _bufferDuration = 0.15f;

        /// <inheritdoc />
        public Vector3 MovementDirection { get; private set; }

        /// <inheritdoc />
        public bool IsSprintHeld => inputControllerReader != null && inputControllerReader.IsSprintHeld;

        /// <inheritdoc />
        public bool IsAttackHeld => inputControllerReader != null && inputControllerReader.IsAttackHeld;

        public bool IsHeavyAttackHeld => inputControllerReader != null && inputControllerReader.IsHeavyAttackHeld;


        /// <inheritdoc />
        public float AttackHoldTime { get; private set; }

        /// <inheritdoc />
        public Transform Target { get; private set; }

        // Stores expiration timestamps (in unscaledTime) indexed by (int)CharacterAction
        private float[] bufferedExpiredTime;

        private void Awake()
        {
            // if (inputControllerReader == null) inputControllerReader = GetComponent<InputControllerReader>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;

            int action = Enum.GetValues(typeof(CharacterAction)).Length;
            bufferedExpiredTime = new float[action];

            // Initialize all slots to -1f (expired, since Time.unscaledTime is always >= 0)
            for (int i = 0; i < action; i++) bufferedExpiredTime[i] = -1;
        }

        private void OnEnable()
        {
            inputControllerReader.ActionPressed += RecordBuffer;
        }

        private void OnDisable()
        {
            inputControllerReader.ActionPressed -= RecordBuffer;
        }

        /// <inheritdoc />
        public void TickBrain(float deltaTime)
        {
            if (inputControllerReader == null)
            {
                MovementDirection = Vector3.zero;
                AttackHoldTime = 0f;
                return;
            }

            // Accumulate hold duration while attack is pressed (for heavy/charge attacks); reset on release
            AttackHoldTime = inputControllerReader.IsAttackHeld ? AttackHoldTime + deltaTime : 0f;
            MovementDirection = CalculateCameraDirection(inputControllerReader.MoveInput);
        }

        /// <summary>
        /// Records a new expiration timestamp for the pressed action.
        /// Uses unscaledTime so hitstop or slow-motion effects do not distort real-world input buffer windows.
        /// </summary>
        private void RecordBuffer(CharacterAction action)
        {
            bufferedExpiredTime[(int)action] = Time.unscaledTime + _bufferDuration;
        }

        /// <inheritdoc />
        public bool HasBuffered(CharacterAction action) => Time.unscaledTime <= bufferedExpiredTime[(int)action];

        /// <inheritdoc />
        public bool TryConsume(CharacterAction action)
        {
            if (!HasBuffered(action)) return false;

            // Reset expiration timestamp to -1f so the buffered press cannot be consumed more than once
            bufferedExpiredTime[(int)action] = -1f;
            return true;
        }

        /// <summary>
        /// Projects 2D directional input (X: right, Y: forward) onto a flat world-space XZ vector aligned with the camera.
        /// </summary>
        private Vector3 CalculateCameraDirection(Vector2 input)
        {
            // Ignore negligible analog stick drift (deadzone check)
            if (input.sqrMagnitude < 0.001f) return Vector3.zero;
            if (cameraTransform == null) return new Vector3(input.x, 0, input.y);

            var camForward = cameraTransform.forward;
            var camRight = cameraTransform.right;

            // Zero out vertical tilt so pitching the camera up or down does not push movement into the ground/air
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            return (camForward * input.y + camRight * input.x).normalized;
        }

        public void ClearBuffer()
        {
            for (int i = 0; i < bufferedExpiredTime.Length; i++) bufferedExpiredTime[i] = -1;
        }
    }
}