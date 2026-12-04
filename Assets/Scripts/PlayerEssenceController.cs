using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

// controla as essências coletadas e usadas pelo player
public class PlayerEssenceController : MonoBehaviour
{
    [Header("Essência Atual")]

    // indica se o player está carregando uma essência
    public bool hasEssence = false;

    // armazena qual essência foi coletada
    public EssenceType currentEssence;

    [Header("Configuração Geral")]

    // duração dos efeitos temporários de força e velocidade
    public float effectDuration = 10f;

    [Header("Essência de Vida")]

    // quantidade de vida recuperada ao usar a essência de vida
    public float healAmount = 50f;

    [Header("Essência de Velocidade")]

    // referência ao script de movimentação do player
    public PlayerMovement playerMovement;

    // multiplicador da velocidade
    // exemplo: 1.5 = 50% mais rápido
    public float speedMultiplier = 1.5f;

    [Header("Essência de Força")]

    // referência à garrafa usada para atacar
    public Garrafa garrafa;

    // multiplicador do dano
    // exemplo: 2 = dobro do dano
    public float damageMultiplier = 2f;

    [Header("Animação do Vape")]

    // animator responsável pela animação do vape
    public Animator animator;

    [Header("HUD - Velocidade")]

    // informa se a essência de velocidade está ativa
    public bool speedPowerUpActive = false;

    // tempo restante da essência de velocidade
    public float speedTimeRemaining = 0f;

    [Header("HUD - Força")]

    // informa se a essência de força está ativa
    public bool strengthPowerUpActive = false;

    // tempo restante da essência de força
    public float strengthTimeRemaining = 0f;

    // guarda a Coroutine atual de velocidade
    private Coroutine speedCoroutine;

    // guarda a Coroutine atual de força
    private Coroutine strengthCoroutine;

    // Referência ao AudioController
    private AudioController audioController;

    // animator humanoide do Skatista (parametro Drink)
    private Animator skatistaAnimator;

    void Start()
    {
        audioController = FindFirstObjectByType<AudioController>();

        foreach (var a in GetComponentsInChildren<Animator>())
            if (a.isHuman) { skatistaAnimator = a; break; }
    }

    // animacao de beber do personagem ao usar a essencia
    void PlayDrink()
    {
        if (skatistaAnimator != null)
            skatistaAnimator.SetTrigger("Drink");

        // usar a essencia tambem faz barulho
        var noise = GetComponent<PlayerNoise>();
        if (noise != null) noise.MakeNoise(noise.essenceNoise);
    }

    // executa a cada frame
    void Update()
    {
        // ao apertar Espaço tenta usar a essência atual (novo Input System)
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            UseEssence();
        }
    }

    // chamada quando o player encosta em uma essência
    public bool CollectEssence(EssenceType essence)
    {
        // impede coletar outra essência enquanto já possui uma guardada
        if (hasEssence)
        {
            Debug.Log("Você já possui uma essência.");
            return false;
        }

        // guarda a essência coletada
        currentEssence = essence;

        // marca que agora possui uma essência
        hasEssence = true;

        Debug.Log("Essência coletada: " + essence);

        return true;
    }

    // usa a essência armazenada
    // usa a essência guardada (mesma ação da tecla Espaço); também usado por testes automatizados
    public void UsarEssencia()
    {
        UseEssence();
    }

    void UseEssence()
    {
        // se não possui essência, não faz nada
        if (!hasEssence) return;

        // essência de vida tem regra própria
        if (currentEssence == EssenceType.Health)
        {
            UseHealthEssence();
            return;
        }

        // toca a animação de beber e o som
        PlayDrink();
        if (audioController != null)
            audioController.TocarEfeito(AudioController.SOM_VAPE);

        // usa essência de velocidade
        if (currentEssence == EssenceType.Speed)
        {
            // se já estava com velocidade ativa, reinicia o tempo
            if (speedCoroutine != null)
            {
                StopCoroutine(speedCoroutine);
                EndSpeedEffect();
            }

            speedCoroutine = StartCoroutine(UseSpeedEssence());
        }

        // usa essência de força
        else if (currentEssence == EssenceType.Strength)
        {
            // se já estava com força ativa, reinicia o tempo
            if (strengthCoroutine != null)
            {
                StopCoroutine(strengthCoroutine);
                EndStrengthEffect();
            }

            strengthCoroutine = StartCoroutine(UseStrengthEssence());
        }

        // libera espaço para coletar outra essência
        hasEssence = false;
    }

    // usa a essência de vida
    void UseHealthEssence()
    {
        // procura o script de vida no player
        PlayerHealth playerHealth = GetComponent<PlayerHealth>();

        // se não encontrou o script, encerra
        if (playerHealth == null) return;

        // impede gastar essência se a vida já estiver cheia
        if (playerHealth.currentHealth >= playerHealth.maxHealth)
        {
            Debug.Log("Vida já está cheia. Essência não foi usada.");
            return;
        }

        // toca a animação de beber e o som
        PlayDrink();
        if (audioController != null)
            audioController.TocarEfeito(AudioController.SOM_VAPE);

        // cura o player
        playerHealth.Heal(healAmount);

        // remove a essência usada
        hasEssence = false;

        Debug.Log("Essência de vida usada.");
    }

    // efeito temporário de velocidade
    IEnumerator UseSpeedEssence()
    {
        // marca que velocidade está ativa
        speedPowerUpActive = true;

        // começa o contador do HUD
        speedTimeRemaining = effectDuration;

        // aumenta a velocidade
        if (playerMovement != null)
        {
            playerMovement.moveSpeed *= speedMultiplier;
        }

        Debug.Log("Essência de velocidade ativada.");

        // contador regressivo
        while (speedTimeRemaining > 0)
        {
            speedTimeRemaining -= Time.deltaTime;
            yield return null;
        }

        // encerra o efeito
        EndSpeedEffect();

        // limpa referência da coroutine
        speedCoroutine = null;

        Debug.Log("Essência de velocidade acabou.");
    }

    // encerra o efeito de velocidade
    void EndSpeedEffect()
    {
        // só remove o efeito se ele estava ativo
        if (!speedPowerUpActive) return;

        // devolve a velocidade original
        if (playerMovement != null)
        {
            playerMovement.moveSpeed /= speedMultiplier;
        }

        // zera dados do HUD
        speedTimeRemaining = 0f;
        speedPowerUpActive = false;
    }

    // efeito temporário de força
    IEnumerator UseStrengthEssence()
    {
        // marca que força está ativa
        strengthPowerUpActive = true;

        // começa o contador do HUD
        strengthTimeRemaining = effectDuration;

        // aumenta o dano da garrafa
        if (garrafa != null)
        {
            garrafa.damage *= damageMultiplier;
        }

        Debug.Log("Essência de força ativada.");

        // contador regressivo
        while (strengthTimeRemaining > 0)
        {
            strengthTimeRemaining -= Time.deltaTime;
            yield return null;
        }

        // encerra o efeito
        EndStrengthEffect();

        // limpa referência da coroutine
        strengthCoroutine = null;

        Debug.Log("Essência de força acabou.");
    }

    // encerra o efeito de força
    void EndStrengthEffect()
    {
        // só remove o efeito se ele estava ativo
        if (!strengthPowerUpActive) return;

        // devolve o dano original
        if (garrafa != null)
        {
            garrafa.damage /= damageMultiplier;
        }

        // zera dados do HUD
        strengthTimeRemaining = 0f;
        strengthPowerUpActive = false;
    }
    
    // remove todos os power-ups ativos
    public void ResetPowerUps()
    {
        // para a coroutine da velocidade
        if (speedCoroutine != null)
        {
            StopCoroutine(speedCoroutine);
            speedCoroutine = null;
        }

        // para a coroutine da força
        if (strengthCoroutine != null)
        {
            StopCoroutine(strengthCoroutine);
            strengthCoroutine = null;
        }

        // remove o efeito da velocidade
        EndSpeedEffect();

        // remove o efeito da força
        EndStrengthEffect();

        // remove essência guardada
        hasEssence = false;

        // zera os contadores do HUD
        speedTimeRemaining = 0f;
        strengthTimeRemaining = 0f;

        // desativa os indicadores do HUD
        speedPowerUpActive = false;
        strengthPowerUpActive = false;

        Debug.Log("Todos os power-ups foram resetados.");
    }
}