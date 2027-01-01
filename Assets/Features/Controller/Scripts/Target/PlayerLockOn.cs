using System;
using Unity.Cinemachine;
using UnityEngine;
using VContainer;

namespace Katheris.Controller.Target
{
    public class PlayerLockOn : MonoBehaviour
    {
        [Header("Cinemachine Target Group")]
        [SerializeField] private CinemachineTargetGroup targetGroup;
        [SerializeField] private float weight;
        [SerializeField] private float radius;

        private TargetRegistry registry;

        public Transform CurrentTarget { get; private set; }

        public event Action<bool> OnChangedTarget;

        [Inject]
        public void Construct(TargetRegistry registry)
        {
            this.registry = registry;
        }

        public void LockOnTargetMember()
        {
            CurrentTarget = registry.ActiveTargets[0].transform;
            targetGroup.AddMember(CurrentTarget, weight, radius);
            OnChangedTarget?.Invoke(CurrentTarget != null);
        }

        public void RemoveTargetMember()
        {
            targetGroup.RemoveMember(CurrentTarget);
            CurrentTarget = null;
            OnChangedTarget?.Invoke(CurrentTarget != null);
        }
    }
}