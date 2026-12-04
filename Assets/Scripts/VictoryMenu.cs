using UnityEngine;
using UnityEngine.SceneManagement;

// controla os botões da tela de vitória
public class VictoryMenu : MonoBehaviour
{
    [Header("Nome da fase para jogar novamente")]

    // nome da cena da fase principal
    public string gameScene = "Scene 1";

    [Header("Nome do menu principal")]

    // nome da cena do menu principal
    public string mainMenuScene = "MainMenu";

    void Start()
    {
        // garante que o jogo volte ao tempo normal
        Time.timeScale = 1f;

        // libera o mouse para clicar nos botões
        Cursor.lockState = CursorLockMode.None;

        // deixa o mouse visível
        Cursor.visible = true;

        // som de vitória (o AudioController da cena para a música do jogo e toca o efeito)
        var audio = FindFirstObjectByType<AudioController>();
        if (audio != null) audio.TocarEfeito(AudioController.SOM_VITORIA);
    }

    // chamado pelo botão "Jogar novamente"
    public void PlayAgain()
    {
        // carrega a fase novamente
        ScreenFader.Carregar("Scene 1");
    }

    // chamado pelo botão "Voltar ao menu"
    public void BackToMenu()
    {
        // carrega o menu principal
        ScreenFader.Carregar(mainMenuScene);
    }
}