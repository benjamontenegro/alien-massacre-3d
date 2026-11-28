using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Vector3 moveDir = Vector3.forward;
    public float moveSpd;
    public float moveSpdRand = 0f;
    Vector3 moveDirectionFinal;
    
    float bulLifeTimer = 10f;
    
    [SerializeField] float moveColDetectRadius;
    [SerializeField] LayerMask moveColLayer;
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
    }
    
    void FixedUpdate()
    {
        bool _collided = Physics.CheckSphere(
            transform.position, moveColDetectRadius, moveColLayer);
        
        if (_collided)
            Die();
        
        _body.MovePosition(_body.position + moveDirectionFinal *Time.fixedDeltaTime);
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
        AudioSource.PlayClipAtPoint(_sfxDie, transform.position);
        Instantiate(FxDie, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
