using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// controla a vida, morte e respawn do player
public class PlayerHealth : MonoBehaviour
{
    [Header("Configurações de Vida")]

    // vida máxima do player
    public float maxHealth = 100f;

    // vida atual do player
    public float currentHealth;

    // quantidade de mortes do player
    public int deaths { get; private set; } = 0;

    // máximo de mortes antes de ir para a tela de derrota
    public int maxDeaths = 3;

    // nome da cena de derrota
    public string defeatSceneName = "DefeatScene";

    // ponto onde o player renasce
    public Transform respawnPoint;

    [Header("Configurações de Invencibilidade")]

    // tempo que o player fica imune depois de tomar dano
    public float invincibilityDuration = 0.5f;

    // controla quando o player pode tomar dano novamente
    private float nextDamageAllowedTime = 0f;

    void Start()
    {
        // começa com vida cheia
        currentHealth = maxHealth;
    }

    // causa dano no player
    public void TakeDamage(float damage)
    {
        // se ainda está invencível, ignora o dano
        if (Time.time < nextDamageAllowedTime)
        {
            return;
        }

        // ativa invencibilidade temporária
        nextDamageAllowedTime = Time.time + invincibilityDuration;

        // reduz a vida
        currentHealth -= damage;

        // feedback visual (flash vermelho na tela) e animação de dano
        GameEvents.RaisePlayerDamaged(damage);
        if (currentHealth > 0f) Animar("Hurt");

        Debug.Log("Player tomou dano. Vida atual: " + currentHealth);

        // se a vida acabou, morre
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // recupera vida do player
    public void Heal(float amount)
    {
        // soma a cura
        currentHealth += amount;

        // impede passar da vida máxima
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        Debug.Log("Player curou. Vida atual: " + currentHealth);
    }

    // controla a morte do player
    void Die()
    {
        // pega o controlador de essências no player
        PlayerEssenceController essenceController =
            GetComponent<PlayerEssenceController>();

        // se existir, reseta todos os power-ups ao morrer
        if (essenceController != null)
        {
            essenceController.ResetPowerUps();
        }

        // aumenta o número de mortes
        deaths++;

        Debug.Log("Player morreu. Mortes: " + deaths);

        // animação de morte: o personagem cai, o jogo espera um instante e só então renasce ou vai para a derrota
        StartCoroutine(SequenciaDeMorte(deaths >= maxDeaths));
    }

    IEnumerator SequenciaDeMorte(bool definitiva)
    {
        // invencível e parado enquanto cai
        nextDamageAllowedTime = Time.time + 100f;
        var mov = GetComponent<PlayerMovement>();
        if (mov != null) mov.enabled = false;
        Rigidbody corpo = GetComponent<Rigidbody>();
        if (corpo != null) corpo.linearVelocity = Vector3.zero;
        Animar("Die");

        yield return new WaitForSeconds(1.3f);

        // se atingiu o limite de mortes, vai para a tela de derrota
        if (definitiva)
        {
            // salva a fase atual antes de ir para a tela de derrota
            // isso permite o botão "Reiniciar fase" voltar para a fase certa
            PlayerPrefs.SetString(
                "LastGameScene",
                SceneManager.GetActiveScene().name
            );

            // garante que a informação foi salva
            PlayerPrefs.Save();

            // carrega a tela de derrota
            ScreenFader.Carregar(defeatSceneName);
        }
        else
        {
            // se ainda não atingiu o limite de mortes, renasce
            Respawn();
            Animar("Revive");
            if (mov != null) mov.enabled = true;
        }
    }

    // dispara um trigger do Animator humanoide do Skatista (Hurt, Die, Revive), se existir
    void Animar(string trigger)
    {
        foreach (var a in GetComponentsInChildren<Animator>())
            if (a.isHuman) { a.SetTrigger(trigger); return; }
    }

    // renasce o player
    void Respawn()
    {
        // volta a vida ao máximo
        currentHealth = maxHealth;

        // dá imunidade ao renascer
        nextDamageAllowedTime = Time.time + 1f;

        // leva o player para o ponto de respawn
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
            transform.rotation = respawnPoint.rotation;
        }

        // zera forças físicas
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}