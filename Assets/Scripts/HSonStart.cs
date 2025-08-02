// This basically hides / shows game objects on start.

using UnityEngine;

public class HSonStart : MonoBehaviour
{
    public GameObject[] h; // Objects to hide
    public GameObject[] s; // Objects to show

    void Start()
    {
        foreach (GameObject o in h)
        {
            if (o != null) o.SetActive(false);
        }
        foreach (GameObject o in s)
        {
            if (o != null) o.SetActive(true);
        }
    }
}
