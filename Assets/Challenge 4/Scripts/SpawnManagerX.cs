using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    private bool applicationIsQuitting = false;

    [Header("Wave Management")]
    [SerializeField] private int speedPerWave = 5;
    public int WaveCount = 1;

    [Header("Positioning")]
    [SerializeField] private float spawnRangeX = 10;
    [SerializeField] private float spawnZMin = 15; // set min spawn Z
    [SerializeField] private float spawnZMax = 25; // set max spawn Z
    [SerializeField] private Vector3 playerStartPosition = new Vector3(0, 1, -7);
    [SerializeField] private Vector3 powerupSpawnOffset = new Vector3(0, 0, -15); // make powerups spawn at player end

    [Header("References")]
    public GameObject Player; 
    public GameObject EnemyPrefab;
    public GameObject PowerupPrefab;
    public GameObject PlayerGoal;

    private void Start()
    {
        Player.GetComponent<ResetPosition>().OriginalPosition = playerStartPosition;
        SpawnEnemyWave();
        Application.quitting += SetApplicationQuitting;
    }

    /// <summary>
    /// if we don't set this boolean, the editor tries to spawn a new wave when exiting play mode and then yells at us. not nice.
    /// </summary>
    private void SetApplicationQuitting()
    {
        applicationIsQuitting = true;
    }

    /// <summary>
    /// Generate random spawn position for powerups and enemy balls
    /// </summary>
    /// <returns></returns>
    Vector3 GenerateSpawnPosition ()
    {
        float xPos = Random.Range(-spawnRangeX, spawnRangeX);
        float zPos = Random.Range(spawnZMin, spawnZMax);
        return new Vector3(xPos, 0, zPos);
    }

    /// <summary>
    /// spawn the next wave of enemies, 
    /// </summary>
    void SpawnEnemyWave()
    {
        // If no powerups remain, spawn a powerup
        if (GameObject.FindGameObjectsWithTag("Powerup").Length == 0) // check that there are zero powerups
        {
            Instantiate(PowerupPrefab, GenerateSpawnPosition() + powerupSpawnOffset, PowerupPrefab.transform.rotation);
        }

        // Spawn number of enemy balls based on wave number
        for (int i = 0; i < WaveCount; i++)
        {
            GameObject spawned = Instantiate(EnemyPrefab, GenerateSpawnPosition(), EnemyPrefab.transform.rotation);
            //set speed based on wave number
            EnemyX enemy = spawned.GetComponent<EnemyX>();
            enemy.Speed = WaveCount * speedPerWave;
            enemy.SpawnManager = this;
            enemy.PlayerGoal = PlayerGoal;
        }

        WaveCount++;
        
        // put player back at start
        Player.GetComponent<ResetPosition>().ResetPositionAndVelocity();

    }

    public void OnEnemyDestroyed()
    {
        if (EnemyX.Count == 0 && !applicationIsQuitting)
        {
            SpawnEnemyWave();
        }
    }
}
