using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// objetivos da fase: reage aos eventos do jogo (inimigo morto, item coletado) e mostra o progresso
public class ObjectiveManager : MonoBehaviour
{
    [System.Serializable]
    public class Objective
    {
        public string id;
        public string title;
        public int target = 1;
        [HideInInspector] public int current;
        public bool Done => current >= target;
    }

    public List<Objective> objectives = new List<Objective>();

    [Tooltip("Cria sozinho o objetivo 'Derrote os zumbis' com a quantidade de inimigos da fase")]
    public bool autoKillAllEnemies = true;
    public string enemyTag = "Enemy";

    public UnityEvent onAllCompleted;

    private bool completed;

    void OnEnable()
    {
        GameEvents.EnemyKilled += OnEnemyKilled;
        GameEvents.ItemCollected += OnItemCollected;
    }

    void OnDisable()
    {
        GameEvents.EnemyKilled -= OnEnemyKilled;
        GameEvents.ItemCollected -= OnItemCollected;
    }

    IEnumerator Start()
    {
        // espera um frame: os inimigos sao criados pelo Spawner no Start dele
        yield return null;
        if (!autoKillAllEnemies) yield break;

        int count = GameObject.FindGameObjectsWithTag(enemyTag).Length;
        if (count > 0)
            objectives.Add(new Objective { id = "inimigos", title = "Derrote os zumbis", target = count });
    }

    void OnEnemyKilled() => Progress("inimigos");
    void OnItemCollected(string id) => Progress(id);

    public void Progress(string id, int amount = 1)
    {
        foreach (var o in objectives)
        {
            if (o.id != id || o.Done) continue;
            o.current = Mathf.Min(o.current + amount, o.target);
        }
        CheckCompleted();
    }

    void CheckCompleted()
    {
        if (completed || objectives.Count == 0) return;
        foreach (var o in objectives)
            if (!o.Done) return;

        completed = true;
        onAllCompleted?.Invoke();
        Debug.Log("Todos os objetivos da fase concluidos.");
    }

    void OnGUI()
    {
        float y = 10f;
        foreach (var o in objectives)
        {
            string mark = o.Done ? "[x] " : "[ ] ";
            GUI.Label(new Rect(10, y, 400, 24), mark + o.title + " (" + o.current + "/" + o.target + ")");
            y += 22f;
        }
    }
}
