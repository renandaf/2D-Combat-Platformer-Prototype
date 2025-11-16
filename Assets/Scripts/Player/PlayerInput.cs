using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static PlayerControl;

public class PlayerInput : MonoBehaviour, IPlayerActions
{
    private PlayerControl _inputActions;

    public event UnityAction Move = delegate { };
    public event UnityAction Jump = delegate { };
    public event UnityAction Dash = delegate { };
    public event UnityAction<bool> Camera = delegate { };
    
    public Vector2 MoveDirection =>_inputActions.Player.Camera.IsPressed() ?  Vector2.zero : _inputActions.Player.Move.ReadValue<Vector2>();
    public Vector2 CameraDirection =>_inputActions.Player.Camera.IsPressed() ? _inputActions.Player.Move.ReadValue<Vector2>() : Vector2.zero;
    public bool IsJumpHeld => _inputActions.Player.Jump.IsPressed();
    public bool IsJumpPressed => _inputActions.Player.Jump.WasPressedThisFrame();
    public bool IsDashPressed => _inputActions.Player.Dash.WasPressedThisFrame();

    private void OnEnable()
    {
        if(_inputActions == null)
        {
            _inputActions = new PlayerControl();
            _inputActions.Player.SetCallbacks(this);
        }
        _inputActions.Enable();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        Jump.Invoke();
    }
    public void OnDash(InputAction.CallbackContext context)
    {
        Dash.Invoke();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Move.Invoke();
    }

    public void OnCamera(InputAction.CallbackContext context)
    {
        Camera.Invoke(context.performed);
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }
}
