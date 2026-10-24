using UnityEngine;
using UnityEngine.SceneManagement;

// controla os botões da tela de derrota
public class DefeatMenu : MonoBehaviour
{
    [Header("Nome do menu principal")]

    // cena do menu principal
    public string mainMenuScene = "MainMenu";

    void Start()
    {
        // garante que o jogo não fique pausado
        Time.timeScale = 1f;

        // libera o cursor para clicar nos botões
        Cursor.lockState = CursorLockMode.None;

        // deixa o cursor visível
        Cursor.visible = true;
    }

    // chamado pelo botão "Reiniciar Fase"
    public void RestartGame()
    {
        // recupera a última fase salva pelo PlayerHealth
        string lastScene =
            PlayerPrefs.GetString(
                "LastGameScene",
                "Scene1"
            );

        // carrega a fase onde o jogador perdeu (verifica se a cena está disponível)
        if (Application.CanStreamedLevelBeLoaded(lastScene))
        {
            SceneManager.LoadScene(lastScene);
        }
        else
        {
            Debug.LogError("Cena '" + lastScene + "' não está nas Build Settings ou não foi carregada por AssetBundle. Adicione-a em File->Build Settings ou em Build Profiles.");
        }
    }

    // chamado pelo botão "Voltar ao Menu"
    public void BackToMenu()
    {
        // volta para o menu principal
        if (Application.CanStreamedLevelBeLoaded(mainMenuScene))
        {
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            Debug.LogError("Cena '" + mainMenuScene + "' não está nas Build Settings ou não foi carregada por AssetBundle. Adicione-a em File->Build Settings ou em Build Profiles.");
        }
    }
}