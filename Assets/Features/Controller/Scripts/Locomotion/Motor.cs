using UnityEngine;

namespace Katheris.Controller.Locomotion
{

    /// <summary>
    /// Low-level physics executor wrapping Unity's <see cref="CharacterController"/>.
    /// Aggregates locomotion, curve-driven action velocity, and gravity into a single Move call per frame.
    /// </summary>

    [RequireComponent(typeof(CharacterController))]
    public class Motor : MonoBehaviour
    {
        [Header("Gravity & Jump")]
        // Stronger gravity than -9.81 in practice so the character jumps/falls more decisively
        [SerializeField] private float gravity = -25f;
        // Additional multiplier when starting to fall
        [SerializeField] private float fallingMultiplier = 1.6f;
        // maximum falling speed
        [SerializeField] private float maxFallSpeed = -70f;
        // Slight pressure down on the floor when standing on the ground
        [SerializeField] private float groundDownwardForce = -2f;
        // Default jump height measured in meters
        [SerializeField] private float jumpHeight = 1.8f;

        [Header("Rotation")]
        // Sensitivity when rotating the character's facing direction (the higher the number, the faster it rotates)
        [SerializeField] private float rotationSens = 16f;

        private CharacterController characterController;

        // Movement speed on the horizontal XZ plane
        private Vector3 horizontalVelocity;

        // Additional displacement in the current frame (unit: meters) -> DO NOT multiply by dt
        // Used for Hybrid Root Motion (Animator.deltaPosition) or instant force (Knockback)
        private Vector3 extraDisplacement;

        // Average vertical speed used specifically to calculate the falling distance of the current frame (helps jumping consistently at any FPS)
        private float effectiveVerticalVelocity;

        // Flag: has any State in this frame called ApplyGravity() yet
        private bool gravityAppliedThisFrame;

        public bool IsGrounded => characterController.isGrounded;
        public float VerticalVelocity { get; private set; }
        public float HorizontalVelocity => horizontalVelocity.magnitude;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        #region State Commands
        /// <summary>
        /// Sets the horizontal movement speed (XZ). The state passes its own speed (RunSpeed, SprintSpeed, VelocityCurve...).
        /// </summary>
        public void SetHorizontalVelocity(Vector3 direction, float targetSpeed)
        {
            // Eliminate the Y-axis to make sure the direction only lies on the horizontal plane
            direction.y = 0f;

            // Use sqrMagnitude to optimize performance
            // Check > 0.0001f to avoid normalizing a near-zero vector causing direction errors
            horizontalVelocity = direction.sqrMagnitude > 0.0001f
            ? direction.normalized * targetSpeed
            : Vector3.zero;
        }

        /// <summary>
        /// Immediately stop all horizontal velocity (used when entering IdleState or finishing a move).
        /// </summary>
        public void StopHorizontalVelocity()
        {
            horizontalVelocity = Vector3.zero;
        }

        /// <summary>
        /// Accumulate the straight-line distance traveled (measured in meters) into the current frame.
        /// </summary>
        public void AddDisplacement(Vector3 worldDelta)
        {
            extraDisplacement += worldDelta;
        }

        /// <summary>
        /// Smoothly rotate the character toward the specified direction.
        /// </summary>
        public void RotateTowards(Vector3 direction, float deltaTime, float sensitivity = -1)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;

            // If the State has its own sensitivity setting
            var sens = sensitivity > 0 ? sensitivity : rotationSens;

            Quaternion targetRot = Quaternion.LookRotation(direction);

            // Exponential decay formula: 1 - e^(-turnRate * deltaTime)
            // Unlike Slerp(a, b, sens * dt) which depends on FPS, this formula ensures the rotation speed is exactly the same at 30 FPS or 144 FPS
            var t = 1f - Mathf.Exp(-sens * deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, t);
        }

        /// <summary>
        /// Directly forces the Y-axis velocity (used for launch skills, double jump, or Plunge Attack stomp).
        /// </summary>
        public void SetVerticalVelocity(float verticalVelocity)
        {
            VerticalVelocity = verticalVelocity;
        }

        /// <summary>
        /// Jump to the desired height (meters).
        /// </summary>
        public void Jump(float targetJumpHeight = -1f)
        {
            var finalJumpHeight = targetJumpHeight > 0f ? targetJumpHeight : jumpHeight;
            VerticalVelocity = Mathf.Sqrt(finalJumpHeight * gravity * -2f);
        }

        /// <summary>
        /// Keep the character sticking close to the ground/slope while in the GroundedSuperState.
        /// Only applies when not going upwards (VerticalVelocity < 0) so it doesn't interfere with jumping.
        /// </summary>
        public void ApplyGroundDownwardForce()
        {
            if (VerticalVelocity <= 0f)
                VerticalVelocity = groundDownwardForce;
        }

        /// <summary>
        /// Calculate gravity for the current frame.
        /// gravityScale allows the State to reduce gravity when doing an Air Combo (e.g., 0.15f) or increase it when Plunging (e.g., 3f).
        /// </summary>
        public void ApplyGravity(float deltaTime, float gravityScale = 1f)
        {
            // Save velocity before adding gravity
            var prevVelocity = VerticalVelocity;

            // If the character is falling (v < 0), multiply by _fallMultiplier to fall faster and feel heavier
            var currentVelocity = VerticalVelocity < 0f ? gravity * fallingMultiplier : gravity;


            VerticalVelocity = Mathf.Max(VerticalVelocity + currentVelocity * gravityScale * deltaTime, maxFallSpeed);

            // Take the average of the velocity at the start and end of the frame
            // Helps the jump peak always reach the correct _jumpHeight whether the game runs at 30 FPS or 144 FPS
            effectiveVerticalVelocity = (prevVelocity + VerticalVelocity) * 0.5f;
            gravityAppliedThisFrame = true;
        }
        #endregion

        #region Execution
        /// <summary>
        /// Compiles all commands in the frame and applies the actual movement to the CharacterController.
        /// </summary>
        public void TickMovement(float deltaTime)
        {
            // If this frame calls ApplyGravity then use the average velocity;
            // if not (e.g., standing on the ground StickToGround or in a zero-gravity state) then use VerticalVelocity directly
            var velocityY = gravityAppliedThisFrame ? effectiveVerticalVelocity : VerticalVelocity;

            // Multiply velocity (m/s) by dt to get distance (m), then add _extraDisplacement

            var frameDisplacement = (horizontalVelocity + Vector3.up * velocityY) * deltaTime + extraDisplacement;

            // Call Move only once per frame so collisions and the IsGrounded flag are always accurate
            characterController.Move(frameDisplacement);

            // Reset values that are only effective for 1 frame so they don't repeat in the next frame
            extraDisplacement = Vector3.zero;
            gravityAppliedThisFrame = false;
        }
        #endregion
    }
}