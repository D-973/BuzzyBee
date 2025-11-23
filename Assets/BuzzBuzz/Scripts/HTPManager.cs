using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HTPManager : MonoBehaviour
{
    [Header("Audio Guide")]
    public AudioSource audioSource;      // Audio player in scene
    public AudioClip guideClip;          // The guide narration audio

    [Header("UI")]
    public Button backButton;            // Button to return to main menu

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    void Start()
    {
        // Play audio guide once at the beginning
        if (audioSource != null && guideClip != null)
        {
            audioSource.clip = guideClip;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioSource atau GuideClip belum diset di HTPManager!");
        }

        // Back button listener
        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackClicked);
        }
        else
        {
            Debug.LogWarning("Back Button belum diset di HTPManager!");
        }
    }

    public void OnBackClicked()
    {
        Debug.Log("Returning to Main Menu...");
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
