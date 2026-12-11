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
    IAimState SightAimState;
    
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
    // float EnemyTargetRange;
    
    // [SerializeField] float enemyStrafePlayerRange = 4f;
    // [SerializeField] float enemyRetreatPlayerRange = 0.5f;
    [SerializeField] LayerMask EnemySightTargetLayer;
    
    // ########################################################
    
    [Header("Comportamiento del movimiento")]
    [SerializeField] Transform MovePosTarget;
    float TimeToMovePos;
    [SerializeField] float MovePosTargetRate = 3f;
    [SerializeField] Transform MovePosTargetLimits;
}
