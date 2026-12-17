using VContainer;
using VContainer.Unity;

public class CombatSceneScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // Báo cho VContainer tìm CombatTester trong scene này để thực hiện Inject
        builder.RegisterComponentInHierarchy<CombatTester>();
    }
}