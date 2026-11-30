using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuController : MonoBehaviour
{
    public GameObject echoWavePrefab;
    public Transform waveSpawnPoint;
    public CanvasGroup menuCanvasGroup;

    public float revealDelay = 0.3f;
    public float fadeDuration = 1.5f;

    public string gameSceneName = "GameScene"; // Name of the scene to load

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menuCanvasGroup.alpha = 0f; // Start with the menu invisible
        menuCanvasGroup.interactable = false; // Disable interaction initially
        menuCanvasGroup.blocksRaycasts = false; // Disable raycast blocking initially

        StartCoroutine(PlayMenuIntro());

    }

    IEnumerator PlayMenuIntro()
    {
        if (echoWavePrefab != null && waveSpawnPoint != null)
        {
            Instantiate(echoWavePrefab, waveSpawnPoint.position, Quaternion.identity);
            
        }

        yield return new WaitForSeconds(revealDelay);
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / fadeDuration);

            menuCanvasGroup.alpha = progress;
            yield return null;
        }

        menuCanvasGroup.alpha = 1f; // Ensure fully visible
        menuCanvasGroup.interactable = true; // Enable interaction
        menuCanvasGroup.blocksRaycasts = true; // Enable raycast blocking
    }

    public void StartGame()
    {
        // Load the game scene
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game button clicked");
        // Quit the application
        Application.Quit();
    }


}
