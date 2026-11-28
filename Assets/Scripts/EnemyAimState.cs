using UnityEngine;

public class EnemyAimState : MonoBehaviour, IAimState
{
    Transform AimTarget;
    [SerializeField] Transform AimStartPos;
    Vector3 AimTargetPos;
    Vector3 AimDir;
    [SerializeField] float aimSmoothSpd = 0.3f;
    
    bool TargetExists;
    [SerializeField] LayerMask TargetCheckLayer;
    bool AimTargetInSight;
    
    void Start()
    {
        AimTarget = GameStateHandler.PlayerCurrent.transform;
        // if (AimTarget != null)
        //     TargetLayer = 1 << AimTarget.gameObject.layer;
    }
    
    void Update()
    {
        TargetExists = AimTarget != null;
        if (TargetExists)
        {
            AimTargetPos = Vector3.Lerp(AimTargetPos, 
                AimTarget.position, aimSmoothSpd);
            AimDir = AimTargetPos - AimStartPos.position;
            
            bool _sight = Physics.Raycast(
                AimStartPos.position, AimDir, out RaycastHit _hit, TargetCheckLayer);
            
            AimTargetInSight = _sight && _hit.collider.CompareTag("Player");
        }
    }

    public Vector3 GetAimingDirection() => AimDir.normalized;

    public bool TargetIsInSight() => AimTargetInSight;
}
