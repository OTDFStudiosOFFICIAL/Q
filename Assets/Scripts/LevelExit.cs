using System.Collections;
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public Transform startingPoint;
    public float delay = 1f;
    public NextLevel levelTransition;  // reference to your NextLevel script

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(TeleportBack(other.gameObject));
        }
    }

    private IEnumerator TeleportBack(GameObject player)
    {
        yield return new WaitForSeconds(delay);

        if (startingPoint != null)
        {
            player.transform.position = startingPoint.position;
        }

        // Optional: trigger visual/level switch
        if (levelTransition != null)
        {
            levelTransition.next();
        }
    }
}
