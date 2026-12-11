// using System;
using UnityEngine;
public class EnemyUfoController : MonoBehaviour
{
    enum EnemyState {NULL = -1, Appear, Move, AttackBullet, AttackBomb}
    
    float MoveGeneralFactor = 10f;
    [SerializeField] float BaseMoveSpd = 2.3f;
    Vector3 BaseMoveDir;
    
    Vector3 _moveVel;
    Vector3 _groundCheckPos;
    
    CharacterController Controller;
    [SerializeField] IAimState SightAimState;
    
    Health health;
    [SerializeField] Weapon WeaponLaser;
    [SerializeField] Weapon WeaponBomb;
    
    [SerializeField] AudioSource _sfx;
    [SerializeField] AudioClip _sfxShoot;
    
    float StateTimer;
    EnemyState StateCurrent;
    EnemyState StatePrev;
    bool StateIsNew;
    
    Transform EnemyTarget;
    bool EnemyTargetExists;
    Vector3 EnemyTargetPos;
    // float EnemyTargetRange;
    
    // [SerializeField] float enemyStrafePlayerRange = 4f;
    // [SerializeField] float enemyRetreatPlayerRange = 0.5f;
    [SerializeField] LayerMask EnemySightTargetLayer;
    
    // ########################################################
    
    [Header("Comportamiento del movimiento")]
    Vector3 MovePosTarget;
    float TimeToMovePos;
    [SerializeField] float MovePosTargetRate = 3f;
    [SerializeField] Transform MovePosTargetLimits;
    
    [SerializeField] float AttackTime = 5f;
    float EnemyTime2Attack;
    
    [SerializeField] float AttackShootRate = 0.03f;
    [SerializeField] int EnemyAttackBurstAmount = 3;
    float ShootBurstTimer;
    int ShootBurstAmount;
    

    void Awake()
    {
        Controller = GetComponent<CharacterController>();
        health = GetComponent<Health>();
        if (_sfx == null)
            _sfx = GetComponent<AudioSource>();
    }

    void Start()
    {
        EnemyTarget = GameStateHandler.PlayerCurrent.transform;
        MovePosTargetLimits = GameObject.FindWithTag("AirMovementLimit").transform;
        
        SetNewTargetPos();
    }

    void Update()
    {
        EnemyTargetExists = EnemyTarget != null;
        
        if (EnemyTargetExists)
        {
            EnemyTargetPos = EnemyTarget.position;
            
        }
        
        ManageStateMachine();
        switch (StateCurrent)
        {
            case EnemyState.Appear: default: MoveAppear(); break;
            case EnemyState.Move: Move(); break;
            case EnemyState.AttackBullet: MoveAttackBullets(); break;
        }
        
        Controller.Move(_moveVel *MoveGeneralFactor * Time.deltaTime);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 _limits = MovePosTargetLimits.localScale;
        Gizmos.color = Color.pink;
        Gizmos.DrawWireCube(MovePosTargetLimits.position, _limits);
        
        Gizmos.DrawWireSphere(MovePosTarget, 2f);
        Gizmos.DrawSphere(MovePosTarget, 1f);
    }

    #region METODOS #########################################################
    #endregion

    void Move()
    {
        if (StateIsNew)
        {
            TimeToMovePos = MovePosTargetRate;
            StateIsNew = !StateIsNew;
        }
        
        RotateToTarget();
        
        Vector3 toPos = MovePosTarget;
        Vector3 toPosDir = Vector3.Normalize(toPos - transform.position);
        
        if (TimeToMovePos <= 0)
        {
            SetNewTargetPos();
            TimeToMovePos = MovePosTargetRate;
        }
        TimeToMovePos -= Time.deltaTime;
        
        BaseMoveDir = transform.forward;
        
        _moveVel.x = Mathf.Lerp(_moveVel.x, toPosDir.x *BaseMoveSpd, 0.2f );
        _moveVel.z = Mathf.Lerp(_moveVel.z, toPosDir.z *BaseMoveSpd, 0.2f );
        _moveVel.y = Mathf.Lerp(_moveVel.y, toPosDir.y *BaseMoveSpd, 0.2f );
        
        TriggerAttackState(2f);
    }
    
    void MoveAppear()
    {
        BaseMoveDir = transform.forward;
        
        _moveVel.x = Mathf.Lerp(_moveVel.x, 0, 0.5f);
        _moveVel.z = Mathf.Lerp(_moveVel.z, 0, 0.5f);
        _moveVel.y = Mathf.Lerp(_moveVel.y, 0, 0.5f);
        // MoveVelGrav();
        
        if (StateTimer >= 1f)
        {
            StateCurrent = EnemyState.Move;
        }
    }
    
    void MoveAttackBullets()
    {
        if (StateIsNew)
        {
            ShootBurstAmount = EnemyAttackBurstAmount;
            ShootBurstTimer = 1f;
            StateIsNew = !StateIsNew;
        }
        
        RotateToTarget();
        
        BaseMoveDir = transform.forward;
        
        _moveVel.x = Mathf.Lerp(_moveVel.x, 0, 0.5f);
        _moveVel.z = Mathf.Lerp(_moveVel.z, 0, 0.5f);
        _moveVel.y = Mathf.Lerp(_moveVel.y, 0, 0.5f);
        
        ShootBurstTimer -= Time.deltaTime;
        if (ShootBurstTimer <= 0)
        {
            if (ShootBurstAmount > 0)
            {
                _sfx.PlayOneShot(_sfxShoot);
                WeaponLaser.Shoot();
                
                ShootBurstAmount --;
                ShootBurstTimer = ShootBurstAmount == 0 ? 
                    0.5f : AttackShootRate;
            }
            else
            {
                StateCurrent = EnemyState.Move;
            }
        }
        
    }
    
    // ###############################################
    // ###############################################
    // ###############################################
    
    void TriggerAttackState(float intev)
    {
        EnemyTime2Attack -= Time.deltaTime;

        if (EnemyTime2Attack <= 0)
        {
            StateCurrent = EnemyState.AttackBullet;
            StatePrev = EnemyState.NULL;
            EnemyTime2Attack = AttackTime +Random.Range(-intev, intev);
        }
    }
    
    void SetNewTargetPos()
    {
        Vector3 _newpos = new Vector3(
            (Random.value -0.5f) * MovePosTargetLimits.localScale.x,
            (Random.value -0.5f) * MovePosTargetLimits.localScale.y,
            (Random.value -0.5f) * MovePosTargetLimits.localScale.z
        );
        
        MovePosTarget =  MovePosTargetLimits.position + _newpos;
    }
        
    void RotateToTarget()
    {
        Vector3 _target = EnemyTargetPos;
        float _navsmooth = 4f;
        
        Vector3 _dir = new Vector3(
            _target.x - transform.position.x, 0,
            _target.z - transform.position.z
        ).normalized;
        
        // transform.rotation = Quaternion.LookRotation(_dir);
        if (_dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(_dir), _navsmooth);
    }
    
    void ManageStateMachine()
    {
        StateIsNew = StatePrev != StateCurrent;
        StateTimer = StateIsNew ? 0 : StateTimer +Time.deltaTime;
        StatePrev = StateCurrent;
    }
    
}
