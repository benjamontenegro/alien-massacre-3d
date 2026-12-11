using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UiCanvasHandler : MonoBehaviour
{
    [Header("MIRA")]
    [SerializeField] Canvas UiCanvas;
    [SerializeField] RectTransform UiCrosshairTransform;
    
    [Header("SALUD Y ICONOS")]
    [SerializeField] TextMeshProUGUI UiHp;
    [SerializeField] TextMeshProUGUI UiGrenades;
    [SerializeField] Image GrenadeCoold;
    [SerializeField] Image UiPlayerIcon;
    [SerializeField] Material IconPlayer, IconPlayerDead;
    [SerializeField] Image UiHealthBar;
    
    PlayerController Player; // PARA LA VIDA
    Health PlayerHp; // PARA LA VIDA
    
    [SerializeField] Canvas UiGameOverMenu;
    
    
    void Start()
    {
        // Debug.Log($"PLAYER IS DETECTED? {GameStateHandler.PlayerExists}");
        
        if (GameStateHandler.PlayerExists)
            GameStateHandler.PlayerCurrent.TryGetComponent(out Player);
        
        if (Player != null)
            Player.TryGetComponent(out PlayerHp);
        
        UiGameOverMenu.enabled = false;
    }
    
    void Update()
    {
        SetMousePosOnScreen();
        HandleUiHp();
        HandleUiInfo();
    }
    
    void SetMousePosOnScreen()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            UiCanvas.transform as RectTransform, screenPos, UiCanvas.worldCamera, out localPos
        );
        UiCrosshairTransform.position = UiCanvas.transform.TransformPoint(localPos);
    }
    
    void HandleUiHp()
    {
        string _uitext = "";
        if (!GameStateHandler.PlayerExists || PlayerHp.IsDead)
        {
            UiPlayerIcon.material = IconPlayerDead;
            _uitext = "";
            UiHealthBar.fillAmount = 0;
            UiGameOverMenu.enabled = true;
        }
        
        if (Player != null)
        {
            float _hpfill = PlayerHp.CurrentHealth /PlayerHp.GetMaxHealth;
            
            _uitext = $"{PlayerHp.CurrentHealth}";
            UiHealthBar.fillAmount = _hpfill;
        }
        
        UiHp.text = _uitext;
    }
    
    void HandleUiInfo()
    {
        if (!GameStateHandler.PlayerExists)
        {
            UiGrenades.text = "";
            return;
        }
        
        UiGrenades.text = $"{Player.WeaponAbilityAmmo}";
        GrenadeCoold.fillAmount =  1 - (Player.Time2RechargeAbility / Player.WeaponAbilityRechargeTime);
    }
}
