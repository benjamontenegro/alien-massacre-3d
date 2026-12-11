using Unity.Cinemachine;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] float _collradius = 4f;
    // AudioSource _sfx;
    
    public LayerMask CollideLayer;
    public LayerMask TargetLayer;
    [SerializeField] ParticleSystem FxDie;
    [SerializeField] AudioClip _sfxExplosion;
    [SerializeField] float ExplosionForce = 2.5f;
    
    public float bulDamage = 20f;
    // public string bulTargetTag;
    public float bulLifeTimer = 1f;
    public bool bulLifeDieImmediatly = true;
    public CinemachineImpulseSource impulseSource;

    // bool ExplosionActive = true;

    // void Awake()
    // {
    //     _coll = GetComponent<SphereCollider>();
    //     // _sfx = GetComponent<AudioSource>();
    // }

    void Start()
    {
        impulseSource.GenerateImpulse();
    }

    void Update()
    {
        Collider[] _collisions = Physics.OverlapSphere(
            transform.position, _collradius, TargetLayer);

        // int i = 0;
        for (int i = 0; i < _collisions.Length; i++)
        {
            Collider coll = _collisions[i];
            
            DealDamage(coll);
            // Debug.Log($"enemy {coll.gameObject.name}");
        }
        
        // Debug.Log($"EXPLOSIONAO ({_collisions.Length})");
        
        ParticleSystem fx = Instantiate(FxDie, transform.position, Quaternion.identity);
        fx.transform.localScale = (Vector3.one *_collradius) /4f;
        
        AudioSource.PlayClipAtPoint(_sfxExplosion, transform.position);
        
        if (bulLifeDieImmediatly)
            Destroy(gameObject);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _collradius);
    }

    public void DealDamage(Collider coll)
    {
        Vector3 _dir = coll.transform.position - transform.position;
        // float _finalspd = (_dir.magnitude);
        coll.TryGetComponent(out Health collhp);
        
        if (coll.TryGetComponent(out CharacterController _collCharacter))
            _collCharacter.Move(_dir.normalized *ExplosionForce + (Vector3.up *0.3f));
        
        float _dmg = collhp.IsPlayerHealth ? bulDamage /2f : bulDamage;
        
        coll.GetComponent<Health>().TakeDamage(_dmg);
    }
}
