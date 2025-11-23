using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class TouchSequenceManager2 : MonoBehaviour
{
    [Header("Touch Targets")]
    public GameObject[] targetObjects;
    private int currentIndex = 0;

    [Header("Audio")]
    public AudioClip correctSound;
    public AudioClip incorrectSound;

    [Header("Materials")]
    public Material touchedMaterial;
    public Material errorMaterial;
    private Material[] originalMaterials;

    [Header("UI Panels")]
    public GameObject successPanel;
    public GameObject failurePanel;

    [Header("UI Buttons")]
    public Button nextLevelButton;
    public Button retryButton;

    [Header("Level Settings")]
    public string nextSceneName; // 👈 added back for Next Level button

    private bool sequenceEnded = false;

    private void Start()
    {
        // Store original materials
        originalMaterials = new Material[targetObjects.Length];
        for (int i = 0; i < targetObjects.Length; i++)
        {
            Renderer rend = targetObjects[i].GetComponent<Renderer>();
            if (rend != null)
                originalMaterials[i] = rend.material;
        }

        // Hide UI panels initially
        if (successPanel) successPanel.SetActive(false);
        if (failurePanel) failurePanel.SetActive(false);

        // Assign button listeners
        if (retryButton) retryButton.onClick.AddListener(RetryLevel);
        if (nextLevelButton) nextLevelButton.onClick.AddListener(GoToNextLevel);
    }

    // 🔹 Called when object is touched/hovered (from XR Simple Interactable)
    public void OnObjectTouched(HoverEnterEventArgs args)
    {
        if (sequenceEnded) return; // Prevent extra input after finish

        GameObject touchedObject = args.interactableObject.transform.gameObject;
        RegisterTouch(touchedObject);
    }

    public void RegisterTouch(GameObject touchedObject)
    {
        if (touchedObject == targetObjects[currentIndex])
        {
            PlaySound(correctSound);

            Renderer rend = touchedObject.GetComponent<Renderer>();
            if (rend != null && touchedMaterial != null)
                rend.material = touchedMaterial;

            StartCoroutine(DisableAfterDelay(touchedObject, 0.3f));

            currentIndex++;

            if (currentIndex >= targetObjects.Length)
            {
                Debug.Log("✅ Level completed!");
                sequenceEnded = true;
                ShowSuccessUI();
            }
        }
        else
        {
            PlaySound(incorrectSound);
            Debug.Log("❌ Wrong order!");
            FlashErrorMaterials();

            sequenceEnded = true;
            Invoke(nameof(ShowFailureUI), 0.5f);
        }
    }

    private System.Collections.IEnumerator DisableAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
    }

    private void FlashErrorMaterials()
    {
        foreach (var obj in targetObjects)
        {
            Renderer rend = obj.GetComponent<Renderer>();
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
        sequenceEnded = false;
        for (int i = 0; i < targetObjects.Length; i++)
        {
            GameObject obj = targetObjects[i];
            obj.SetActive(true);

            Renderer rend = obj.GetComponent<Renderer>();
            if (rend != null && originalMaterials[i] != null)
                rend.material = originalMaterials[i];
        }

        currentIndex = 0;
    }

    private void ShowSuccessUI()
    {
        if (successPanel)
            successPanel.SetActive(true);
    }

    private void ShowFailureUI()
    {
        if (failurePanel)
            failurePanel.SetActive(true);
    }

    private void RetryLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void GoToNextLevel()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("⚠️ No next scene name set in TouchSequenceManager2!");
        }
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
