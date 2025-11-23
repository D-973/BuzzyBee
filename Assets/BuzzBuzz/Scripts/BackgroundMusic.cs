using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private void Awake()
    {
        // Only allow one instance
        if (FindObjectsOfType<BackgroundMusic>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }
}
