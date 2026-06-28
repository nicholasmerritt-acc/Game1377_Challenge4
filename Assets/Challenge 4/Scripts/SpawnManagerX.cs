using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    [SerializeField] private int speedPerWave = 5;
    public GameObject enemyPrefab;
    public GameObject powerupPrefab;

    private float spawnRangeX = 10;
    private float spawnZMin = 15; // set min spawn Z
    private float spawnZMax = 25; // set max spawn Z

    Vector3 powerupSpawnOffset = new Vector3(0, 0, -15); // make powerups spawn at player end

    public int enemyCount;
    public int waveCount = 1;


    public GameObject player; 
    [SerializeField] private Vector3 playerStartPosition = new Vector3(0, 1, -7);

    private void Start()
    {
        player.GetComponent<ResetPosition>().originalPosition = playerStartPosition;
    }

    // Update is called once per frame
    void Update()
    {
        enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (enemyCount == 0)
        {
            SpawnEnemyWave(waveCount);
        }

    }

    // Generate random spawn position for powerups and enemy balls
    Vector3 GenerateSpawnPosition ()
    {
        float xPos = Random.Range(-spawnRangeX, spawnRangeX);
        float zPos = Random.Range(spawnZMin, spawnZMax);
        return new Vector3(xPos, 0, zPos);
    }


    void SpawnEnemyWave(int enemiesToSpawn)
    {
        // If no powerups remain, spawn a powerup
        if (GameObject.FindGameObjectsWithTag("Powerup").Length == 0) // check that there are zero powerups
        {
            Instantiate(powerupPrefab, GenerateSpawnPosition() + powerupSpawnOffset, powerupPrefab.transform.rotation);
        }

        // Spawn number of enemy balls based on wave number
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            GameObject spawned = Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
            //set speed based on wave number
            spawned.GetComponent<EnemyX>().speed = waveCount * speedPerWave;
        }

        waveCount++;
        
        // put player back at start
        player.GetComponent<ResetPosition>().ResetPositionAndVelocity();

    }

}
