using UnityEngine;

public class EnRegularController : MonoBehaviour, IEntityDamage
{
    [SerializeField] float MoveGeneralFactor = 10f;
    [SerializeField] float MoveGroundSpd = 0.5f;
    Vector3 MoveDirection;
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
    bool EnemyTargetExists;
    
    void Start()
    {
        EnemyTarget = GameStateHandler.PlayerCurrent.transform;
        EntHp = EntHpMax;
    }
    
    void Update()
    {
        EnemyTargetExists = EnemyTarget == null;
        MoveMain(EnemyTargetExists);
        TimerEntNoDmg += Time.deltaTime;
        
        _controller.Move(_moveVel *MoveGeneralFactor *Time.deltaTime);
    }
    
    #region METODOS
    #endregion
    
    void MoveMain(bool HasTarget)
    {
        float _dt = MoveGeneralFactor * Time.deltaTime;
        
        if (HasTarget)
        {
            Vector3 _dirtoTarget = EnemyTarget.position - transform.position;
            _dirtoTarget.Normalize();
            
            transform.localEulerAngles = Quaternion.Euler(_dirtoTarget) *Vector3.forward;
        }
        
        MoveDirection = transform.forward;
        _moveVel.x = MoveDirection.x *MoveGroundSpd *_dt;
        _moveVel.z = MoveDirection.z *MoveGroundSpd *_dt;
        
        _moveVel.y = IsGrounded() ? 0f : Mathf.MoveTowards(_moveVel.y, YvelMax, GravSpd);
    }
    
    bool IsGrounded()
    {
        _groundCheckPos =  transform.position +Vector3.down *_groundCheckYOffset;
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
