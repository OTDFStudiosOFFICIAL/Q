using UnityEngine;
using System.Collections.Generic;

public class BoundaryCheck : MonoBehaviour
{
    public Transform targetObject;
    public string blockedTag = "n"; // 'n' is the tag for the boundary.
    public float smoothTime = 0.3f;
    public Vector2 followOffset = new Vector2(0, 1); // Camera offset above the target

    private Vector3 velocity = Vector3.zero;
    private HashSet<Collider2D> touchingDanger = new HashSet<Collider2D>();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(blockedTag))
        {
            touchingDanger.Add(other);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(blockedTag))
        {
            touchingDanger.Remove(other);
        }
    }

    void LateUpdate()
    {
        if (targetObject == null || touchingDanger.Count > 0) return;

        // Offset the camera's target position
        Vector3 targetPosition = new Vector3(
            targetObject.position.x + followOffset.x,
            targetObject.position.y + followOffset.y,
            transform.position.z
        );

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}
