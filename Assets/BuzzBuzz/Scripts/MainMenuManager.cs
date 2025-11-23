using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class MainMenuManager : MonoBehaviour
{
    public TMP_Dropdown levelDropdown;
    public Button playButton;
    public Button quitButton; //  Added quit button

    [Header("Scenes to show in dropdown")]
    [SerializeField]
    private List<string> sceneNames = new List<string>(); // Editable in Inspector

    private int selectedIndex = 0;

    void Start()
    {
        PopulateDropdown();
        levelDropdown.onValueChanged.AddListener(OnLevelChanged);
        playButton.onClick.AddListener(OnPlayClicked);
        quitButton.onClick.AddListener(OnQuitClicked); //  Added listener for quit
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

    public void OnQuitClicked()
    {
        Debug.Log("Quitting game...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // For editor
#else
        Application.Quit(); // For build
#endif
    }
}
