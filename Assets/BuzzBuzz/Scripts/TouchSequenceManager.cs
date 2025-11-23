using UnityEngine;
using UnityEngine.SceneManagement;

public class TouchSequenceManager : MonoBehaviour
{
    public GameObject[] targetObjects;
    private int currentIndex = 0;

    [Header("Audio")]
    public AudioClip correctSound;
    public AudioClip incorrectSound;

    [Header("Level")]
    public string nextSceneName;

    [Header("Materials")]
    public Material touchedMaterial;
    public Material errorMaterial;
    private Material[] originalMaterials;

    private void Start()
    {
        originalMaterials = new Material[targetObjects.Length];
        for (int i = 0; i < targetObjects.Length; i++)
        {
            Renderer rend = targetObjects[i].GetComponent<Renderer>();
            if (rend != null)
                originalMaterials[i] = rend.material;
        }
    }

    public void RegisterTouch(GameObject touchedObject)
    {
        if (touchedObject == targetObjects[currentIndex])
        {
            PlaySound(correctSound);

            // Set touched material
            Renderer rend = touchedObject.GetComponent<Renderer>();
            if (rend != null && touchedMaterial != null)
                rend.material = touchedMaterial;

            // Hide after short delay (so user sees it was touched)
            StartCoroutine(DisableAfterDelay(touchedObject, 0.3f));

            currentIndex++;

            if (currentIndex >= targetObjects.Length)
            {
                Debug.Log("✅ Level completed!");
                Invoke("GoToNextLevel", 1.0f); // short delay
            }
        }
        else
        {
            PlaySound(incorrectSound);
            Debug.Log("❌ Wrong order!");
            FlashErrorMaterials();

            // Delay the reset so user sees the red flash
            Invoke(nameof(ResetSequence), 0.5f);
        }

    }

    private System.Collections.IEnumerator DisableAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
    }

    private void FlashErrorMaterials()
    {
        for (int i = 0; i < targetObjects.Length; i++)
        {
            Renderer rend = targetObjects[i].GetComponent<Renderer>();
            if (rend != null)
                rend.material = errorMaterial;
        }
    }


    private void RevertMaterials()
    {
        for (int i = 0; i < targetObjects.Length; i++)
        {
            Renderer rend = targetObjects[i].GetComponent<Renderer>();
            if (rend != null && originalMaterials[i] != null)
                rend.material = originalMaterials[i];
        }
    }

    public void ResetSequence()
    {
        for (int i = 0; i < targetObjects.Length; i++)
        {
            GameObject obj = targetObjects[i];
            obj.SetActive(true);

            // Reset to original material
            Renderer rend = obj.GetComponent<Renderer>();
            if (rend != null && originalMaterials[i] != null)
                rend.material = originalMaterials[i];
        }

        currentIndex = 0;
    }

    private void GoToNextLevel()
    {
        SceneManager.LoadScene(nextSceneName);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        GameObject tempAudio = new GameObject("TempAudio");
        AudioSource aSource = tempAudio.AddComponent<AudioSource>();
        aSource.clip = clip;
        aSource.Play();

        Destroy(tempAudio, clip.length);
    }
}
