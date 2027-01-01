using Katheris.Controller.Target;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class CombatLifetimeScope : LifetimeScope
{
    [SerializeField] private PlayerLockOn playerLockOn;
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<TargetRegistry>(Lifetime.Singleton);
        builder.RegisterComponent(playerLockOn);
    }
}
