using UnityEngine;

public class EnemyAimState : MonoBehaviour, IAimState
{
    Transform AimTarget;
    Vector3 AimTargetPos;
    [SerializeField] Transform AimStartPos;
    
    float aimSmoothSpd = 0.5f;
    bool TargetExists;
    bool AimTargetInSight;
    [SerializeField] LayerMask TargetCheckLayer;
    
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
            Vector3 AimDir = AimTargetPos - AimStartPos.position;
            
            bool _sight = Physics.Raycast(
                AimStartPos.position, AimDir, out RaycastHit _hit, TargetCheckLayer);
            
            AimTargetInSight = _sight && _hit.collider.CompareTag("Player");
        }
    }

    public Vector3 GetAimingDirection() => Vector3.Normalize(
        AimTargetPos - AimStartPos.position);

    public bool TargetIsInSight() => AimTargetInSight;
}
