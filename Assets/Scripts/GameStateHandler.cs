// using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameStateHandler : MonoBehaviour
{
    public static GameObject PlayerCurrent;
    public static bool PlayerExists = true;
    public float GameTime;

    void Start()
    {
        if (PlayerCurrent == null)
            PlayerCurrent = GetPlayerInScene();
    }

    void Update()
    {
        GameTime += Time.deltaTime;
        PlayerExists = GetPlayerInScene() != null;
        
        if (Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        if (Keyboard.current.tabKey.wasPressedThisFrame)
            Debug.Log($"PLAYER IS ALIVE? {PlayerExists}");
    }

    GameObject GetPlayerInScene() => GameObject.FindWithTag("Player");
}
