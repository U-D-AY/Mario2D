using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 1.5f, -10f);
    public float smoothSpeed = 5f;

    [Header("Lookahead Settings")]
    public float lookAheadDistance = 3f; // Distance camera shifts ahead in movement direction
    public float lookAheadSpeed = 3f;    // Smoothness of direction shifts

    [Header("Camera Bounds")]
    public float minX = -0.6f; // Minimum X limit

    private float currentLookAheadX = 0f;
    private Rigidbody2D targetRb;

    void Start()
    {
        if (target != null)
        {
            targetRb = target.GetComponent<Rigidbody2D>();
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Determine lookahead direction based on player speed
        float targetLookAhead = 0f;
        if (targetRb != null && Mathf.Abs(targetRb.linearVelocity.x) > 0.1f)
        {
            targetLookAhead = Mathf.Sign(targetRb.linearVelocity.x) * lookAheadDistance;
        }

        // Smoothly adjust current lookahead offset toward target lookahead
        currentLookAheadX = Mathf.Lerp(currentLookAheadX, targetLookAhead, Time.deltaTime * lookAheadSpeed);

        // Apply position offset including lookahead
        Vector3 desiredPosition = target.position + offset;
        desiredPosition.x += currentLookAheadX;

        // Clamp camera position so it cannot move past minX on the left
        desiredPosition.x = Mathf.Max(desiredPosition.x, minX);

        // Smoothly interpolate camera position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}