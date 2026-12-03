// using System;
using System.Collections;
// using Unity.Mathematics;

using UnityEngine;

public class Weapon : MonoBehaviour
{
    enum ProjectileMode { Hitscan, Projectile }
    
    [SerializeField] Transform AtkShootOrigin;
    IAimState _AimState;
    
    public float WeaponDamage = 7.5f;
    float AtkShootMaxRange = 10000f;
    [SerializeField] LayerMask AtkHitMask;
    public string TargetTag;
    
    [SerializeField] ProjectileMode AtkProjectileMode = ProjectileMode.Hitscan;
    [SerializeField] GameObject AtkProjectile;
    
    [SerializeField] ParticleSystem FxHitBullet;
    [SerializeField] ParticleSystem FxMuzzleFlash;
    [SerializeField] TrailRenderer FxBulletTrail;
    
    void Awake()
    {
        _AimState = GetComponent<IAimState>();
    }
    
    public void Shoot()
    {
        Vector3 _dir = GetAtkDirection();
        
        switch (AtkProjectileMode)
        {
            case ProjectileMode.Hitscan:
            
                bool _hitscan = Physics.Raycast(
                    AtkShootOrigin.position, _dir, out RaycastHit _hit, 
                    AtkShootMaxRange, AtkHitMask);
                Instantiate(FxMuzzleFlash, AtkShootOrigin.position, 
                Quaternion.LookRotation(_dir));
                
                if (_hitscan)
                {
                    // LE DIO A ALGO
                    
                    if (_hit.collider.CompareTag(TargetTag))
                        _hit.collider.GetComponent<Health>().TakeDamage(WeaponDamage);
                    
                    TrailRenderer trail = Instantiate(FxBulletTrail, 
                        AtkShootOrigin.position, Quaternion.identity);
                        
                    StartCoroutine(SpawnTrail(trail, _hit));
                }
            break;
            case ProjectileMode.Projectile: 
                Instantiate(FxMuzzleFlash, AtkShootOrigin.position, Quaternion.LookRotation(_dir));
                
                GameObject _getbul = Instantiate(AtkProjectile, transform.position, 
                    Quaternion.LookRotation(_dir));
                
                if (_getbul.TryGetComponent(out Projectile _bul))
                {
                    _bul.moveDir = _dir;
                    _bul.moveSpd += 1.5f;
                    _bul.moveSpdRand = 1.5f;
                }
            break;
        }
        
    }

    Vector3 GetAtkDirection() => _AimState.GetAimingDirection();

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