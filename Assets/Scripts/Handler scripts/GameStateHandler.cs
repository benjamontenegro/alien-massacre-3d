// using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameStateHandler : MonoBehaviour
{
    public static GameObject PlayerCurrent;
    // public static PlayerController PlayerControllerCurrent;
    public static bool PlayerExists = true;
    [HideInInspector] public float GameTime;

    void Awake()
    {
        // !!!!!!!!! DESACTIVE EL ANISO FILTERING
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;   
        
        if (PlayerCurrent == null)
            PlayerCurrent = GetPlayerInScene();
        PlayerExists = PlayerCurrent != null;
        // PlayerControllerCurrent = GetPlayerControllerFromPlayer();
    }

    void Update()
    {
        GameTime += Time.deltaTime;
        
        PlayerCurrent = GetPlayerInScene();
        PlayerExists = PlayerCurrent != null;
        // PlayerControllerCurrent = GetPlayerControllerFromPlayer();
        
        if (Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        // if (Keyboard.current.tabKey.wasPressedThisFrame)
        //     Debug.Log($"PLAYER IS ALIVE? {PlayerExists}");
    }

    GameObject GetPlayerInScene() => GameObject.FindWithTag("Player");
}
