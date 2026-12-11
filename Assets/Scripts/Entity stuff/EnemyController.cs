// using Unity.VisualScripting;s
// using UnityEditor;
// using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
// using UnityEngine.Rendering;

public class EnemyController : MonoBehaviour
{
    enum EnemyState {NULL = -1, Appear, Chase, Strafe, Attack, Idle}
    
    [SerializeField] float MoveGeneralFactor = 10f;
    [SerializeField] float MoveGroundSpd = 0.5f;
    Vector3 MoveDir;
    [SerializeField] float GravSpd = 0.1f;
    [SerializeField] float YvelMax = -2.7f;
    
    Vector3 _moveVel;
    
    [SerializeField] float _groundCheckYOffset = 0.5f;
    [SerializeField] LayerMask groundLayers;
    Vector3 _groundCheckPos;
    
    CharacterController _controller;
    NavMeshAgent _navHelper;
    IAimState _aimState;
    
    Health _health;
    
    Weapon _weapon;
    
    [SerializeField] AudioSource _sfx;
    [SerializeField] AudioClip _sfxShoot;
    
    float StateTimer;
    EnemyState StateCurrent;
    EnemyState StatePrev;
    bool StateIsNew;
    
    Transform EnemyTarget;
    bool EnemyTargetExists;
    Vector3 EnemyTargetPos;
    LayerMask EnemyTargetLayer;
    float EnemyTargetRange;
    
    float TimerEnemyTargetPath;
    float EnemyTargetPathInterv = 1.5f;
    
    bool EnemyPlayerInSight;
    bool EnemyPlayerInRange;
    [SerializeField] float enemyStrafePlayerRange = 4f;
    [SerializeField] float enemyRetreatPlayerRange = 0.5f;
    [SerializeField] LayerMask EnemySightTargetLayer;
    
    Vector2 EnemyStrafeDir;
    float TimerEnemyStrafe;
    
    [SerializeField] float AttackTime = 2.5f;
    float EnemyTime2Attack;
    
    [SerializeField] float AttackShootRate = 0.15f;
    [SerializeField] int EnemyAttackBurstAmount = 3;
    float ShootBurstTimer;
    int ShootBurstAmount;
    
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _aimState = GetComponent<IAimState>();
        _weapon = GetComponent<Weapon>();
        _health = GetComponent<Health>();
        
        if (_sfx == null)
            _sfx = GetComponent<AudioSource>();
        
        _navHelper = GetComponent<NavMeshAgent>();
        _navHelper.updatePosition = false;
        _navHelper.updateRotation = false;
    }
    
    void Start()
    {
        EnemyTarget = GameStateHandler.PlayerCurrent.transform;
        if (EnemyTarget != null)
            EnemyTargetLayer = 1 << EnemyTarget.gameObject.layer;
        // Debug.Log($"TIENE JUGADOR?? {EnemyTarget}");
    }
    
    void Update()
    {    
        EnemyTargetExists = EnemyTarget != null;
        
        if (EnemyTargetExists) // UPDATE TARGET STATS
        {
            EnemyTargetPos = EnemyTarget.position;
            EnemyTargetRange = Vector3.Magnitude(transform.position - EnemyTargetPos);
            
            bool _sight = Physics.Raycast(
                transform.position, EnemyTargetPos -transform.position,
                out RaycastHit _hit, EnemySightTargetLayer); 
            
            EnemyPlayerInSight = _sight && _hit.collider.CompareTag("Player"); 
            // REVISAR SI ENTRE EL JUGADOR Y ESTO HAY UN OBSTACULO
            
            // EnemyPlayerInRange = Physics.CheckSphere(
            //     transform.position, enemyStrafePlayerRange, EnemyTargetLayer); 
            EnemyPlayerInRange = EnemyTargetRange <= enemyStrafePlayerRange;
            // ESTA CERCA DE EL?
            
            // BUSCAR AL JUGADOR
            DoPathfinding();
        }
        
        // ESTADO/COMPORTAMIENTO
        ManageStateMachine();
        switch (StateCurrent)
        {
            case EnemyState.Appear: default: MoveAppear(); break;
            case EnemyState.Chase: MoveChase(); break;
            case EnemyState.Strafe: MoveStrafe(); break;
            case EnemyState.Attack: MoveAttacking(); break;
        }
        
        _controller.Move(_moveVel *MoveGeneralFactor * Time.deltaTime);
    }
    
    void OnDrawGizmosSelected()
    {
        // Gizmos.color = Color.yellow;
        // for (int i = 0; i < _navHelper.path.corners.Length - 1; i++)
        // {
        //     Gizmos.DrawLine(_navHelper.path.corners[i], _navHelper.path.corners[i + 1]);
        // }
        
        Vector3 _raydir = EnemyTargetPos -transform.position;
        // Ray _targetray = new Ray(transform.position, _raydir.normalized *enemyStrafePlayerRange);
        
        Gizmos.color = Color.darkGray;
        _groundCheckPos = transform.position +Vector3.down *_groundCheckYOffset;
        Gizmos.DrawWireSphere(_groundCheckPos, 0.5f);
        
        // Gizmos.color = EnemyPlayerInSight ? Color.red : Color.orange;
        // Gizmos.DrawRay(_targetray);
        
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, enemyStrafePlayerRange);
        Gizmos.DrawWireSphere(transform.position, enemyRetreatPlayerRange);
        // Handles.Label(transform.position, $"STATE {StateCurrent} \nTIME {StateTimer}");
    }
    
    #region METODOS #########################################
    #endregion
    
    #region ESTADOS
    // # # # # # # # # # # # # # # # # # # # # # # # # 
    // # # # # # # # # # # # # # # # # # # # # # # # # 
    
    void MoveChase()
    {
        float _mspd = MoveGroundSpd;
        RotateToTarget(!EnemyPlayerInSight);
        
        MoveDir = transform.forward;
        
        // if (EnemyPlayerInSight && EnemyTargetRange < enemyRetreatPlayerRange)
        //     _mspd = -MoveGroundSpd;
        
        _moveVel.x = MoveDir.x *_mspd;
        _moveVel.z = MoveDir.z *_mspd;
        
        MoveVelGrav();
        
        TriggerAttackState(0);
        
        if (EnemyPlayerInSight && EnemyPlayerInRange && StateTimer >= 0.5f)
            StateCurrent = EnemyState.Strafe;
    }
    
    void MoveStrafe()
    {             
        float _mspd = MoveGroundSpd;
        RotateToTarget();
        
        TimerEnemyStrafe -= Time.deltaTime;
        if (TimerEnemyStrafe < 0)
        {
            TimerEnemyStrafe = Random.Range(0.5f, 2f);
            EnemyStrafeDir = new Vector2(
                1f *Mathf.Sign(Random.Range(-0.9f, 0.9f)),
                Random.Range(-0.5f, 0.5f)
            );
        }
        
        EnemyStrafeDir = Vector2.Lerp(EnemyStrafeDir, Vector2.zero, 0.02f);
        MoveDir = (transform.forward *EnemyStrafeDir.y) + (transform.right *EnemyStrafeDir.x);
        
        if (EnemyPlayerInSight && EnemyTargetRange < enemyRetreatPlayerRange)
        {
            _mspd = -MoveGroundSpd;
            MoveDir = transform.forward;
        }
        
        _moveVel.x = MoveDir.x *_mspd;
        _moveVel.z = MoveDir.z *_mspd;
        
        MoveVelGrav();
        
        TriggerAttackState(-1.5f);
        
        if ((!EnemyPlayerInSight || !EnemyPlayerInRange) && StateTimer >= 0.5f)
            StateCurrent = EnemyState.Chase;
    }
    
    void MoveAppear()
    {
        MoveDir = transform.forward;
        
        _moveVel.x = Mathf.Lerp(_moveVel.x, 0, 0.5f);
        _moveVel.z = Mathf.Lerp(_moveVel.z, 0, 0.5f);
        MoveVelGrav();
        
        if (StateTimer >= 1f)
        {
            StateCurrent = EnemyState.Chase;
        }
    }
    
    void MoveAttacking()
    {
        if (StateIsNew)
        {
            ShootBurstTimer = 0.5f;
            StateIsNew = !StateIsNew;
            ShootBurstAmount = EnemyAttackBurstAmount;
        }
        
        RotateToTarget();
        
        MoveDir = transform.forward;
        
        _moveVel.x = Mathf.Lerp(_moveVel.x, 0, 0.5f);
        _moveVel.z = Mathf.Lerp(_moveVel.z, 0, 0.5f);
        
        MoveVelGrav();
        
        ShootBurstTimer -= Time.deltaTime;
        if (ShootBurstTimer <= 0)
        {
            if (ShootBurstAmount > 0)
            {
                _sfx.PlayOneShot(_sfxShoot);
                _weapon.Shoot();
                
                ShootBurstAmount --;
                ShootBurstTimer = ShootBurstAmount == 0 ? 
                    0.5f : AttackShootRate;
            }
            else
            {
                StateCurrent = EnemyState.Chase;
            }
        }
        
    }
    
    // # # # # # # # # # # # # # # # # # # # # # # # # 
    // # # # # # # # # # # # # # # # # # # # # # # # # 
    #endregion
    
    void TriggerAttackState(float intev)
    {
        
        if (_aimState.TargetIsInSight() || EnemyTime2Attack > 1)
            EnemyTime2Attack -= Time.deltaTime;
        else
            EnemyTime2Attack = 1f;

        if (EnemyTime2Attack <= 0)
        {
            StateCurrent = EnemyState.Attack;
            StatePrev = EnemyState.NULL;
            EnemyTime2Attack = AttackTime +Random.Range(-intev, intev);
        }
    }

    void MoveVelGrav() => _moveVel.y = IsGrounded() ? 0f 
        : Mathf.MoveTowards(_moveVel.y, YvelMax, GravSpd);

    void RotateToTarget(bool toNav = false)
    {
        Vector3 _target = toNav ? _navHelper.steeringTarget : EnemyTargetPos;
        float _navsmooth = toNav ? 2.5f : 45f;
        
        Vector3 _dir = new Vector3(
            _target.x - transform.position.x, 0, _target.z - transform.position.z
        ).normalized;
        
        // transform.rotation = Quaternion.LookRotation(_dir);
        if (_dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(_dir), _navsmooth);
    }

    bool IsGrounded()
    {
        _groundCheckPos = transform.position +Vector3.down *_groundCheckYOffset;
        return Physics.CheckSphere(_groundCheckPos, 0.5f, groundLayers);
    }
    
    void DoPathfinding()
    {
        // PATHFINDEAR CUANDO NO ENCUENTRA A SU OBJETIVO
        TimerEnemyTargetPath -= Time.deltaTime;
        
        if (!EnemyPlayerInSight && TimerEnemyTargetPath < 0)
        {
            _navHelper.Warp(transform.position);
            _navHelper.SetDestination(EnemyTargetPos);
            TimerEnemyTargetPath = EnemyTargetPathInterv;
        }
    }
    
    void ManageStateMachine()
    {
        StateIsNew = StatePrev != StateCurrent;
        StateTimer = StateIsNew ? 0 : StateTimer +Time.deltaTime;
        StatePrev = StateCurrent;
    }
    
    // #################################################
}
