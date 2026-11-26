// using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameStateHandler : MonoBehaviour
{
    public static GameObject PlayerCurrent;
    public float GameTime;

    void Start()
    {
        if (PlayerCurrent == null)
            PlayerCurrent = GetPlayerInScene();
    }

    void Update()
    {
        GameTime += Time.deltaTime;
        
        if (Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    GameObject GetPlayerInScene() => GameObject.FindWithTag("Player");
}
