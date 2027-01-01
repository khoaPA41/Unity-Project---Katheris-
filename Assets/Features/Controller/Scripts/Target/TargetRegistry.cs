using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Katheris.Controller.Target
{
    /// <summary>
    /// Used for target locking, provides a list of objects that can be locked.
    /// This class helps manage target objects, 
    /// including registering/unregistering and adding to the list.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class TargetRegistry
    {
        private readonly List<LockableTarget> targets = new();
        public IReadOnlyList<LockableTarget> ActiveTargets => targets;

        public static event Action<LockableTarget> OnTargetRegistry;
        public static event Action<LockableTarget> OnTargetUnregistry;

        public bool Registry(LockableTarget target)
        {
            if (target == null || targets.Contains(target)) return false;

            targets.Add(target);
            Debug.Log($"[TargetRegistry] + Đăng ký: {target.name} | Tổng: {targets.Count}");
            OnTargetRegistry?.Invoke(target);


            return true;
        }

        public bool Unregistry(LockableTarget target)
        {
            if (target == null || !targets.Remove(target)) return false;

            OnTargetUnregistry?.Invoke(target);

            Debug.Log($"[TargetRegistry] - Hủy đăng ký: {target.name} | Tổng: {targets.Count}");
            return true;
        }

        // Clear both the list and events if Fast Enter Play Mode is on (Domain Reload off)
        // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private void ResetStaticState()
        {
            targets.Clear();
            OnTargetRegistry = null;
            OnTargetUnregistry = null;
        }
    }
}