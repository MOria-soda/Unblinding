using UnityEngine;
using UnityEngine.SceneManagement;

public class CongratulationButtonController : MonoBehaviour
{
    public GameObject Panel;
    public GameObject QuitButton;
    public GameObject ReturnMenu;
    public GameObject PanelPause;

    public void QuitApplication()
    {
        print("you have quit!");
        Panel.SetActive(false);
        Application.Quit();

    }

    public void QuitButtonApplication()
    {
        Panel.SetActive(true);
        Application.Quit();
    }

    public void CancelQuit()
    {
        Panel.SetActive(false);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void update()
    {
        if (Input.GetKeyDown("escape"))
        {
            print("esc input");
            PanelPause.SetActive(true);
        }
    }
}
