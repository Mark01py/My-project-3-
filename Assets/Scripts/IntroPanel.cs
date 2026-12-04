using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// introdução da fase 1: mostra o objetivo e os controles e mantém o jogo parado até o jogador apertar uma tecla
public class IntroPanel : MonoBehaviour
{
    public GameObject painel;

    private bool aberto;

    IEnumerator Start()
    {
        // espera o InGameController terminar o Start dele (que zera o timeScale)
        yield return null;
        if (painel == null) yield break;

        painel.SetActive(true);
        Time.timeScale = 0f;
        aberto = true;
    }

    void Update()
    {
        if (!aberto) return;

        bool apertou = (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                    || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
        if (apertou) Fechar();
    }

    public void Fechar()
    {
        if (!aberto) return;

        painel.SetActive(false);
        Time.timeScale = 1f;
        aberto = false;
    }
}
