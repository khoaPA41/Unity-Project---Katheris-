using UnityEngine;
using UnityEngine.InputSystem;

public class InputControllerReader : MonoBehaviour, Controller.IPlayerActions
{

    public Vector2 Movement;

    private Controller controller;


    private void Start()
    {
        controller = new();
        controller.Player.SetCallbacks(this);
    }

    private void OnEnable()
    {
        controller?.Enable();

    }

    private void OnDisable()
    {
        controller.Disable();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Movement = context.ReadValue<Vector2>();
        Debug.Log("X: " + Movement);
        Debug.Log("Y: " + Movement);
        Debug.Log("Movement: " + Movement);
    }

    public void OnNext(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }
}
