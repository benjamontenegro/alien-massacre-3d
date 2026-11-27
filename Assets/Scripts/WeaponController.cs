using System.Collections;
// using Unity.Mathematics;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] Transform AtkShootOrigin;
    PlayerAimState _AimState;
    // [SerializeField] Vector3 AtkShootOffset;
    [SerializeField] float AtkShootMaxRange = 200f;
    [SerializeField] LayerMask AtkHitMask;
    
    [SerializeField] ParticleSystem FxHitBullet;
    [SerializeField] ParticleSystem FxMuzzleFlash;
    [SerializeField] TrailRenderer FxBulletTrail;
    
    void Awake()
    {
        _AimState = GetComponent<PlayerAimState>();
    }
    
    public void Shoot()
    {
        Vector3 _dir = GetAtkDirection();
        bool _hitscan = Physics.Raycast(
            AtkShootOrigin.position, _dir, out RaycastHit _hit, AtkShootMaxRange, AtkHitMask);
        Instantiate(FxMuzzleFlash, AtkShootOrigin.position, Quaternion.LookRotation(_dir));
        
        if (_hitscan)
        {
            TrailRenderer trail = Instantiate(FxBulletTrail, 
                AtkShootOrigin.position, Quaternion.identity);
            StartCoroutine(SpawnTrail(trail, _hit));
        }
    }

    Vector3 GetAtkDirection() => _AimState.GetAimingDirection(); //transform.forward.normalized;

    IEnumerator SpawnTrail(TrailRenderer trail, RaycastHit hit)
    {
        float time = 0;
        Vector3 _origin = trail.transform.position;
        
        while (time < 1)
        {
            trail.transform.position = Vector3.Lerp(_origin, hit.point, time);
            time += Time.deltaTime /trail.time;
            
            yield return null;
        }
        
        trail.transform.position = hit.point;
        Instantiate(FxHitBullet, hit.point, Quaternion.LookRotation(hit.normal));
        Destroy(trail.gameObject, trail.time);
    }
}
