
using System.Collections.Generic;
using TMPro;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GameSpawner : MonoBehaviour
{
    bool WaveIsActive;
    bool WaveActiveWait;
    public static int WaveEnemiesLeft  { get; private set;}
    
    public static bool WaveActive {get; private set;}
    
    public GameObject[] EnemyToSpawn;
    public GameObject FinalBossEnemySpawn;
    int EnemySpawnIndex;
    [HideInInspector] public List<GameObject> EnemiesActive;
    [SerializeField] int MaxEnemiesActive = 8;
    public TriggerActivatePlate waveTrigger;
    
    [SerializeField] Transform spawnPosition;
    [SerializeField] Collider spawnPositionCheckCollider;
    [SerializeField] Transform spawnPositionLimit;
    [SerializeField] LayerMask spawnPositionCheckMask;
    // [SerializeField] float spawnPositionCheck = 1f ;
    
    string WaveText;
    [SerializeField] Canvas UiCanvas;
    [SerializeField] TextMeshProUGUI UiWaveText;
    [SerializeField] RawImage UiWaveIcon;
    
    public float spawnTimer;
    [SerializeField] float spawnTimeInterval;
    
    [SerializeField] int AmountEnemiesPerWave = 50;
    
    public UnityEvent OnWaveStart;
    public UnityEvent OnWaveEnd;
    
    
    void Start()
    {
        spawnTimer = 2f;
        WaveIsActive = false;
        WaveActiveWait = false;
        WaveEnemiesLeft = 0;
        
        TriggerActivatePlate.OnPlateTriggered += StartWave;
    }
    
    void Update()
    {
        // if (Keyboard.current.tabKey.wasPressedThisFrame)
        //     SpawnEnemy();
            
        // if (Keyboard.current.enterKey.wasPressedThisFrame)
        //     StartWave();
        
        if (WaveIsActive)
            WaveMainState();
        
        WaveActive = WaveIsActive;
        WaveText = WaveIsActive ? 
            $"{EnemiesActive.Count} ENEMIGOS (TOTAL: {WaveEnemiesLeft})" 
            : "Parate aqui para comenzar" ;
        
        UiUpdate();
    }

    void OnDrawGizmos()
    {
        // Handles.Label(Vector3.up *2f, WaveText);
        
        Vector3 _size = spawnPositionCheckCollider.bounds.extents;
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(spawnPosition.position, _size *2f);
        
        // Handles.Label(Vector3.up *3f, $"TIME {spawnTimer}");
    }
    
    #region METODOS ###################################     
    #endregion

    public void StartWave(TriggerActivatePlate plate)
    {
        // Debug.Log((plate == waveTrigger));
        
        WaveIsActive = true;
        WaveEnemiesLeft = AmountEnemiesPerWave + Random.Range(10, 20);
        OnWaveStart?.Invoke();
    }
    
    void EndWave()
    {
        WaveIsActive = false;
        WaveActiveWait = false;
        OnWaveEnd?.Invoke();
        // Debug.Log("OLEADA COMPLETADA");
    }
    
    void WaveMainState()
    {
        // OLEADA ACTIVA
        
        bool _canspawn = EnemiesActive.Count < MaxEnemiesActive;
        
        if (WaveEnemiesLeft > 0) // SI QUEDAN ENEMIGOS POR SPAWNEAR
        {
            if (spawnTimer <= 0)
            {
                if (_canspawn)
                {
                    SpawnEnemy();
                    WaveEnemiesLeft -= 1;
                    spawnTimer = spawnTimeInterval;
                }
                else
                {
                    spawnTimer = spawnTimeInterval +2f;
                }
            }
            else
            {
                spawnTimer -= _canspawn 
                    ? Time.deltaTime : 0;
            }
        }
        else // SI NO QUEDAN
        {
            if (!WaveActiveWait)
                WaveActiveWait = true;
            
            if (EnemiesActive.Count <= 0)
                EndWave();
        }
    }
    
    void UiUpdate()
    {
        if (UiCanvas != null)
        {
            UiWaveText.text = WaveText;
            
            UiWaveIcon.enabled = WaveIsActive;
        }
    }
    
    void SpawnEnemy()
    {
        Vector3 _limits = spawnPositionLimit.localScale /2f;
        
        EnemySpawnIndex = Random.Range(0, EnemyToSpawn.Length);
        
        GameObject _spawn = (WaveEnemiesLeft != 10) ? 
            EnemyToSpawn[EnemySpawnIndex] : FinalBossEnemySpawn;
        
        int i = 0;
        bool _checkcol = true;
        
        if (WaveEnemiesLeft != 10)
        {
            while (_checkcol && (i < 5))
            {
                spawnPosition.position = new Vector3(
                    Random.Range(-_limits.x, _limits.x),
                    spawnPosition.position.y,
                    Random.Range(-_limits.z, _limits.z)
                );
                
                i += 1;
                _checkcol = CheckCollisionToSpawnEnemy();
                // Debug.Log(i + " " + spawnPosition.position + " " + _checkcol);
            }
        }
        else
        {
            spawnPosition.position = Vector3.up *13f;
        }
        
        GameObject _enemy =  Instantiate(_spawn, 
            spawnPosition.position, Quaternion.identity);
        
        EnemiesActive.Add(_enemy);
        Health.OnDeath += RemoveEnemy;
    }

    public void RemoveEnemy(Health enemyhp) => EnemiesActive.Remove(enemyhp.gameObject);

    bool CheckCollisionToSpawnEnemy()
    {
        Vector3 _size = spawnPositionCheckCollider.bounds.extents;
        return Physics.CheckBox(spawnPosition.position, _size, 
            Quaternion.identity, spawnPositionCheckMask);
    }
    
}
