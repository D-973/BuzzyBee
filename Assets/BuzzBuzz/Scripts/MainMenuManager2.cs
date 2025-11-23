using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class MainMenuManager2 : MonoBehaviour
{
    public TMP_Dropdown levelDropdown;
    public Button playButton;
    public Button quitButton;
    public Button howToPlayButton;   // 🔹 Added HTP button

    [Header("Scenes")]
    [SerializeField] private List<string> sceneNames = new List<string>(); // For the dropdown
    public string howToPlaySceneName;  // 🔹 Scene name for How to Play

    private int selectedIndex = 0;

    void Start()
    {
        PopulateDropdown();

        levelDropdown.onValueChanged.AddListener(OnLevelChanged);
        playButton.onClick.AddListener(OnPlayClicked);
        quitButton.onClick.AddListener(OnQuitClicked);
        howToPlayButton.onClick.AddListener(OnHowToPlayClicked); // 🔹 Listener for HTP button
    }

    void PopulateDropdown()
    {
        levelDropdown.ClearOptions();
        levelDropdown.AddOptions(sceneNames);
    }

    void OnLevelChanged(int index)
    {
        selectedIndex = index;
    }

    public void OnPlayClicked()
    {
        if (sceneNames.Count == 0) return;

        string sceneName = sceneNames[selectedIndex];
        Debug.Log("Loading scene: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    public void OnHowToPlayClicked()
    {
        if (string.IsNullOrEmpty(howToPlaySceneName))
        {
            Debug.LogWarning("How to Play scene name is not set!");
            return;
        }

        Debug.Log("Loading How to Play scene: " + howToPlaySceneName);
        SceneManager.LoadScene(howToPlaySceneName);
    }

    public void OnQuitClicked()
    {
        Debug.Log("Quitting game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
