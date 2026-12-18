using Katheris.Controller.Core;
using UnityEngine;

public class JumpState : State
{
    public JumpState(CharacterStateMachine characterStateMachine) : base(characterStateMachine)
    {
    }

    public override void Enter()
    {
        Debug.Log("Jump");
        SM.Motor.Jump();
    }

    public override void Exit()
    {
    }

    public override void Tick(float deltaTime)
    {
        if (SM.Motor.VerticalVelocity <= 0)
            SM.CurrentSuperState.ChangeSubState(SM.FallState);

    }
}
