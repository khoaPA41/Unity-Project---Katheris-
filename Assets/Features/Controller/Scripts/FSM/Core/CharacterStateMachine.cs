using Katheris.Controller.States.SuperStates;
using UnityEngine;
using Katheris.Controller.Locomotion;
using Katheris.Controller.States.SubState;
using Katheris.Controller.Brain;
using System;
using Katheris.Controller.Animation;
using Katheris.Controller.Target;
using VContainer;

namespace Katheris.Controller.Core
{
    public class CharacterStateMachine : MonoBehaviour
    {
        [Header("Locomotion Settings")]
        [field: SerializeField] public float runSpeed = 6.5f;
        [field: SerializeField] public float sprintSpeed = 9.5f;
        [field: SerializeField] public float airMoveSpeed = 5.5f;

        // public float RunSpeed => runSpeed;
        // public float SprintSpeed => sprintSpeed;
        // public float AirMoveSpeed => airMoveSpeed;

        [Header("References")]
        [field: SerializeField] public CharacterAnimation CharacterAnimation { get; private set; }
        [field: SerializeField] public CharacterCombatProfile CharacterCombatProfile { get; private set; }
        [field: SerializeField] public PlayerLockOn PlayerLockOn { get; private set; }
        public bool IsLockedTarget { get; private set; }

        public Motor Motor { get; private set; }

        // 1. Chỉ lộ ra Interface, mặc định là NullBrain an toàn tuyệt đối
        public ICharacterBrain Brain { get; private set; } = NullBrain.Instance;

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
        public DodgeState DodgeState { get; private set; }


        private void Awake()
        {
            Motor = GetComponent<Motor>();

            // Unity hỗ trợ tìm mọi MonoBehaviour cài interface ICharacterBrain (cả Player lẫn AI)
            // Nếu prefab không gắn sẵn Brain nào, nó tự giữ NullBrain.Instance

            if (TryGetComponent<ICharacterBrain>(out var attachedBrain))
            {
                SetBrain(attachedBrain);
            }


            GroundedSuperState = new GroundedSuperState(this);
            InAirSuperState = new InAirSuperState(this);

            MovementState = new MovementState(this);
            JumpState = new JumpState(this);
            FallState = new FallState(this);
            LandingState = new LandingState(this);
            AbilityState = new AbilityState(this);
            HeavyAttackState = new HeavyAttackState(this);
            DodgeState = new DodgeState(this);
        }

        // [Inject]
        // public void Construct(PlayerLockOn PlayerLockOn)
        // {
        //     this.PlayerLockOn = PlayerLockOn;
        // }

        // 2. Cho phép tráo não lúc Runtime (Quick-Swap, Mind-Control, Cutscene, DI...)
        private void SetBrain(ICharacterBrain attachedBrain) => Brain = attachedBrain ?? NullBrain.Instance;

        public void DetachBrain() => Brain = NullBrain.Instance;

        private void Start()
        {
            ChangeSuperState(GroundedSuperState);
        }

        private void Update()
        {
            // Clamp deltaTime to a maximum of 0.05s to avoid position jitter during frame lag
            var deltaTimeClamped = MathF.Min(Time.deltaTime, 0.05f);

            if (Brain.TryConsume(CharacterAction.LockTarget))
            {
                if (IsLockedTarget)
                {
                    PlayerLockOn.RemoveTargetMember();
                    IsLockedTarget = false;
                    return;
                }

                PlayerLockOn.LockOnTargetMember();
                IsLockedTarget = PlayerLockOn.CurrentTarget != null;
            }

            ChangeCamera(); // Chuyển state trong layer camera, đang test. Nên đổi bằng event

            // 1. Cập nhật ý định & timer của Brain TRƯỚC
            Brain.TickBrain(deltaTimeClamped);

            // 2. State đọc ý định từ Brain và nạp lệnh vận tốc vào Motor
            CurrentSuperState?.Tick(deltaTimeClamped);

            // 3. Motor gộp mọi vận tốc gọi CharacterController.Move() 1 lần duy nhất
            Motor.TickMovement(deltaTimeClamped);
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

        private void ChangeCamera()
        {
            int camHash = IsLockedTarget ? AnimationBaseHash.TargetCamera : AnimationBaseHash.FreeLookCamera;
            CharacterAnimation.PlayAnimation(camHash, .1f, 1); // Layer 1 là Camera Layer
        }
    }
}