using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine;
// coloca o AudioController (prefab do projeto) na tela de vitoria, que nao tinha, para tocar o som de vitoria
public static class SomVitoria
{
    public static void Gerar()
    {
        var cena = EditorSceneManager.OpenScene("Assets/Scenes/VictoryScene.unity", OpenSceneMode.Single);
        if (Object.FindFirstObjectByType<AudioController>() == null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Sounds/AudioController.prefab");
            PrefabUtility.InstantiatePrefab(prefab, cena);
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            Debug.Log("SOMV AudioController adicionado a VictoryScene");
        }
        else Debug.Log("SOMV ja existia");
        var ac = Object.FindFirstObjectByType<AudioController>();
        Debug.Log("SOMV efeitos[0]=" + (ac.efeitos != null && ac.efeitos.Length > 0 && ac.efeitos[0] != null ? ac.efeitos[0].name : "VAZIO") + " efeitoSource=" + (ac.efeitoSource != null));
    }
}
