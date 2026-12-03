using System;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public float CurrentHealth { get; private set;}
    float MaxHealth = 20f;
    bool DestroyOnDeath = false;
    bool IsPlayer;
    [SerializeField] AudioClip sfxHurt;
    
    public static event Action<Health> OnDamage;
    public UnityEvent<Health> OnDeath;
    
    void Awake()
    {
        CurrentHealth = MaxHealth;
    }
    
    public void TakeDamage(float Amount)
    {
        OnDamage?.Invoke(this);
        if (Amount <= 0f)
            return;
        
        AudioSource.PlayClipAtPoint(sfxHurt, transform.position, 0.4f);
        CurrentHealth = Mathf.Clamp(
            CurrentHealth -Amount, 0f, MaxHealth);
        
        if (CurrentHealth <= 0f)
        {
            Debug.Log("MUELTO");
            Die();
        }
    }
    
    void Die()
    {
        if (IsDead)
            return;
        
        IsDead = true;
        OnDeath?.Invoke(this);
        
        if (DestroyOnDeath)
            Destroy(gameObject);
    }
    
    public bool IsDead { get; private set;}
    
}
