// using Unity.VisualScripting;
#if UNITY_EDITOR
    using UnityEditor;
#endif
using UnityEngine;

public class PlayerController : MonoBehaviour, IEntityDamage
{
    [SerializeField] float MoveGeneralFactor = 30f;
    [SerializeField] float MoveGroundSpd = 8f;
    [SerializeField] float MoveGroundAcc = 1f;
    Vector3 InputDir;
    Vector2 moveInput;
    [SerializeField] float GravSpd = 7f;
    [SerializeField] float YvelMax = -28f;

    Vector3 _moveVel;
    
    WeaponController _weaponController;
    PlayerAimState _aimController;

    bool _isGrounded;
    bool _wasGrounded;
    [SerializeField] float _groundCheckYOffset = 0.125f;
    [SerializeField] LayerMask groundLayers;
    Vector3 _groundCheckPos;

    CharacterController _controller;
    [SerializeField] Animator _animator;
    
    float EntHp;
    public float GetPlayerHp() => EntHp;
    float EntHpMax = 100f;
    float TimerEntNoDmg;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _weaponController = GetComponent<WeaponController>();
        if (_animator == null)
            _animator = GetComponent<Animator>();
            
        EntHp = EntHpMax;
    }

    void Update()
    {
        MoveMain();
        AttackMain();
        
        HandleAnimations();
        TimerEntNoDmg += Time.deltaTime;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.gray;
        Gizmos.DrawLine(
            transform.position +transform.forward /2, 
            transform.position -transform.forward /2);
        Gizmos.DrawLine(
            transform.position +transform.right /2, 
            transform.position -transform.right /2);

        // Gizmos.color = IsGrounded() ? Color.white : Color.green;
        // Gizmos.DrawSphere(_groundCheckPos, _controller.radius -0.05f);

        Gizmos.color = Color.indigo;
        Gizmos.DrawRay(transform.position, _moveVel *1.5f);
        
        // Handles.Label(transform.position, 
        // $"MOVE INPUT x{moveInput.x} y{moveInput.y}"
        // + $"\nSIGNUM x{Mathf.Sign(moveInput.x)} y{Mathf.Sign(moveInput.y)}"
        // + $"\nSIGNUM2 x{AnimSign(moveInput.x)} y{AnimSign(moveInput.y)}"
        // );
    }

    #region METODOS #################################
    #endregion

    void MoveMain()
    {
        float _dt = MoveGeneralFactor * Time.deltaTime;
        _isGrounded = IsGrounded();
        
        if (_isGrounded && !_wasGrounded)
        {
            // DO SOME EFFECT
            SetAnimTemp(AnimLand);
        }
        _wasGrounded = _isGrounded;

        // GROUND MOVEMENT
        moveInput.x = GameInputHandler.Movement.x; // IZQUIERDA DERECHA
        moveInput.y = GameInputHandler.Movement.y; // ADELANTE Y ATRAS

        InputDir = (transform.forward * moveInput.y) + (transform.right *moveInput.x);
        
        _moveVel.x = Mathf.MoveTowards(_moveVel.x, InputDir.x *MoveGroundSpd, MoveGroundAcc *_dt);
        _moveVel.z = Mathf.MoveTowards(_moveVel.z, InputDir.z *MoveGroundSpd, MoveGroundAcc *_dt);

        // GRAVITY
        _moveVel.y = _isGrounded ? 0f : Mathf.MoveTowards(_moveVel.y, YvelMax, GravSpd);

        _controller.Move(_moveVel  *_dt);
    }

    bool IsGrounded()
    {
        _groundCheckPos =  transform.position +Vector3.down *_groundCheckYOffset;

        // bool _isGround = Physics.Checkl

        return Physics.CheckSphere(_groundCheckPos, _controller.radius, groundLayers);
    }
    
    void AttackMain()
    {
        bool _atkinput = GameInputHandler.AttackWasPressed; 
        if (_atkinput)
        {
            _weaponController.Shoot();
        }
    }
    
    public void GetHurt(float dmg)
    {
        if (TimerEntNoDmg >= 0)
        {
            EntHp -= dmg;
            TimerEntNoDmg = -0.017f *3;
            
            if (EntHp <= 0f)
                Die();
        }
    }
    
    public void Die()
    {
        Destroy(gameObject);
    }
    
    #region ANIAMCIONES
    #endregion
    
    static readonly int AnimIdle    = Animator.StringToHash("ANIM_IDLE");
    static readonly int AnimWalk    = Animator.StringToHash("BTREE_WALKING");
    static readonly int AnimFall    = Animator.StringToHash("ANIM_JUMP_FALL");
    static readonly int AnimLand    = Animator.StringToHash("ANIM_JUMP_LAND");
    
    int CurrentAnim;
    int CurrentAnimTemp;
    bool AnimTempBypassReset;
    [SerializeField] float AnimBlendAmount = 0.05f;
    [SerializeField] float AnimWalkLerp = 0.7f;
    Vector2 AnimMoveInput;
    
    void HandleAnimations()
    {   
        AnimMoveInput = Vector2.Lerp(AnimMoveInput, 
            new Vector2(AnimSign(moveInput.x), AnimSign(moveInput.y)), AnimWalkLerp);
        _animator.SetFloat("xInput", AnimMoveInput.x);
        _animator.SetFloat("yInput", AnimMoveInput.y);
        
        if (CurrentAnimTemp != 0 && IsAnimationEnding() && !AnimTempBypassReset)
            CurrentAnimTemp = 0;
        
        int Anim = SetAnim();
        
        if (Anim != CurrentAnim)
        {
            _animator.CrossFade(Anim, AnimBlendAmount, -1);
            CurrentAnim = Anim;
        }
        
        AnimTempBypassReset = false;
    }
    
    bool IsAnimationEnding()
    {
        AnimatorStateInfo _sprInfo = _animator.GetCurrentAnimatorStateInfo(0);
        return _sprInfo.normalizedTime > 1.0f;
    }
    
    int SetAnim()
    {
        bool _walk = moveInput != Vector2.zero;
        
        if (CurrentAnimTemp == 0)
        {
            if (_isGrounded)
            {
                if (_walk)
                    return AnimWalk;
                return AnimIdle;
            }
            return AnimFall;
        }
        return CurrentAnimTemp;
    }
    
    void SetAnimTemp(int AnimName)
    {
        CurrentAnimTemp = AnimName;
        AnimTempBypassReset = true;
        
        _animator.Play(CurrentAnimTemp, -1, 0.0f);
        CurrentAnim = CurrentAnimTemp;
        _animator.Update(0.0f);
    }
    
    void ForceAnimTempEnd()
    {
        CurrentAnimTemp = 0;
        AnimTempBypassReset = false;
    }

    float AnimSign(float Float) => (Mathf.Round(Float) == 0) ? 0f : (Mathf.Abs(Float) / Float);
}

public interface IEntityDamage
{
    void GetHurt(float damage);
    
    void Die();
}