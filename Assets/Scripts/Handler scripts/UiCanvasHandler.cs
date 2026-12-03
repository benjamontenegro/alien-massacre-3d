using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UiCanvasHandler : MonoBehaviour
{
    [SerializeField] Canvas UiCanvas;
    [SerializeField] RectTransform UiCrosshairTransform;
    
    [SerializeField] TextMeshProUGUI UiHp;
    [SerializeField] Image UiPlayerIcon;
    [SerializeField] Material IconPlayer, IconPlayerDead;
    
    PlayerController Player; // PARA LA VIDA
    Health PlayerHp; // PARA LA VIDA
    
    void Start()
    {
        // Debug.Log($"PLAYER IS DETECTED? {GameStateHandler.PlayerExists}");
        
        if (GameStateHandler.PlayerExists)
            GameStateHandler.PlayerCurrent.TryGetComponent(out Player);
        
        if (Player != null)
            Player.TryGetComponent(out PlayerHp);
    }
    
    void Update()
    {
        SetMousePosOnScreen();
        HandleUiHp();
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
        }
        
        if (Player != null)
        {
            _uitext = $"{PlayerHp.CurrentHealth}";
        }
        
        UiHp.text = _uitext;
    }
}
