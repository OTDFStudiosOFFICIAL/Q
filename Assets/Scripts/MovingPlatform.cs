using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float amplitudeX = 2f;     // How far it moves horizontally
    public float amplitudeY = 1f;     // How far it moves vertically
    public float frequency = 1f;      // Speed of oscillation

    public float offsetX = 0f;        // Phase offset for X (in radians)
    public float offsetY = 0f;        // Phase offset for Y (in radians)

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float time = Time.time * frequency;

        float x = amplitudeX * Mathf.Cos(time + offsetX);
        float y = amplitudeY * Mathf.Sin(time + offsetY);

        transform.position = startPos + new Vector3(x, y, 0f);
    }
}
