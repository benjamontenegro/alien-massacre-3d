using UnityEngine;

public class EnRegularController : MonoBehaviour, IEntityDamage
{
    float EntHp;
    public float GetPlayerHp() => EntHp;
    float EntHpMax = 100f;
    float TimerEntNoDmg;

    public void Die()
    {
        Destroy(gameObject)
    }

    public void GetHurt(float dmg)
    {
        if (TimerEntNoDmg >= 0)
        {
            EntHp -= dmg;
            TimerEntNoDmg = -0.017f *3;
            
            if (EntHp <= 0f)
                Die();
        }
    }
}
