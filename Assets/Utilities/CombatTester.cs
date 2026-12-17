
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class CombatTester : MonoBehaviour
{
    private TestVContainer testVContainer;


    // public CombatTester(TestVContainer testVContainer)
    // {
    //     this.testVContainer = testVContainer;
    // }

    [Inject]
    public void Construct(TestVContainer testVContainer)
    {
        this.testVContainer = testVContainer;
    }

    public void Update()
    {
        testVContainer.Play("ABCDEF");
    }
}