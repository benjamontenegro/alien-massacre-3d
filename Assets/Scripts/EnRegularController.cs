using UnityEngine;
using UnityEngine.AI;
// using UnityEngine.Rendering;

public class EnRegularController : MonoBehaviour, IEntityDamage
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
    
    float EntHp;
    public float GetEnemyHp() => EntHp;
    float EntHpMax = 100f;
    float TimerEntNoDmg;
    
    float StateTimer;
    EnemyState StateCurrent;
    EnemyState StatePrev;
    bool StateIsNew;
    
    Transform EnemyTarget;
    Vector3 EnemyTargetPos;
    bool EnemyTargetExists;
    bool EnemyLookatTarget;
    float TimerEnemyTargetGetPath;
    
    Vector2 EnemyMoveZig;
    [SerializeField] float enemyDetectPlayerRange = 4f;
    bool EnemyPlayerOnSight;
    LayerMask EnemyLookatTargetLayer;
    [SerializeField] LayerMask enemyDetectPlayerLayer;
    Vector2 EnemyStrafeDir;
    float TimerEnemyStrafe;
    
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _navHelper = GetComponent<NavMeshAgent>();
        _navHelper.updatePosition = false;
        _navHelper.updateRotation = false;
    }
    
    void Start()
    {
        // StateCurrent = EnemyState.Appear;
        
        EntHp = EntHpMax;
        // Debug.Log($"TIENE JUGADOR?? {EnemyTarget}");
    }
    
    void Update()
    {
        EnemyTargetExists = EnemyTarget != null;
        // Physics.Raycast(transform.position, EnemyTarget.position -transform.position,
        //     enemyDetectPlayerRange, enemyDetectPlayerLayer);
        
        RaycastHit _hit = new RaycastHit();
        
        bool _raytarget = EnemyTargetExists ? Physics.Raycast(
            transform.position, EnemyTarget.position -transform.position,
            out _hit, enemyDetectPlayerLayer) : false; // VE AL JUGADOR???
        
        bool _didhit = EnemyTargetExists ? Physics.CheckSphere(
            transform.position,
            enemyDetectPlayerRange, enemyDetectPlayerLayer) : false; // ESTA CERCA DE EL?
        
        bool _hitwall = EnemyTargetExists ? (_raytarget && !_hit.collider.CompareTag("Player")) : false;
        
        EnemyPlayerOnSight = (EnemyTargetExists && !_hitwall) ? _didhit : false;
        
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
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, enemyDetectPlayerRange);
    }
    
    #region METODOS
    #endregion
    
    void MoveChase()
    {
        if (EnemyTargetExists)
            RotateToTarget();
        
        AxisDir = transform.forward;
        
        _moveVel.x = AxisDir.x *MoveGroundSpd;
        _moveVel.z = AxisDir.z *MoveGroundSpd;
        
        MoveVelGrav();
        
        if (EnemyPlayerOnSight && StateTimer >= 0.1f)
            StateCurrent = EnemyState.Strafe;
    }
    
    void MoveStrafe()
    {             
        if (EnemyTargetExists)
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
        
        if (!EnemyPlayerOnSight && StateTimer >= 0.1f)
            StateCurrent = EnemyState.Chase;
    }
    
    void MoveAppear()
    {
        AxisDir = transform.forward;
        
        _moveVel.x = Mathf.Lerp(_moveVel.x, 0, 0.5f);
        _moveVel.z = Mathf.Lerp(_moveVel.z, 0, 0.5f);
        MoveVelGrav();
        
        if (StateTimer >= 2f)
        {
            StateCurrent = EnemyState.Chase;
        }
    }

    void MoveVelGrav() => _moveVel.y = IsGrounded() ? 0f : Mathf.MoveTowards(_moveVel.y, YvelMax, GravSpd);

    void RotateToTarget()
    {
        EnemyTargetPos = EnemyTarget.position;
        Vector3 _dir = new Vector3(
            EnemyTargetPos.x - transform.position.x,
            0,
            EnemyTargetPos.z - transform.position.z
        ).normalized;
        
        transform.rotation = Quaternion.LookRotation(_dir);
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
