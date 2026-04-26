using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("CharacterSelect");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}