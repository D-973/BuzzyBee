using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TouchableObject : MonoBehaviour
{
    public TouchSequenceManager sequenceManager;

    private void Awake()
    {
        if (sequenceManager == null)
            sequenceManager = FindObjectOfType<TouchSequenceManager>();
    }

    public void OnObjectTouched(HoverEnterEventArgs args)
    {
        if (sequenceManager != null)
        {
            sequenceManager.RegisterTouch(this.gameObject);
        }
    }
}
