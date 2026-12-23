using Katheris.Controller.States.SuperStates;
using UnityEngine;
using Katheris.Controller.Locomotion;
using Katheris.Controller.States.SubState;
using Katheris.Controller.Brain;
using System;
using Katheris.Controller.Animation;

namespace Katheris.Controller.Core
{
    public class CharacterStateMachine : MonoBehaviour
    {
        [Header("Locomotion Settings")]
        [SerializeField] private float runSpeed = 6.5f;
        [SerializeField] private float sprintSpeed = 9.5f;
        [SerializeField] private float airMoveSpeed = 5.5f;

        public float RunSpeed => runSpeed;
        public float SprintSpeed => sprintSpeed;
        public float AirMoveSpeed => airMoveSpeed;

        [Header("References")]
        [field: SerializeField] public Animator Animator { get; private set; }
        [field: SerializeField] public CharacterAnimation CharacterAnimation { get; private set; }
        [field: SerializeField] public CharacterCombatProfile CharacterCombatProfile { get; private set; }

        public Motor Motor { get; private set; }
        public CharacterBrain Brain { get; private set; }

        public SuperState CurrentSuperState { get; private set; }

        // Super States
        public GroundedSuperState GroundedSuperState { get; private set; }
        public InAirSuperState InAirSuperState { get; private set; }

        // Sub States
        public MovementState MovementState { get; private set; }
        public JumpState JumpState { get; private set; }
        public FallState FallState { get; private set; }
        public LandingState LandingState { get; private set; }
        public AbilityState AbilityState { get; private set; }
        public HeavyAttackState HeavyAttackState { get; private set; }


        private void Awake()
        {
            Motor = GetComponent<Motor>();
            Brain = GetComponent<CharacterBrain>();

            GroundedSuperState = new GroundedSuperState(this);
            InAirSuperState = new InAirSuperState(this);

            MovementState = new MovementState(this);
            JumpState = new JumpState(this);
            FallState = new FallState(this);
            LandingState = new LandingState(this);
            AbilityState = new AbilityState(this);
            HeavyAttackState = new HeavyAttackState(this);

        }

        private void Start()
        {
            ChangeSuperState(GroundedSuperState);
        }

        private void Update()
        {
            // Clamp deltaTime to a maximum of 0.05s to avoid position jitter during frame lag
            var deltaTimeClamped = MathF.Min(Time.deltaTime, 0.05f);

            // 1. Run SuperState layer -> SubState (load command into Motor)
            CurrentSuperState?.Tick(deltaTimeClamped);

            // 2. Combine all CharacterController.Move() calls into a single time
            Motor.TickMovement(deltaTimeClamped);

            Brain.TickBrain(deltaTimeClamped);
            // Animation
        }

        /// <summary>
        /// Change Super state 
        /// </summary>
        /// <param name="newSuper"></param>
        public void ChangeSuperState(SuperState newSuper, State entrySubState = null)
        {
            if (CurrentSuperState == newSuper) return;
            CurrentSuperState?.Exit();
            CurrentSuperState = newSuper;
            CurrentSuperState?.Enter(entrySubState);
        }

        public void StartAbility(AbilityData abilityData, int index)
        {
            AbilityState.Setup(abilityData, index);
            CurrentSuperState.ChangeSubState(AbilityState, true);
        }
    }
}