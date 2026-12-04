using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

// controla o pause dentro do jogo
public class InGameController : MonoBehaviour
{
    // painel do menu de pause
    public GameObject pauseMenu;

    // controla se o jogo está pausado
    bool isPaused = false;

    void Start()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // aperta ESC para pausar/despausar
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Pause();
        }
    }

    // pausa ou despausa o jogo
    public void Pause()
    {
        if (isPaused)
        {
            Time.timeScale = 1;
            pauseMenu.SetActive(false);
            isPaused = false;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Time.timeScale = 0;
            pauseMenu.SetActive(true);
            isPaused = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // reinicia a fase atual
    public void Restart()
    {
        Time.timeScale = 1;
        isPaused = false;

        ScreenFader.Carregar(SceneManager.GetActiveScene().name);
    }

    // volta para o menu principal
    public void MainMenu()
    {
        Time.timeScale = 1;
        isPaused = false;

        ScreenFader.Carregar("MainMenu");
    }
}