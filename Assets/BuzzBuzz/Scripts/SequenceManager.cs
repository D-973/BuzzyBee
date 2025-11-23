using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SequenceManager : MonoBehaviour
{
    [Header("Sequence Settings")]
    public List<GameObject> correctSequence = new List<GameObject>();
    public float disappearDelay = 0.1f;

    [Header("Feedback")]
    public GameObject levelCompleteUI;
    public AudioSource correctSound;
    public AudioSource wrongSound;
    public AudioSource completeSound;

    private List<GameObject> playerSequence = new List<GameObject>();
    private int currentIndex = 0;
    private bool levelComplete = false;

    void Start()
    {
        // Initialize all sequence objects
        SetupSequenceObjects();
    }

    void SetupSequenceObjects()
    {
        foreach (GameObject obj in correctSequence)
        {
            SequenceObject seqObj = obj.GetComponent<SequenceObject>();
            if (seqObj == null)
            {
                seqObj = obj.AddComponent<SequenceObject>();
            }
            seqObj.Initialize(this);
        }
    }

    public void ObjectTouched(GameObject touchedObject)
    {
        if (levelComplete) return;

        // Check if this is the correct next object in sequence
        if (currentIndex < correctSequence.Count &&
            touchedObject == correctSequence[currentIndex])
        {
            // Correct object touched
            HandleCorrectTouch(touchedObject);
        }
        else
        {
            // Wrong object touched - reset sequence
            HandleWrongTouch();
        }
    }

    void HandleCorrectTouch(GameObject obj)
    {
        playerSequence.Add(obj);
        currentIndex++;

        // Play correct sound
        if (correctSound != null)
            correctSound.Play();

        // Make object disappear
        StartCoroutine(DisappearObject(obj));

        // Check if sequence is complete
        if (currentIndex >= correctSequence.Count)
        {
            CompleteLevel();
        }
    }

    void HandleWrongTouch()
    {
        // Play wrong sound
        if (wrongSound != null)
            wrongSound.Play();

        // Reset sequence
        ResetSequence();
    }

    System.Collections.IEnumerator DisappearObject(GameObject obj)
    {
        yield return new WaitForSeconds(disappearDelay);

        // Add disappear effect here if desired
        obj.SetActive(false);
    }

    void ResetSequence()
    {
        // Reactivate all objects
        foreach (GameObject obj in correctSequence)
        {
            obj.SetActive(true);
        }

        playerSequence.Clear();
        currentIndex = 0;

        Debug.Log("Sequence reset! Try again.");
    }

    void CompleteLevel()
    {
        levelComplete = true;

        if (completeSound != null)
            completeSound.Play();

        if (levelCompleteUI != null)
            levelCompleteUI.SetActive(true);

        Debug.Log("Level Complete!");
    }
}