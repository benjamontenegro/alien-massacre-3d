using UnityEngine;

public class BulProjectileController : MonoBehaviour
{
    Vector3 moveDir = Vector3.forward;
    [SerializeField] float moveSpd;
    
    float moveColDetectRadius;
    [SerializeField] LayerMask moveColLayer;
    [SerializeField] ParticleSystem FxDie;
    
    Rigidbody _body;
    
    void Awake()
    {
        _body = GetComponent<Rigidbody>();
    }
    
    void Start()
    {
        // APPLY VEL AND DIR HERE!!!
        moveDir.Normalize();
        transform.eulerAngles = new Vector3(
            moveDir.y, moveDir.x, transform.eulerAngles.z);
        _body.linearVelocity = moveDir *moveSpd;
    }
    
    void Update()
    {
        bool _collided = Physics.CheckSphere(
            transform.position, moveColDetectRadius, moveColLayer);
        
        if (_collided)
        {
            Instantiate(FxDie, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
