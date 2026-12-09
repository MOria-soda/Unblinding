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
        print("you have quit!");
        Application.Quit();
    }

    public void CancelQuit()
    {
        Panel.SetActive(false);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        print("you have returned to the menu!");
        SceneManager.LoadScene("MainMenu");
    }

    void Update()
    {
        if (Input.GetKeyDown("escape"))
        {
            print("esc input");
            PanelPause.SetActive(true);

            Time.timeScale = 0f;// Pause the game

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;// Unlock the cursor and make it visible
        }
    }
}
