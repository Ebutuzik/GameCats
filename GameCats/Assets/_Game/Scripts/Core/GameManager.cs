using UnityEngine;

public class GameManager : MonoBehaviour
{
    private GameState currentState;

    private void Start()
    {
        currentState = GameState.Boot;
        StartGame();
    }

    public void StartGame()
    {
        LoadScene("MainMenu");
    }

    public void LoadScene(string sceneName)
    {
        // Implement scene loading logic here
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}