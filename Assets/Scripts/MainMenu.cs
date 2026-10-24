using UnityEngine;
using UnityEngine.SceneManagement;

// controla os botões do menu principal
public class MainMenu : MonoBehaviour
{
    // inicia o jogo
    public void StartGame()
    {
        SceneManager.LoadScene("Scene 1");
    }

    // fecha o jogo
    public void QuitGame()
    {
        Application.Quit();

        // aparece apenas no Editor
        Debug.Log("Jogo encerrado");
    }
}