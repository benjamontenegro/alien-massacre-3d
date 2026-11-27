using UnityEngine;
using UnityEngine.InputSystem;

public class GameInputHandler : MonoBehaviour
{
    public static GameInput _input;

    public static Vector2 Movement;
    public static Vector2 MouseAxis;
    public static float LookAxis;
    
    public static bool AttackIsHeld;
    public static bool AttackWasPressed;
    
    // Aqui van mas inputs..

    InputAction _moveAction;
    InputAction _AttackAction;
    InputAction _lookInputAction;
    InputAction _lookSideInputAction;

    #region LOCK CURSOR!!!!!! 
    #endregion

    void Awake()
    {
        _input = new GameInput();
        _moveAction = _input.Player.Move;
        _lookInputAction = _input.Player.Look;
        _AttackAction = _input.Player.PrimaryAttack;
        _lookSideInputAction = _input.Player.ScreenLook;
        //...
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined; // POR AHORA
        Cursor.visible = false;
    }

    void OnEnable()
    {
        _input.Player.Enable();
    }

    void OnDisable()
    {
        _input.Player.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        Movement        = _moveAction.ReadValue<Vector2>();
        MouseAxis       = _lookInputAction.ReadValue<Vector2>();
        LookAxis        = _lookSideInputAction.ReadValue<float>();
        AttackIsHeld    = _AttackAction.IsPressed();
        AttackWasPressed = _AttackAction.WasPressedThisFrame();
        
        //...
    }
    
}
