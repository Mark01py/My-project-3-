using UnityEngine;
using System.Collections.Generic;

public class FaseManager : MonoBehaviour
{
    [System.Serializable]
    public class Fase
    {
        public string nome;
        public GameObject cenario;
        public Transform[] spawnPoints;
        public GameObject[] prefabsInimigos;
        public int quantidadeInimigos = 5;
        public float intervaloEntreSpawns = 0.5f;
    }

    [Header("Fases")]
    public List<Fase> fases = new List<Fase>();

    [Header("Referências")]
    public Transform player;

    private int faseAtual = 0;
    private int inimigosVivos = 0;

    private AudioController audioController;

    void Start()
    {
        audioController = Object.FindFirstObjectByType<AudioController>();
        if (fases.Count == 0)
        {
            Debug.LogError("Nenhuma fase configurada no FaseManager!");
            return;
        }
        IniciarFase(0);
    }

    void IniciarFase(int index)
    {
        if (index >= fases.Count)
        {
            Debug.Log("Todas as fases concluídas! Vitória!");
            // Toca som de vitória (índice 0)
            if (audioController != null)
                audioController.TocarEfeito(AudioController.SOM_VITORIA);
            return;
        }

        faseAtual = index;
        Fase fase = fases[faseAtual];

        // Ativa o cenário correto
        for (int i = 0; i < fases.Count; i++)
        {
            if (fases[i].cenario != null)
                fases[i].cenario.SetActive(i == faseAtual);
        }

        SpawnarInimigos(fase);
    }

    void SpawnarInimigos(Fase fase)
    {
        if (fase.spawnPoints.Length == 0)
        {
            Debug.LogWarning("Nenhum spawn point definido para a fase " + fase.nome);
            return;
        }

        inimigosVivos = fase.quantidadeInimigos;

        for (int i = 0; i < fase.quantidadeInimigos; i++)
        {
            Transform spawn = fase.spawnPoints[Random.Range(0, fase.spawnPoints.Length)];
            GameObject prefab = fase.prefabsInimigos[Random.Range(0, fase.prefabsInimigos.Length)];
            Instantiate(prefab, spawn.position, spawn.rotation);
        }
    }

    public void InimigoMorreu()
    {
        inimigosVivos--;
        if (inimigosVivos <= 0)
        {
            IniciarFase(faseAtual + 1);
        }
    }

    public void ResetarJogo()
    {
        // Limpeza opcional
        IniciarFase(0);
    }
}