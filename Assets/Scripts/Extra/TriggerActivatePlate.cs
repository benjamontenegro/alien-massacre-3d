using System;
using TMPro;
using UnityEngine;

public class TriggerActivatePlate : MonoBehaviour
{
    [SerializeField] Collider TriggerCollider;
    float TriggerHoldTime;
    [SerializeField] float TriggerHoldTimeMax;
    float TriggerCoold;
    [SerializeField] LayerMask TriggerCollideMask;
    
    // [SerializeField] Canvas UiCanvas;
    
    public static event Action<TriggerActivatePlate> OnPlateTriggered;
    
    void Update()
    {
        Vector3 _size = TriggerCollider.bounds.extents;
        bool _isheld = Physics.CheckBox(transform.position, _size, 
            Quaternion.identity, TriggerCollideMask);
        
        if (TriggerCoold < 0 && !GameSpawner.WaveActive)
        {
            if (_isheld)
            {
                TriggerHoldTime += Time.deltaTime;
                
                if (TriggerHoldTime >= TriggerHoldTimeMax)
                {
                    OnPlateTriggered?.Invoke(this);
                    // Debug.Log("ACTIVADA ESTA MIELDA");                    
                    TriggerCoold = 1f;
                    TriggerHoldTime = 0;
                }
            }
            else
                TriggerHoldTime = 0;
        }
        
        TriggerCoold -= Time.deltaTime;
    }
}
