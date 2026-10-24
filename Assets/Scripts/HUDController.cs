using UnityEngine;
using UnityEngine.UI;
using TMPro;

// controla todos os elementos visuais do HUD
public class HUDController : MonoBehaviour
{
    [Header("Referências do Player")]

    // referência ao script de vida do player
    public PlayerHealth playerHealth;

    // referência ao controlador de essências
    public PlayerEssenceController essenceController;

    [Header("HUD de Vida")]

    // barra que mostra a vida atual
    public Slider healthSlider;

    // texto que mostra quantas vidas restam
    public TextMeshProUGUI livesText;

    [Header("HUD de Força")]

    // barra que mostra o tempo restante da força
    public Slider powerUpForcaSlider;

    // texto que mostra o tempo restante da força
    public TextMeshProUGUI powerUpForcaText;

    [Header("HUD de Velocidade")]

    // barra que mostra o tempo restante da velocidade
    public Slider powerUpVelocidadeSlider;

    // texto que mostra o tempo restante da velocidade
    public TextMeshProUGUI powerUpVelocidadeText;

    // executa a cada frame
    void Update()
    {
        // atualiza HUD da vida
        UpdateHealthHUD();

        // atualiza HUD da força
        UpdateStrengthHUD();

        // atualiza HUD da velocidade
        UpdateSpeedHUD();
    }

    // atualiza barra de vida e contador de vidas
    void UpdateHealthHUD()
    {
        // se não existir referência ao PlayerHealth, encerra
        if (playerHealth == null) return;

        // define o valor máximo da barra
        healthSlider.maxValue = playerHealth.maxHealth;

        // define o valor atual da barra
        healthSlider.value = playerHealth.currentHealth;

        // calcula quantas vidas restam
        int livesRemaining =
            playerHealth.maxDeaths - playerHealth.deaths;

        // atualiza texto
        livesText.text =
            "Vidas restantes: " + livesRemaining;
    }

    // atualiza HUD da força
    void UpdateStrengthHUD()
    {
        // se não existir controlador, encerra
        if (essenceController == null) return;

        // configura o valor máximo da barra
        powerUpForcaSlider.maxValue =
            essenceController.effectDuration;

        // verifica se força está ativa
        if (essenceController.strengthPowerUpActive)
        {
            // atualiza barra
            powerUpForcaSlider.value =
                essenceController.strengthTimeRemaining;

            // atualiza texto
            powerUpForcaText.text =
                "Força: " +
                Mathf.CeilToInt(
                    essenceController.strengthTimeRemaining
                ) + "s";
        }
        else
        {
            // zera barra
            powerUpForcaSlider.value = 0;

            // texto padrão
            powerUpForcaText.text =
                "Força";
        }
    }

    // atualiza HUD da velocidade
    void UpdateSpeedHUD()
    {
        // se não existir controlador, encerra
        if (essenceController == null) return;

        // configura valor máximo da barra
        powerUpVelocidadeSlider.maxValue =
            essenceController.effectDuration;

        // verifica se velocidade está ativa
        if (essenceController.speedPowerUpActive)
        {
            // atualiza barra
            powerUpVelocidadeSlider.value =
                essenceController.speedTimeRemaining;

            // atualiza texto
            powerUpVelocidadeText.text =
                "Velocidade: " +
                Mathf.CeilToInt(
                    essenceController.speedTimeRemaining
                ) + "s";
        }
        else
        {
            // zera barra
            powerUpVelocidadeSlider.value = 0;

            // texto padrão
            powerUpVelocidadeText.text =
                "Velocidade";
        }
    }
}