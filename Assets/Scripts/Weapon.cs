// using System;
using System.Collections;
// using Unity.Mathematics;

using UnityEngine;

public class Weapon : MonoBehaviour
{
    enum ProjectileMode { Hitscan, Projectile }
    
    [SerializeField] Transform AtkShootOrigin;
    float AtkShootMaxRange = 100f;
    [SerializeField] IAimState AimState;
    
    public float WeaponDamage = 7.5f;
    public LayerMask CollideLayer;
    public LayerMask TargetLayer;
    
    [SerializeField] ProjectileMode AtkProjectileMode = ProjectileMode.Hitscan;
    [SerializeField] GameObject AtkProjectile;
    
    [SerializeField] ParticleSystem FxHitBullet;
    [SerializeField] ParticleSystem FxMuzzleFlash;
    [SerializeField] TrailRenderer FxBulletTrail;
    
    void Awake()
    {
        if (AimState == null)
            AimState = GetComponent<IAimState>();
    }
    
    public void Shoot()
    {
        Vector3 _dir = GetAtkDirection();
        
        switch (AtkProjectileMode)
        {
            case ProjectileMode.Hitscan:
                
                bool _collided = Physics.Raycast(AtkShootOrigin.position, 
                    _dir, out RaycastHit _hit, AtkShootMaxRange, CollideLayer);
                
                Instantiate(FxMuzzleFlash, AtkShootOrigin.position, 
                Quaternion.LookRotation(_dir));
                
                if (_collided) // LE DIO A ALGO   
                {
                    if (Physics.Raycast(AtkShootOrigin.position, _dir, 
                        out RaycastHit _hitenemy, AtkShootMaxRange, TargetLayer))
                    {
                        _hitenemy.collider.GetComponent<Health>().TakeDamage(WeaponDamage);
                    }           
                }
                
                TrailRenderer trail = Instantiate(FxBulletTrail, 
                    AtkShootOrigin.position, Quaternion.identity);
                
                StartCoroutine(SpawnTrail(trail, _collided,
                    _collided ? _hit.point : _dir *AtkShootMaxRange,
                    _collided ? _hit.normal : _dir.normalized));
                
            break;
            case ProjectileMode.Projectile: 
                Instantiate(FxMuzzleFlash, AtkShootOrigin.position, Quaternion.LookRotation(_dir));
                
                GameObject _getbul = Instantiate(AtkProjectile, transform.position, 
                    Quaternion.LookRotation(_dir));
                
                if (_getbul.TryGetComponent(out Projectile _bul))
                {
                    _bul.TargetLayer = TargetLayer;
                    _bul.CollideLayer = CollideLayer;
                    _bul.moveDir = _dir;
                    // _bul.moveSpd += 1.5f;
                    // _bul.moveSpdRand = 1.5f;
                }
            break;
        }
        
    }

    Vector3 GetAtkDirection() => AimState.GetAimingDirection();

    IEnumerator SpawnTrail(TrailRenderer trail, bool hitdid, Vector3 hitpoint, Vector3 hitnorm)
    {
        float time = 0;
        Vector3 _origin = trail.transform.position;
        
        while (time < 1)
        {
            trail.transform.position = Vector3.Lerp(_origin, hitpoint, time);
            time += Time.deltaTime /trail.time;
            
            yield return null;
        }
        
        trail.transform.position = hitpoint;
        if (hitdid)
            Instantiate(FxHitBullet, hitpoint, Quaternion.LookRotation(hitnorm));
        
        Destroy(trail.gameObject, trail.time);
    }
    
    // PSEUDO INTENTO DE OVERLOAD
    // IEnumerator SpawnTrail(TrailRenderer trail, Vector3 hitpoint, Vector3 hitnorm) => 
    //     SpawnTrail(trail, true, hitpoint, hitnorm);
}