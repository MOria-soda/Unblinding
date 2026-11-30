using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuStartButton : MonoBehaviour
{
    public EchoTarget echoTarget;
    public Collider startHitbox;

    public float visibleDuration = 2f;

    public string gameSceneName = "GameScene"; // Replace with your actual game scene name

    private float visibleUntil = -1f;
    private bool isLoading = false;

    public bool IsInteractable
    {
        get { return Time.time < visibleUntil && !isLoading; }
    }

    public void Reveal()
    {
        visibleUntil = Time.time + visibleDuration;
    }

    public bool WasClicked(Ray ray)
    {
        if (!IsInteractable || startHitbox == null)
            return false;

        return startHitbox.Raycast(ray, out RaycastHit hit, 1000f);
    }

    public void StartGame()
    {
        if (!IsInteractable)
            return;
        isLoading = true;
        SceneManager.LoadScene(gameSceneName);
    }

}
