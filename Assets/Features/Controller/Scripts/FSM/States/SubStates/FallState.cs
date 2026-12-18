using Katheris.Controller.Core;
using UnityEngine;

public class FallState : State
{
    public FallState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
    {
    }

    public override void Enter()
    {
        Debug.Log("Fall");
    }

    public override void Exit()
    {
    }

    public override void Tick(float deltaTime)
    {
    }
}
