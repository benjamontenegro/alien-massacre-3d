// using Unity.VisualScripting;s
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
// using UnityEngine.Rendering;

public class EnemyController : MonoBehaviour, IEntityDamage
{
    enum EnemyState {Appear, Chase, Strafe}
    
    [SerializeField] float MoveGeneralFactor = 10f;
    [SerializeField] float MoveGroundSpd = 0.5f;
    Vector3 AxisDir;
    [SerializeField] float GravSpd = 0.1f;
    [SerializeField] float YvelMax = -2.7f;
    
    Vector3 _moveVel;
    
    [SerializeField] float _groundCheckYOffset = 0.77f;
    [SerializeField] LayerMask groundLayers;
    Vector3 _groundCheckPos;
    
    CharacterController _controller;
    NavMeshAgent _navHelper;
    IAimState _aimState;
    WeaponController _weapon;
    
    [SerializeField] AudioSource _sfx;
    [SerializeField] AudioClip _sfxShoot;
    
    float EntHp;
    public float GetEnemyHp() => EntHp;
    float EntHpMax = 100f;
    float TimerEntNoDmg;
    
    float StateTimer;
    EnemyState StateCurrent;
    EnemyState StatePrev;
    bool StateIsNew;
    
    Transform EnemyTarget;
    bool EnemyTargetExists;
    Vector3 EnemyTargetPos;
    LayerMask EnemyTargetLayer;
    
    float TimerEnemyTargetPath;
    [SerializeField] float EnemyTargetPathInterv;
    
    bool EnemyPlayerInSight;
    bool EnemyPlayerInRange;
    [SerializeField] float enemyDetectPlayerRange = 4f;
    [SerializeField] LayerMask EnemySightTargetLayer;
    
    Vector2 EnemyStrafeDir;
    float TimerEnemyStrafe;
    
    [SerializeField] float EnemyAtkInterv = 2.5f;
    float TimerAtk;
    
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _aimState = GetComponent<IAimState>();
        _weapon = GetComponent<WeaponController>();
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
        
        EntHp = EntHpMax;
        // Debug.Log($"TIENE JUGADOR?? {EnemyTarget}");
    }
    
    void Update()
    {    
        EnemyTargetExists = EnemyTarget != null;
        if (EnemyTargetExists) // UPDATE TARGET STATS
        {
            EnemyTargetPos = EnemyTarget.position;
            
            bool _sight = Physics.Raycast(
                transform.position, EnemyTargetPos -transform.position,
                out RaycastHit _hit, EnemySightTargetLayer); 
            EnemyPlayerInSight = _sight && _hit.collider.CompareTag("Player"); 
            // REVISAR SI ENTRE EL JUGADOR Y ESTO HAY UN OBSTACULO
            
            EnemyPlayerInRange = Physics.CheckSphere(
                transform.position, enemyDetectPlayerRange, EnemyTargetLayer); 
            // ESTA CERCA DE EL?
        }
        
        if (TimerEnemyTargetPath < 0 && !EnemyPlayerInSight)
        {
            _navHelper.Warp(transform.position);
            _navHelper.SetDestination(EnemyTargetPos);
            
            // Debug.Log("NAV MESH SET DEST CALLED");
            TimerEnemyTargetPath = EnemyTargetPathInterv;
        }
        else
            TimerEnemyTargetPath -= Time.deltaTime;
        
        ManageStateMachine();
        switch (StateCurrent)
        {
            case EnemyState.Appear: MoveAppear(); break;
            case EnemyState.Chase: MoveChase(); break;
            case EnemyState.Strafe: MoveStrafe(); break;
        }
        
        _controller.Move(_moveVel *MoveGeneralFactor * Time.deltaTime);
        TimerEntNoDmg += Time.deltaTime;   
    }
    
    void OnDrawGizmos()
    {
        // Gizmos.color = Color.yellow;
        // for (int i = 0; i < _navHelper.path.corners.Length - 1; i++)
        // {
        //     Gizmos.DrawLine(_navHelper.path.corners[i], _navHelper.path.corners[i + 1]);
        // }
        
        Vector3 _raydir = EnemyTargetPos -transform.position;
        Ray _targetray = new Ray(transform.position, _raydir.normalized *enemyDetectPlayerRange);
        
        Gizmos.color = EnemyPlayerInSight ? Color.red : Color.orange;
        Gizmos.DrawRay(_targetray);
        Gizmos.color = Color.gray;
        
        Gizmos.DrawWireSphere(transform.position, enemyDetectPlayerRange);
        Handles.Label(transform.position, $"STATE {StateCurrent} \nTIME {StateTimer}");
    }
    
    #region METODOS #########################################
    #endregion
    
    #region ESTADOS 
        void MoveChase()
        {
            RotateToTarget(!EnemyPlayerInSight);
            
            AxisDir = transform.forward;
            
            _moveVel.x = AxisDir.x *MoveGroundSpd;
            _moveVel.z = AxisDir.z *MoveGroundSpd;
            
            MoveVelGrav();
            
            Attack(0);
            
            if (EnemyPlayerInSight && EnemyPlayerInRange && StateTimer >= 0.5f)
                StateCurrent = EnemyState.Strafe;
                
        }
        
        void MoveStrafe()
        {             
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
            AxisDir = (transform.forward *EnemyStrafeDir.y) + (transform.right *EnemyStrafeDir.x);
            
            _moveVel.x = AxisDir.x *MoveGroundSpd;
            _moveVel.z = AxisDir.z *MoveGroundSpd;
            MoveVelGrav();
            
            Attack(-1.5f);
            
            if ((!EnemyPlayerInSight || !EnemyPlayerInRange) && StateTimer >= 0.5f)
                StateCurrent = EnemyState.Chase;
        }
        
        void MoveAppear()
        {
            AxisDir = transform.forward;
            
            _moveVel.x = Mathf.Lerp(_moveVel.x, 0, 0.5f);
            _moveVel.z = Mathf.Lerp(_moveVel.z, 0, 0.5f);
            MoveVelGrav();
            
            if (StateTimer >= 1f)
            {
                StateCurrent = EnemyState.Chase;
            }
        }
        
    #endregion
    
    void Attack(float IntervAmount)
    {
        bool _canshoot = _aimState.TargetIsInSight();
        TimerAtk = (!_canshoot && TimerAtk <= 0.9f) ? 0.9f : TimerAtk -Time.deltaTime;
        
        if (TimerAtk <= 0)
        {
            _sfx.PlayOneShot(_sfxShoot);
            _weapon.Shoot();
            TimerAtk = EnemyAtkInterv +Random.Range(1f, 1.5f) +IntervAmount;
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
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, Quaternion.LookRotation(_dir), _navsmooth
        );
    }

    bool IsGrounded()
    {
        _groundCheckPos = transform.position +Vector3.down *_groundCheckYOffset;
        return Physics.CheckSphere(_groundCheckPos, _controller.radius, groundLayers);
    }
    
    void ManageStateMachine()
    {
        StateIsNew = StatePrev != StateCurrent;
        StateTimer = StateIsNew ? 0 : StateTimer +Time.deltaTime;
        StatePrev = StateCurrent;
    }
    
    // #################################################

    public void Die()
    {
        Destroy(gameObject);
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
}
