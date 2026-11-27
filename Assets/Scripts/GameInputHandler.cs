using UnityEngine;
using UnityEngine.InputSystem;

public class GameInputHandler : MonoBehaviour
{
    public static GameInput _input;

    public static Vector2 Movement;
    public static Vector2 MouseAxis;
    
    public static bool AttackIsHeld;
    public static bool AttackWasPressed;
    
    // Aqui van mas inputs..

    InputAction _moveAction;
    InputAction _AttackAction;
    InputAction _lookInputAction;

    #region LOCK CURSOR!!!!!! 
    #endregion

    void Awake()
    {
        _input = new GameInput();
        _moveAction = _input.Player.Move;
        _lookInputAction = _input.Player.Look;
        _AttackAction = _input.Player.PrimaryAttack;
        //...
    }

    // void Start()
    // {
    //     // Cursor.lockState = CursorLockMode.Locsked; // POR AHORA
    //     // Cursor.visible = false;
    // }

    void OnEnable()
    {
        _input.Player.Enable();
    }

    void OnDisable()
    {
        _input.Player.Disable();
        // Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        Movement        = _moveAction.ReadValue<Vector2>();
        MouseAxis       = _lookInputAction.ReadValue<Vector2>();
        AttackIsHeld    = _AttackAction.IsPressed();
        AttackWasPressed = _AttackAction.WasPressedThisFrame();
        
        //...
    }
    
}
