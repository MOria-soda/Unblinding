using UnityEngine;

public class AudioGuidanceController : MonoBehaviour
{
    public SoundTrigger firstTrigger; // Reference to the first SoundTrigger in the sequence

    public bool startAutomatically = true; // Whether to start the sequence automatically
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (startAutomatically && firstTrigger != null)
        {
            firstTrigger.Activate();
        }
        else
        {
            Debug.LogWarning("First SoundTrigger is not assigned in AudioGuidanceController.");
        }
    }
}
