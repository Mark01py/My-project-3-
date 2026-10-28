using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// coloca os prefabs de mecanicas perto do player na Scene 1, para testar
public static class ColocarMecanicasScene1
{
    const string Pasta = "Assets/Prefab/Mecanicas/";
    const string Cena = "Assets/Scenes/Scene 1.unity";

    [MenuItem("Tools/Colocar mecanicas na Scene 1")]
    public static void Colocar()
    {
        var cena = EditorSceneManager.OpenScene(Cena, OpenSceneMode.Single);
        var player = GameObject.FindWithTag("Player");
        if (player == null) { Debug.LogError("Sem Player na Scene 1"); return; }

        // base do player: centro da capsula menos metade da altura
        var capsula = player.GetComponent<CapsuleCollider>();
        float chao = player.transform.position.y - (capsula != null ? capsula.height * 0.5f * player.transform.lossyScale.y : 1f);
        if (Physics.Raycast(player.transform.position, Vector3.down, out RaycastHit hit, 5f, ~0, QueryTriggerInteraction.Ignore)
            && !hit.transform.IsChildOf(player.transform))
            chao = hit.point.y;

        Vector3 p = player.transform.position;
        Colocar("Checkpoint", new Vector3(p.x + 5f, chao + 0.1f, p.z), Quaternion.identity);
        Colocar("CaixaDestrutivel", new Vector3(p.x + 3f, chao + 0.5f, p.z + 4f), Quaternion.identity);
        Colocar("CaixaDestrutivel", new Vector3(p.x + 4.5f, chao + 0.5f, p.z + 4f), Quaternion.identity);
        Colocar("PlataformaMovel", new Vector3(p.x, chao + 0.15f, p.z - 8f), Quaternion.identity);
        Colocar("PortaHinge", new Vector3(p.x + 8f, chao + 1.5f, p.z + 6f), Quaternion.Euler(0f, 90f, 0f));

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("Mecanicas colocadas na Scene 1 (chao em y=" + chao + ").");
    }

    static void Colocar(string nome, Vector3 posicao, Quaternion rotacao)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Pasta + nome + ".prefab");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetPositionAndRotation(posicao, rotacao);
    }
}
