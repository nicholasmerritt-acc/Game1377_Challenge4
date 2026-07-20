using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    [Header("Powerup")]
    [SerializeField] private bool hasPowerup;
    [SerializeField] private GameObject powerupIndicator;
    [SerializeField] private int powerUpDuration = 5;
    [SerializeField] private float initialSpeed = 500;
    [SerializeField] private float speed = 500;
    [SerializeField] private Vector3 underPlayerOffset = new Vector3(0, -0.6f, 0);

    [Header("Boost")]
    [SerializeField] private bool hasSpeedBoost;
    [SerializeField] private int speedBoostDuration = 2;
    [SerializeField] private float boostedSpeed = 600;
    [SerializeField] private float lastSpeedBoosted = 0;
    [SerializeField] private float speedBoostCooldown = 5;
    [SerializeField] private ParticleSystem boostParticle;

    [Header("Strength")]
    [SerializeField] private float normalStrength = 10; // how hard to hit enemy without powerup
    [SerializeField] private float powerupStrength = 25; // how hard to hit enemy with powerup

    [Header("References")]
    [SerializeField] private Rigidbody playerRb;
    [SerializeField] private GameObject focalPoint;
    [SerializeField] private InputSystem_Actions controls;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.SpeedBoost.performed += OnSpeedBoost;
    }
    private void OnDisable()
    {
        controls.Player.SpeedBoost.performed -= OnSpeedBoost;
        controls.Player.Disable();
    }

    /// <summary>
    /// give us a speed boost, but not every time we press it. let's have a cooldown
    /// </summary>
    /// <param name="context"></param>
    private void OnSpeedBoost(InputAction.CallbackContext context)
    {
        if (!hasSpeedBoost & lastSpeedBoosted < Time.time + speedBoostCooldown)
        {
            speed = boostedSpeed;
            hasSpeedBoost = true;
            lastSpeedBoosted = Time.time;
            StartCoroutine(nameof(SpeedBoostCooldown));
            boostParticle.Play();
        }
    }

    /// <summary>
    /// Coroutine to count down speedboost duration
    /// </summary>
    /// <returns></returns>
    IEnumerator SpeedBoostCooldown()
    {
        yield return new WaitForSeconds(speedBoostDuration);
        hasSpeedBoost = false;
        speed = initialSpeed;
    }

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        if (focalPoint == null)
        {
            focalPoint = GameObject.Find("Focal Point");
        }
        speed = initialSpeed;
    }

    void Update()
    {
        // Add force to player in direction of the focal point (and camera)
        float verticalInput = controls.Player.Move.ReadValue<Vector2>().y;
        playerRb.AddForce(focalPoint.transform.forward * verticalInput * speed * Time.deltaTime); 

        // Set powerup indicator position to beneath player
        powerupIndicator.transform.position = transform.position + underPlayerOffset;
    }

    private void OnTriggerEnter(Collider other)
    {
        // If Player collides with powerup, activate powerup
        if (other.gameObject.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerup = true;
            powerupIndicator.SetActive(true);
            StartCoroutine(nameof(PowerupCooldown));
        }
    }

    /// <summary>
    /// Coroutine to count down powerup duration
    /// </summary>
    /// <returns></returns>
    IEnumerator PowerupCooldown()
    {
        yield return new WaitForSeconds(powerUpDuration);
        hasPowerup = false;
        powerupIndicator.SetActive(false);
    }

    private void OnCollisionEnter(Collision other)
    {    
        // If Player collides with enemy
        if (other.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRigidbody = other.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer =  other.gameObject.transform.position - transform.position; 
           
            if (hasPowerup) // if have powerup hit enemy with powerup force
            {
                enemyRigidbody.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
            }
            else // if no powerup, hit enemy with normal strength 
            {
                enemyRigidbody.AddForce(awayFromPlayer * normalStrength, ForceMode.Impulse);
            }
        }
    }



}
