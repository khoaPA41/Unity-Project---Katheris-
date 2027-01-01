using UnityEngine;
using VContainer;
using VContainer.Unity;

public class RootLifieTimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder containerBuilder)
    {
        containerBuilder.Register<TestVContainer>(Lifetime.Singleton);
        containerBuilder.Register<CombatTester>(Lifetime.Singleton);
    }
}
