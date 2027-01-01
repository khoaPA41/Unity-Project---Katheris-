using UnityEngine;
using Unity.Scripting.LifecycleManagement;
namespace Katheris.Controller.Brain
{
    /// <summary>
    /// Discrete character actions that can be queued in the input buffer.
    /// Integer values map directly to indices in the expiration timestamp array.
    /// </summary>
    public enum CharacterAction
    {
        LockTarget,
        Jump,
        Attack,
        HeavyAttack,
        Dodge,
        Skill,
        Ultimate
    }

    /// <summary>
    /// Abstraction layer providing movement and combat intent to the CharacterStateMachine.
    /// Decouples the FSM from raw input sources (supports PlayerBrain, AIBrain, or NullBrain).
    /// </summary>
    public interface ICharacterBrain
    {
        /// <summary>
        /// Desired world-space planar movement direction (normalized on the XZ plane).
        /// </summary>
        Vector3 MovementDirection { get; }

        /// <summary>
        /// True while the sprint input is actively held.
        /// </summary>
        bool IsSprintHeld { get; }

        /// <summary>
        /// True while the attack input is actively held (used for charge or heavy attacks).
        /// </summary>
        bool IsAttackHeld { get; }

        bool IsHeavyAttackHeld { get; }

        /// <summary>
        /// Continuous duration (in seconds) that the attack input has been held down.
        /// </summary>
        float AttackHoldTime { get; }

        /// <summary>
        /// Current lock-on or soft-targeted enemy transform, if any.
        /// </summary>
        Transform Target { get; }

        /// <summary>
        /// Updates the brain's intent and timers for the current frame.
        /// Should be called by CharacterStateMachine before ticking states.
        /// </summary>
        /// <param name="deltaTime">Elapsed time since the last frame.</param>
        void TickBrain(float deltaTime);

        /// <summary>
        /// Checks whether the specified action is currently active within the input buffer window.
        /// </summary>
        /// <param name="characterAction">The action to query.</param>
        /// <returns>True if a buffered press exists and has not expired.</returns>
        bool HasBuffered(CharacterAction characterAction);

        /// <summary>
        /// Attempts to consume a buffered action, clearing it immediately so it cannot trigger twice.
        /// </summary>
        /// <param name="characterAction">The action to consume.</param>
        /// <returns>True if the action was buffered and successfully consumed.</returns>
        bool TryConsume(CharacterAction characterAction);

        void ClearBuffer();
    }

    /// <summary>
    /// Null-object brain that always outputs zero movement and no buffered actions.
    /// Assigned to outgoing characters during a quick-swap so they finish their active animation without taking new input.
    /// </summary>
    [NoAutoStaticsCleanup]
    public sealed class NullBrain : ICharacterBrain
    {
        public static readonly NullBrain Instance = new();

        private NullBrain() { } // Không cần new nhiều lần gây rác GC
        public Vector3 MovementDirection => Vector3.zero;

        public bool IsSprintHeld => false;

        public bool IsAttackHeld => false;

        public bool IsHeavyAttackHeld => false;

        public float AttackHoldTime => 0f;

        public Transform Target => null;

        public float HeavyAttackHoldTime => 0f;

        public bool IsDodgeHeld => false;

        public void ClearBuffer() { }

        public bool HasBuffered(CharacterAction characterAction) => false;

        public void TickBrain(float deltaTime) { }

        public bool TryConsume(CharacterAction characterAction) => false;
    }
}