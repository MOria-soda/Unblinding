using System.Runtime.CompilerServices;
using UnityEngine;

public class SoundTrigger : MonoBehaviour
{
    public SoundTrigger nextTrigger; // Reference to the next SoundTrigger in the sequence
    public float triggerRadius = 5f; // Radius within which the player can trigger the sound
    public float minDistance = 1f; // Minimum distance for the sound to be heard
    public float maxDistance = 10f; // Maximum distance for the sound to be heard
    public GameObject endPanel;

    private AudioSource audioSource;
    private SphereCollider triggerCollider;
    private bool isActive = false;
    private bool isCompleted = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        triggerCollider = GetComponent<SphereCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.radius = triggerRadius;

        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 1.0f; // Make the sound 3D
        
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;

        audioSource.Stop(); // Ensure the audio source is stopped initially)
    }

    public void Activate()
    {
        if (isActive || isCompleted) return;
        {
            isActive = true;
            audioSource.Play();

            Debug.Log("SoundTrigger activated: " + gameObject.name);
        }
     }

        private void OnTriggerEnter(Collider other)
    {
        if (!isActive || isCompleted) return;

        if (other.CompareTag("Player"))
        {
            CompleteTrigger();
            
        }

    }

    private void CompleteTrigger()
    {
        isCompleted = true;
        isActive = false;
        audioSource.Stop();
        Debug.Log("SoundTrigger completed: " + gameObject.name);
        if (nextTrigger != null)
        {
            nextTrigger.Activate();
        }
        else
        {
            Debug.Log("No next SoundTrigger to activate. So activating the end soundTrigger.");
            
            endPanel.SetActive(true);
            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;// Unlock the cursor and make it visible
        }

        gameObject.SetActive(false); // Deactivate the current SoundTrigger object
    }
}