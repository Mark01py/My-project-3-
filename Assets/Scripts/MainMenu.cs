using UnityEngine;
using UnityEngine.SceneManagement;

// controla os botões do menu principal: jogar, controles, créditos e sair
public class MainMenu : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject painelControles;
    public GameObject painelCreditos;

    void Start()
    {
        FecharPaineis();
    }

    // inicia o jogo
    public void StartGame()
    {
        SceneManager.LoadScene("Scene 1");
    }

    public void MostrarControles()
    {
        FecharPaineis();
        if (painelControles != null) painelControles.SetActive(true);
    }

    public void MostrarCreditos()
    {
        FecharPaineis();
        if (painelCreditos != null) painelCreditos.SetActive(true);
    }

    // botão "Voltar" dos painéis
    public void FecharPaineis()
    {
        if (painelControles != null) painelControles.SetActive(false);
        if (painelCreditos != null) painelCreditos.SetActive(false);
    }

    // fecha o jogo
    public void QuitGame()
    {
        Application.Quit();

        // aparece apenas no Editor
        Debug.Log("Jogo encerrado");
    }
}
