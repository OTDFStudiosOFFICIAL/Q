using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    // Components
    public Transform arrowTransform;
    public Transform arrowHitboxTransform;  // assign in Inspector
    public DialogueManager dialogueManager;
    public AudioSource audioSource;

    // Floats
    public float moveDistance = 1f;
    public float moveDuration = 0.2f;         // Smooth time for movement
    public float rotateDuration = 0.15f;      // Smooth time for rotation

    // Booleans
    private bool isMoving = false;
    private bool isRotating = false;

    // Integers
    private int coinsCollected = 0;

    private readonly string[] nonPassableTags = new string[] {
        "Normal", "Wall", "Floor", "Ceiling"
    };

    private readonly string[] passableTags = new string[] {
        "Passable", "Platform_PASSABLE", "PassableWall", "PassableFloor", "PassableCeiling"
    };

    private void Start()
    {
        transform.rotation = Quaternion.identity;
    }

    void Update()
    {
        // If no dialogueManager, just allow Q and P inputs normally
        if (Input.GetKeyDown(KeyCode.Q))
        {
            audioSource.Play();
            TryMove();
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            audioSource.Play();
            RotateArrow();
        }

        if (transform.rotation != Quaternion.identity)
        {
            transform.rotation = Quaternion.identity;
        }

        UpdateArrowHitboxPosition();
    }

    private void TryMove()
    {
        Vector3 direction = arrowTransform.right;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, moveDistance);

        if (hit.collider != null)
        {
            string tag = hit.collider.tag;

            if (IsTagIn(tag, nonPassableTags))
            {
                Debug.Log("Blocked by: " + tag);
                return;
            }

            if (tag == "Coin")
            {
                coinsCollected++;
                Debug.Log("Coin collected! Total: " + coinsCollected);
                Destroy(hit.collider.gameObject);
            }

            if (tag == "Spike")
            {
                ToggleInversion();
            }
        }

        // Move only on X-axis with easing
        Vector3 targetPos = transform.position + direction * moveDistance;
        StartCoroutine(SmoothMoveTo(targetPos));
    }

    private IEnumerator SmoothMoveTo(Vector3 targetPos)
    {
        isMoving = true;
        Vector3 start = transform.position;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            float t = elapsed / moveDuration;
            // Ease out
            t = Mathf.Sin(t * Mathf.PI * 0.5f);
            transform.position = Vector3.Lerp(start, targetPos, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
    }

    private IEnumerator SmoothRotateArrow(float angleDelta)
    {
        isRotating = true;
        float elapsed = 0f;

        Quaternion startRot = arrowTransform.rotation;
        Quaternion endRot = startRot * Quaternion.Euler(0f, 0f, angleDelta);

        while (elapsed < rotateDuration)
        {
            float t = elapsed / rotateDuration;
            // Ease out
            t = Mathf.Sin(t * Mathf.PI * 0.5f);
            arrowTransform.rotation = Quaternion.Lerp(startRot, endRot, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        arrowTransform.rotation = endRot;
        isRotating = false;
    }

    private bool IsTagIn(string tag, string[] tagList)
    {
        foreach (string t in tagList)
        {
            if (tag == t) return true;
        }
        return false;
    }

    private void ToggleInversion()
    {
        Debug.Log("Spike hit! (Invert screen here)");
    }

    private void RotateArrow()
    {
        if (!isRotating)
        {
            StartCoroutine(SmoothRotateArrow(-90f)); // rotate -90 degrees on Z axis
        }
    }

    private void UpdateArrowHitboxPosition()
    {
        if (arrowHitboxTransform == null) return;

        // Keep the hitbox at the same position as the arrow (local position zero)
        arrowHitboxTransform.position = arrowTransform.position;

        // Optionally rotate it the same as the arrow
        arrowHitboxTransform.rotation = arrowTransform.rotation;
    }

    public void TeleportTo(Transform destination)
    {
        if (destination != null)
        {
            transform.position = destination.position;
            Debug.Log("Player teleported to: " + destination.name);
        }
    }
}
