// using System;
// using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class GameSpawner : MonoBehaviour
{
    bool WaveIsActive;
    public static float WaveEnemiesLeft  { get; private set;}
    
    public static bool WaveActive {get; private set;}
    
    public GameObject EnemyToSpawn;
    [HideInInspector] public List<Transform> EnemiesActive;
    [SerializeField] Transform spawnPosition;
    [SerializeField] Collider spawnPositionCheckCollider;
    [SerializeField] Transform spawnPositionLimit;
    [SerializeField] LayerMask spawnPositionCheckMask;
    // [SerializeField] float spawnPositionCheck = 1f ;
    
    public float spawnTimer;
    [SerializeField] float spawnTimeInterval;
    
    public UnityEvent OnWaveStart;
    
    void Start()
    {
        spawnTimer = 2f;
        WaveIsActive = false;
        WaveEnemiesLeft = 0;
    }
    
    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
            SpawnEnemy();
            
        if (Keyboard.current.enterKey.wasPressedThisFrame)
            StartWave();
        
        if (WaveIsActive)
            WaveMainState();
        
        WaveActive = WaveIsActive;
    }

    void OnDrawGizmos()
    {
        string msg = WaveIsActive ? "WAITING TO START" : $"WAVE ?? ({WaveEnemiesLeft})";
        
        Handles.Label(Vector3.up *2f, msg);
    }

    public void StartWave()
    {
        WaveIsActive = true;
        WaveEnemiesLeft = Random.Range(10, 20);
        OnWaveStart?.Invoke();
    }
    
    void WaveMainState()
    {
        // OLEADA ACTIVA
        
        if (spawnTimer <= 0)
        {
            SpawnEnemy();
            spawnTimer = spawnTimeInterval;
        }
        
        spawnTimer -= Time.deltaTime;
    }
    
    void SpawnEnemy()
    {
        Vector3 _limits = spawnPositionLimit.localScale /2f;
        
        int i = 0;
        while (CheckCollisionToSpawnEnemy())
        {
            spawnPosition.position = new Vector3(
                Random.Range(-_limits.x, _limits.x),
                spawnPosition.position.y,
                Random.Range(-_limits.z, _limits.z)
            );
            
            // i += 1;
            // if (i >= 3000)
            // {
            //     Debug.Log($"algo paso con el spawner. (intentos {i})");
            //     return;
            // }
        }
    }
    
    bool CheckCollisionToSpawnEnemy()
    {
        return Physics.CheckCapsule(spawnPosition.position, Vector3.up,
            0.75f, spawnPositionCheckMask);
    }
    
}
