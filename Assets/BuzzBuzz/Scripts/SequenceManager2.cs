using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SequenceManager2 : MonoBehaviour
{
    public XRSimpleInteractable[] sequenceObjects; // Assign in inspector in order
    private int currentSequenceIndex = 0;

    private void OnEnable()
    {
        foreach (var interactable in sequenceObjects)
        {
            interactable.hoverEntered.AddListener(OnHoverEntered);
        }
    }

    private void OnDisable()
    {
        foreach (var interactable in sequenceObjects)
        {
            interactable.hoverEntered.RemoveListener(OnHoverEntered);
        }
    }

    public void OnHoverEntered(HoverEnterEventArgs args)
    {
        Debug.Log("Hover detected on: " + args.interactableObject.transform.name);

        XRSimpleInteractable interactedObject = args.interactableObject as XRSimpleInteractable;

        if (interactedObject == sequenceObjects[currentSequenceIndex])
        {
            Debug.Log("Correct sequence step: " + currentSequenceIndex);
            interactedObject.gameObject.SetActive(false);
            currentSequenceIndex++;

            // Check if sequence is complete
            if (currentSequenceIndex >= sequenceObjects.Length)
            {
                Debug.Log("Sequence Complete! Level Finished!");
                // Add your level completion logic here
            }
        }
        else
        {
            // Wrong object - reset sequence
            Debug.Log("Wrong object! Resetting sequence");
            ResetSequence();
        }
    }

    private void ResetSequence()
    {
        currentSequenceIndex = 0;

        // Reactivate all objects
        foreach (var obj in sequenceObjects)
        {
            obj.gameObject.SetActive(true);
        }
    }
}