using UnityEngine;

public class BomberAimState : MonoBehaviour, IAimState
{
    [SerializeField] Transform AimTarget;
    [SerializeField] bool AimTargetKeepNull = false;
    Vector3 AimTargetPos;
    [SerializeField] Transform AimStartPos;
    
    float aimSmoothSpd = 0.5f;
    bool TargetExists;
    bool AimTargetInSight;
    [SerializeField] LayerMask TargetCheckLayer;
    
    [SerializeField] float bulletFixedSpd = 10f;
    [SerializeField] float bulletGrav = 10f;
    [SerializeField] bool bulletShotHigh = true;
    
    void Start()
    {
        if (!AimTargetKeepNull && AimTarget == null)
            AimTarget = GameStateHandler.PlayerCurrent.transform;
    }
    
    void Update()
    {
        TargetExists = AimTarget != null;
        if (TargetExists)
        {
            AimTargetPos = Vector3.Lerp(AimTargetPos, 
                AimTarget.position, aimSmoothSpd);
            
            bool _sight = Physics.Raycast(
                AimStartPos.position, AimTargetPos - AimStartPos.position,
                 out RaycastHit _hit, TargetCheckLayer);
            
            AimTargetInSight = _sight && _hit.collider.CompareTag("Player");
        }
    }
    
    #region METODOS  #####################################
    #endregion
    
    public Vector3 GetAimingDirection()
    {
        CalcularVelocidadLanzamiento(
            AimStartPos.position,
            AimTargetPos,
            bulletFixedSpd,
            bulletGrav,
            bulletShotHigh,
            out Vector3 dir, out float incl
        );
        
        return dir;
    }

    public bool TargetIsInSight() => AimTargetInSight;
    
    public static bool CalcularVelocidadLanzamiento(
        Vector3 origin, 
        Vector3 targetpos, 
        float vel, 
        float grav,
        bool highangle,
        out Vector3 aimdirection, 
        out float aiminclination)
    {
        aimdirection = Vector3.zero;
        aiminclination = 0f;
        
        Vector3 diff = targetpos - origin;
        Vector3 flatdiff = new Vector3(diff.x, 0f, diff.z);
        
        float x = flatdiff.magnitude;
        float y = diff.y;

        if (x < 0.001f)
        {
            if (y > 0 && (vel * vel) >= (2f * grav * y))
            {
                aiminclination = 90f;
                aimdirection = Vector3.up * vel;
                return true;
            }
            return false;
        }

        float v2 = vel * vel;
        float v4 = v2 * v2;
        float discr = v4 - grav * (grav * x * x + 2f * y * v2);

        float r = discr < 0f ? 0f : Mathf.Sqrt(discr);
        float num =  highangle ? (v2 + r) : (v2 - r);
        float angRad = Mathf.Atan(num / (grav * x));
        
        aiminclination = angRad * Mathf.Rad2Deg;
        
        Vector3 hDir = flatdiff.normalized;
        float hVel = vel * Mathf.Cos(angRad);
        float vVel = vel * Mathf.Sin(angRad);

        aimdirection = (hDir * hVel) + (Vector3.up * vVel);
        return true;
    }
}
