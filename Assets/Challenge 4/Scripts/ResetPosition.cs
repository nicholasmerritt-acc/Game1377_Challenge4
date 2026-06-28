using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ResetPosition : MonoBehaviour
{
    private const int lowerBound = -10;

    /// <summary>
    /// the position we want this object to return to, and/or the position it was spawned at
    /// </summary>
    public Vector3 originalPosition;

    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (originalPosition == null)
        {
            originalPosition = transform.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (originalPosition.z < lowerBound)
        {
            ResetPositionAndVelocity();
        }
    }

    public void ResetPositionAndVelocity()
    {
        transform.position = originalPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
