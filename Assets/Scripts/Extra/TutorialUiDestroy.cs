using UnityEngine;

public class TutorialUiDestroy : MonoBehaviour
{
    float UiDestroyTimer = 0.3f;
    bool UiDestroyActive = false;
    void Update()
    {
        // if (GameSpawner.WaveActive)
        //     UiDestroyActive = true;
        
        if (UiDestroyActive)
        {
            UiDestroyTimer -= Time.deltaTime;
            if (UiDestroyTimer <= 0)
                Destroy(gameObject);
        }
    }
    
    // public float GetTimer;

    public void ActivateDestruction() => UiDestroyActive = true;
}
