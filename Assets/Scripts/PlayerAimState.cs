// using Unity.Cinemachine;
// using System.Numerics;
// using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimState : MonoBehaviour, IAimState
{
    // cinemachine xaxis y yaxis
    [SerializeField] Transform camFollowPos;
    [SerializeField] Transform camFollowPosOffsetted;
    [SerializeField] float mouseRotSpd = 1f; // SENSITIVIDAD
    [SerializeField] bool yRotInvert = true;
    // [SerializeField] float yRotMult = 0.8f;
    // [SerializeField] float yCamRotationLimitMin = -45f;
    // [SerializeField] float yCamRotationLimitMax = 45f;

    public float xRotation;
    float xRotationFinalSpd;
    public float xPointOffset;
    public float xPointOffsetFactor = 0.2f;
    public float xPointOffsetAmt = 1.5f;
    
    float yCamRotation;
    
    public Transform AimStartPos;
    public Transform AimPos;
    [SerializeField] float aimSmoothSpd = 0.3f;
    [SerializeField] LayerMask aimCheckMask;
    [SerializeField] float AimCheckMaxDistance = 200f;
    Vector3 aimDir;
    public Vector3 GetAimingDirection() => aimDir.normalized;
    
    [SerializeField] RectTransform leftScreenMoveRect;
    [SerializeField] RectTransform RightScreenMoveRect;
    
    void Update()
    {
        float KeyLookAxis = GameInputHandler.LookAxis;
        
        Vector2 MousePos = Mouse.current.position.ReadValue();
        Vector2 ScreenCenter = new Vector2(
            Screen.width /2, Screen.height/2);
            
        xPointOffset = Mathf.Lerp(xPointOffset, 
            (ScreenCenter.x -MousePos.x) /Screen.width,
            xPointOffsetFactor);
        bool _isLookAxisOn = KeyLookAxis == 0;
        
        if (_isLookAxisOn) 
            RotateScreenWithMousePos(MousePos);
        else
            xRotationFinalSpd = KeyLookAxis;
            
        xRotation += xRotationFinalSpd *mouseRotSpd;
        // yCamRotation += GameInputHandler.MouseAxis.y *mouseRotSpd *yRotMult;
        // yCamRotation = Mathf.Clamp(yCamRotation, yCamRotationLimitMin, yCamRotationLimitMax);
        
        // Ray aimRayCheck = Camera.main.ScreenPointToRay(ScreenCenter);
        
        Ray aimRayCheck = Camera.main.ScreenPointToRay(MousePos);
        Vector3 _aimtopos = Physics.Raycast(aimRayCheck, out RaycastHit 
        _hit, AimCheckMaxDistance, aimCheckMask) ? 
            _hit.point : aimRayCheck.GetPoint(AimCheckMaxDistance);
        
        AimPos.position = Vector3.Lerp(
            AimPos.position, _aimtopos, aimSmoothSpd *60 *Time.deltaTime);
        aimDir = AimPos.position - AimStartPos.position;
    }

    void OnDrawGizmos()
    {
        // float _r = 0.5f;
        // // float _xr = -(xRotation -90f);
        // // float _yr = yCamRotation;
        // // float _d = Mathf.Deg2Rad;
        
        // // Vector3 _normray = new Vector3(
        // //     Mathf.Cos(_xr *_d), 
        // //     Mathf.Sin(_yr *_d), 
        // //     Mathf.Sin(_xr *_d)).normalized;
        
        // Gizmos.color = Color.gray;
        // Gizmos.DrawWireSphere(transform.position, _r);
        
        // Vector2 ScreenCenter = new Vector2(
        //     Screen.width /2, Screen.height/2);
        // Ray aimRayCheck = Camera.main.ScreenPointToRay(ScreenCenter);
        // Gizmos.DrawRay(aimRayCheck);
        
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(AimPos.position, 0.5f);
        Gizmos.DrawLine(
            AimPos.position +Vector3.right *0.5f, 
            AimPos.position -Vector3.right *0.5f);
        Gizmos.DrawLine(
            AimPos.position +Vector3.up *0.5f, 
            AimPos.position -Vector3.up *0.5f);
        Gizmos.DrawLine(
            AimPos.position +Vector3.forward *0.5f, 
            AimPos.position -Vector3.forward *0.5f);
        
        // Gizmos.color = Color.yellow;
        // Gizmos.DrawRay(transform.position, _normray *_r *2f);
    }

    void LateUpdate()
    {
        if (camFollowPos != null)
        {
            // Apply rotations
            camFollowPos.localEulerAngles = new Vector3(
                yCamRotation *(yRotInvert ? -1 : 1), 
                camFollowPos.localEulerAngles.y, 
                camFollowPos.localEulerAngles.z
                );
            
            // SET GENERAL ROTATION TO XROT
            transform.eulerAngles = new Vector3(
                transform.eulerAngles.x, 
                xRotation, 
                transform.eulerAngles.z
                );
            
            // SET CAMERA HORIZONTAL PANNING
            // (RELATIVE TO THE CAMERA PLAYER POINT SHIT IDK)
            camFollowPosOffsetted.position = camFollowPosOffsetted.right 
                *-xPointOffset *xPointOffsetAmt +camFollowPos.position;
        }
    }
    
    #region METODOS
    #endregion
    
    void RotateScreenWithMousePos(Vector2 pos)
    {
        float leftMoving = RectTransformUtility.RectangleContainsScreenPoint(
            leftScreenMoveRect, pos, Camera.main) ? 1f : 0f;
        float rightMoving = RectTransformUtility.RectangleContainsScreenPoint(
            RightScreenMoveRect, pos, Camera.main) ? 1f : 0f;
        
        float _axis = -leftMoving +rightMoving;
        xRotationFinalSpd = (_axis == 0) ? _axis : Mathf.Lerp(xRotationFinalSpd, _axis, 0.08f);
        // Debug.Log($"{screenMoveX} {leftMoving} {rightMoving}");
        
        // Handles.Label(transform.position, 
        // $"screenMoveX {screenMoveX}"
        // + $"\n leftMoving {leftMoving}"
        // + $"\n rightMoving {rightMoving}"
        // );
        
        // yCamRotation += GameInputHandler.MouseAxis.y *mouseRotSpd *yRotMult;
        // yCamRotation = Mathf.Clamp(yCamRotation, yCamRotationLimitMin, yCamRotationLimitMax);
    }

    public bool TargetIsInSight() => true;
}

public interface IAimState
{
    Vector3 GetAimingDirection();
    bool TargetIsInSight();
}