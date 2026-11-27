using UnityEngine;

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
    
    Vector2 EnemyMoveZig;
    [SerializeField] float enemyDetectPlayerRange = 4f;
    [SerializeField] bool EnemyPlayerDetected;
    [SerializeField] LayerMask enemyDetectPlayerLayer;
    Vector2 EnemyStrafeDir;
    float TimerEnemyStrafe;
    
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }
    
    void Start()
    {
        // StateCurrent = EnemyState.Appear;
        EnemyTarget = GameStateHandler.PlayerCurrent.transform;
        EntHp = EntHpMax;
        Debug.Log($"TIENE JUGADOR?? {EnemyTarget}");
    }
    
    void Update()
    {
        EnemyTargetExists = EnemyTarget != null;
        EnemyPlayerDetected = EnemyTargetExists ? Physics.CheckSphere(
                transform.position, enemyDetectPlayerRange, enemyDetectPlayerLayer) : false;
        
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(EnemyTargetPos, Vector3.one *0.3f);
        // Gizmos.DrawLine(transform.position, EnemyTargetPos);
        Vector3 _dirtoTarget = EnemyTargetPos - transform.position;
        Gizmos.DrawRay(transform.position, _dirtoTarget);
        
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
        
        if (EnemyPlayerDetected)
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
        
        if (!EnemyPlayerDetected)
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
