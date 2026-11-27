using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UiCanvasHandler : MonoBehaviour
{
    [SerializeField] RectTransform UiCrosshairTransform;
    [SerializeField] TextMeshProUGUI UiHp;
    [SerializeField] Image UiPlayerIcon;
    [SerializeField] Material IconPlayer, IconPlayerDead;
    
    PlayerController Player; // PARA LA VIDA
    
    void Update()
    {
        SetMousePosOnScreen();
        HandleUiHp();
    }
    
    void SetMousePosOnScreen()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        UiCrosshairTransform.position = screenPos;
    }
    
    void HandleUiHp()
    {
        if (Player != null)
            UiHp.text = $"{Player.GetPlayerHp()}%";
        
        if (!GameStateHandler.PlayerExists)
            UiPlayerIcon.material = IconPlayerDead;
    }
}
