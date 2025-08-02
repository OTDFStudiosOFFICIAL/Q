using System.Collections;
using UnityEngine;

public class NextLevel : MonoBehaviour
{
    public GameObject p; // Previous
    public GameObject n; // Next

    public void next()
    {
        StartCoroutine(NextWithDelay());
    }

    private IEnumerator NextWithDelay()
    {
        yield return new WaitForSeconds(1f); // 1 second delay

        if (p != null) p.SetActive(false);
        if (n != null) n.SetActive(true);
    }
}
