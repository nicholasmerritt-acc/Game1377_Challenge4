using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ResetPosition : MonoBehaviour
{
    private const int lowerBound = -10;

    /// <summary>
    /// the position we want this object to return to, and/or the position it was spawned at
    /// </summary>
    public Vector3 OriginalPosition;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (OriginalPosition == null)
        {
            OriginalPosition = transform.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (OriginalPosition.z < lowerBound)
        {
            ResetPositionAndVelocity();
        }
    }

    /// <summary>
    /// reset everything. this is useful at the start of a wave, or if somehow this object gets out of the field and begins to fall forever
    /// </summary>
    public void ResetPositionAndVelocity()
    {
        transform.position = OriginalPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
