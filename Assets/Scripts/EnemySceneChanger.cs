using UnityEngine;
using UnityEngine.SceneManagement;

// controla a troca de fase quando todos os inimigos forem derrotados
public class EnemySceneChanger : MonoBehaviour
{
    [Header("Próxima cena")]
    public string nextSceneName;

    [Header("Configuração dos Inimigos")]
    public string enemyTag = "Enemy";

    private bool sceneChanging = false;
    private int initialEnemyCount = -1;

    void Start()
    {
        initialEnemyCount = GameObject.FindGameObjectsWithTag(enemyTag).Length;
    }

    void Update()
    {
        if (sceneChanging)
        {
            return;
        }

        if (initialEnemyCount == 0)
        {
            return;
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        if (enemies.Length == 0)
        {
            sceneChanging = true;
            ChangeToNextScene();
        }
    }

    private void ChangeToNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning("EnemySceneChanger: nome da próxima cena não foi configurado.");
            return;
        }

        Debug.Log("Todos os inimigos foram derrotados. Carregando a próxima cena: " + nextSceneName);
        SceneManager.LoadScene(nextSceneName);
    }
}