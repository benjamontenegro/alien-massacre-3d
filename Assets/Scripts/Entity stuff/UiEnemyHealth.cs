using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiEnemyHealth : MonoBehaviour
{
    
    [SerializeField] Health health;
    [SerializeField] Canvas UiCanvas;
    [SerializeField] Image hpBar;
    [SerializeField] TextMeshProUGUI hpText;
    float hpBarAmount;
    
    void Update()
    {
        if (health == null)
            return;
        
        hpBarAmount = health.CurrentHealth / health.GetMaxHealth;
        
        hpBar.fillAmount = hpBarAmount;
        if (hpText != null)
            hpText.text = $"{health.CurrentHealth}";
    }
}
