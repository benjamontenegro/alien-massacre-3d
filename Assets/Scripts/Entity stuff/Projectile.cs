// using Unity.Cinemachine;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [HideInInspector] public Vector3 moveDir = Vector3.forward;
    public float moveSpd;
    public float moveSpdRand = 0f;
    Vector3 moveDirectionFinal;
    
    [SerializeField] float gravSpd = 0f;
    [SerializeField] float gravSpdMax = 0f;
    
    Vector3 _velocity;
    
    public float bulDamage = 4f;
    // public string bulTargetTag;
    public float bulLifeTimer = 10f;
    
    [SerializeField] float moveColDetectRadius;
    public LayerMask CollideLayer;
    public LayerMask TargetLayer;
    // [SerializeField] bool bulSpawnOnDeath;
    // [HideInInspector]
    [SerializeField] GameObject SpawnDead;
    
    [SerializeField] ParticleSystem FxDie;
    
    Rigidbody _body;
    
    [SerializeField] AudioSource _sfx;
    [SerializeField] AudioClip _sfxDie;
    
    void Awake()
    {
        _body = GetComponent<Rigidbody>();
        if (_sfx == null)
            _sfx = GetComponent<AudioSource>();
    }
    
    void Start()
    {
        // APPLY VEL AND DIR HERE!!!
        moveDir.Normalize();
        transform.eulerAngles = new Vector3(
            moveDir.y, moveDir.x, transform.eulerAngles.z);
        
        moveDirectionFinal = moveDir *(moveSpd +Random.Range(-moveSpdRand, moveSpdRand));
        _velocity = moveDirectionFinal;
    }
    
    void FixedUpdate()
    {
        bool _collided = Physics.CheckSphere(
            transform.position, moveColDetectRadius, CollideLayer);
        
        if (_collided)
        {
            // Physics.SphereCast(transform.position, moveColDetectRadius, 
            //     transform.forward, out RaycastHit _hit, 0f, TargetLayer);
            // _hit.collider.gameObject.GetComponent<Health>().TakeDamage(bulDamage);
                        
            Collider _coll = GetCollision(Physics.OverlapSphere(transform.position, 
                moveColDetectRadius, TargetLayer));
                
            if (_coll != null)
                _coll.gameObject.GetComponent<Health>().TakeDamage(bulDamage);
            
            // Debug.Log(_hit.collider.gameObject.name + " " + _hit.collider.gameObject.tag);
            
            Die();
        }
        
        _velocity.y = Mathf.MoveTowards(_velocity.y, 
            _velocity.y += gravSpdMax, gravSpd *Time.fixedDeltaTime);
        
        _body.MovePosition(_body.position + _velocity *Time.fixedDeltaTime);
    }
    
    Collider GetCollision(Collider[] hitlist)
    {
        Collider _hitclose = null;
        
        if (hitlist.Length > 0)
        {
            float _mdist = float.MaxValue;
            foreach (Collider col in hitlist)
            {
                float dist = col.transform.position.sqrMagnitude - transform.position.sqrMagnitude;
                if (dist < _mdist)
                {
                    _mdist = dist;
                    _hitclose = col;
                }
            }
        }
        
        return _hitclose;
    }
    
    void Update()
    {
        bulLifeTimer -= Time.deltaTime;
        if (bulLifeTimer <= 0)
            Die();
    }
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, moveColDetectRadius);
    }
    
    #region METOOS ##################################
    #endregion
    
    void Die()
    {
        if (_sfxDie != null)
            AudioSource.PlayClipAtPoint(_sfxDie, transform.position);
        Instantiate(FxDie, transform.position, Quaternion.identity);
        
        if (SpawnDead != null)
        {
            GameObject _spawn = Instantiate(SpawnDead, 
                transform.position, Quaternion.identity);
        }
        
        Destroy(gameObject);
    }
}
