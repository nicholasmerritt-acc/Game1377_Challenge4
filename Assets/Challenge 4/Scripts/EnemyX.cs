using UnityEngine;

public class EnemyX : MonoBehaviour
{
    public static int Count = 0;
    public float Speed;

    [Header("References")]
    [SerializeField] private Rigidbody enemyRb;
    public GameObject PlayerGoal;
    public SpawnManagerX SpawnManager;

    // Start is called before the first frame update
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        Count++;
    }

    // Update is called once per frame
    void Update()
    {
        // Set enemy direction towards player goal and move there
        Vector3 lookDirection = (PlayerGoal.transform.position - transform.position).normalized;
        enemyRb.AddForce(lookDirection * Speed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision other)
    {
        // If enemy collides with either goal, destroy it
        if (other.gameObject.CompareTag("EnemyGoal"))
        {
            Destroy(gameObject);
        }
        else if (other.gameObject.CompareTag("PlayerGoal"))
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        Count--;
        SpawnManager.OnEnemyDestroyed();
    }
}
