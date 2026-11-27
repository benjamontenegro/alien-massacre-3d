using UnityEngine;

public class EnRegularController : MonoBehaviour, IEntityDamage
{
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
    
    Transform EnemyTarget;
    Vector3 EnemyTargetPos;
    bool EnemyTargetExists;
    
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }
    
    void Start()
    {
        EnemyTarget = GameStateHandler.PlayerCurrent.transform;
        EntHp = EntHpMax;
        Debug.Log($"TIENE JUGADOR?? {EnemyTarget}");
    }
    
    void Update()
    {
        EnemyTargetExists = EnemyTarget != null;
        MoveMain(EnemyTargetExists);
        TimerEntNoDmg += Time.deltaTime;   
    }
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(EnemyTargetPos, Vector3.one *0.3f);
        // Gizmos.DrawLine(transform.position, EnemyTargetPos);
        Vector3 _dirtoTarget = EnemyTargetPos - transform.position;
        Gizmos.DrawRay(transform.position, _dirtoTarget);
    }
    
    #region METODOS
    #endregion
    
    void MoveMain(bool HasTarget)
    {
        float _dt = MoveGeneralFactor * Time.deltaTime;
        
        if (HasTarget)
        {
            EnemyTargetPos = EnemyTarget.position;
            Vector3 _dir = new Vector3(
                EnemyTargetPos.x - transform.position.x,
                transform.position.y,
                EnemyTargetPos.z - transform.position.z
            ).normalized;
            
            // transform.rotation = Quaternion.LookRotation(_dir);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(_dir), 0.4f);
        }
        
        AxisDir = transform.forward *1;
        _moveVel.x = AxisDir.x *MoveGroundSpd *_dt;
        _moveVel.z = AxisDir.z *MoveGroundSpd *_dt;
        
        _moveVel.y = IsGrounded() ? 0f : Mathf.MoveTowards(_moveVel.y, YvelMax, GravSpd);
        
        _controller.Move(_moveVel *_dt);
    }
    
    bool IsGrounded()
    {
        _groundCheckPos = transform.position +Vector3.down *_groundCheckYOffset;
        return Physics.CheckSphere(_groundCheckPos, _controller.radius, groundLayers);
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
