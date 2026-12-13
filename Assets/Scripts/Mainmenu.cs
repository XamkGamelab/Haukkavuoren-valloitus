using UnityEngine;
using UnityEngine.SceneManagement;

public class Mainmenu : MonoBehaviour
{
    public GameObject levelSelectPanel;
    public GameObject mainmenuPanel;


    public void OpenLevel(string _id)
    {
        SceneManager.LoadScene(_id);
    }

    public void OpenLevelSelect()
    {
        levelSelectPanel.SetActive(true);
        mainmenuPanel.SetActive(false);
    }

    public void CLoseLevelSelect()
    {
        levelSelectPanel.SetActive(false);
        mainmenuPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
