// using Unity.VisualScripting;
// #if UNITY_EDITOR
//     using UnityEditor;
// #endif
using Unity.Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float MoveGeneralFactor = 10f;
    [SerializeField] float MoveGroundSpd = 1f;
    [SerializeField] float MoveGroundAcc = 1f;
    Vector3 InputDir;
    Vector2 moveInput;
    [SerializeField] float GravSpd = 7f;
    [SerializeField] float YvelMax = -28f;

    Vector3 MoveVel;
    
    [SerializeField] float WeaponFireRate = 0.12f;
    float ShootAtkTimer;
    
    Weapon WeaponPrimary;
    [SerializeField] Weapon WeaponAbility;
    public int WeaponAbilityAmmo = 4;
    int WeaponAbilityAmmoMax;
    public float WeaponAbilityRechargeTime;
    [HideInInspector] public float Time2RechargeAbility;
    
    PlayerAimState _aimController;
    Health _health;
    
    [SerializeField] AudioSource _sfx;
    [SerializeField] AudioClip _sfxShoot;
    [SerializeField] AudioClip _sfxHurt;

    bool _isGrounded;
    bool _wasGrounded;
    [SerializeField] float _groundCheckYOffset = 0.125f;
    [SerializeField] LayerMask groundLayers;
    Vector3 _groundCheckPos;

    CharacterController _controller;
    [SerializeField] Animator _animator;
    CinemachineImpulseSource impulseSource;
    
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        WeaponPrimary = GetComponent<Weapon>();
        _health = GetComponent<Health>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        
        if (_sfx == null)
            _sfx = GetComponent<AudioSource>();
        if (_animator == null)
            _animator = GetComponent<Animator>();

        WeaponAbilityAmmoMax = WeaponAbilityAmmo;
    }

    void Update()
    {
        MoveMain();
        AttackMain();
        
        HandleAnimations();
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

        Gizmos.color = Color.indigo;
        Gizmos.DrawRay(transform.position, MoveVel *1.5f);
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
        
        MoveVel.x = Mathf.MoveTowards(MoveVel.x, InputDir.x *MoveGroundSpd, MoveGroundAcc *_dt);
        MoveVel.z = Mathf.MoveTowards(MoveVel.z, InputDir.z *MoveGroundSpd, MoveGroundAcc *_dt);

        // GRAVITY
        MoveVel.y = _isGrounded ? 0f : Mathf.MoveTowards(MoveVel.y, YvelMax, GravSpd);

        _controller.Move(MoveVel *_dt);
    }

    bool IsGrounded()
    {
        _groundCheckPos =  transform.position +Vector3.down *_groundCheckYOffset;
        return Physics.CheckSphere(_groundCheckPos, _controller.radius, groundLayers);
    }
    
    void AttackMain()
    {
        bool _atkinput = GameInputHandler.AttackIsHeld; 
        if (_atkinput)
        {
            if (ShootAtkTimer <= 0)
            {
                WeaponPrimary.Shoot();
                _sfx.PlayOneShot(_sfxShoot);
                ShootAtkTimer = WeaponFireRate;
                impulseSource.GenerateImpulse();
            }
        }
        
        bool _abilityinput = GameInputHandler.AbilityWasPressed;
        if (_abilityinput)
        {
            if (WeaponAbilityAmmo > 0)
            {
                WeaponAbility.Shoot();
                WeaponAbilityAmmo --;
                Time2RechargeAbility = WeaponAbilityRechargeTime;
            }
        }
        
        ShootAtkTimer -= Time.deltaTime;
        
        if (Time2RechargeAbility > 0)
        {
            Time2RechargeAbility -= Time.deltaTime;
        }
        else if (WeaponAbilityAmmo < WeaponAbilityAmmoMax)
        {
            WeaponAbilityAmmo ++;
            Time2RechargeAbility = WeaponAbilityRechargeTime;
        }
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