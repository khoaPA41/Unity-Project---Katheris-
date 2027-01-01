using UnityEngine;
using VContainer;

namespace Katheris.Controller.Target
{
    public class LockableTarget : MonoBehaviour
    {
        [SerializeField] private Transform lockPoint;
        public Transform LockPoint => lockPoint != null ? lockPoint : transform;

        private TargetRegistry registry;


        [Inject]
        public void Construct(TargetRegistry registry)
        {
            this.registry = registry;
        }
        private void OnEnable() => registry.Registry(this);

        private void OnDisable() => registry.Unregistry(this);
    }
}