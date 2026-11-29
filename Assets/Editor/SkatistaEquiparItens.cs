using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SkatistaEquiparItens
{
    const string ControllerPath = "Assets/Animations/SkatistaControler.controller";

    [MenuItem("Tools/Equipar Skatista (animator, garrafa e vape)")]
    public static void Equipar()
    {
        var player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Nenhum objeto com a tag Player na cena aberta.");
            return;
        }

        var animator = player.GetComponentInChildren<Animator>();
        if (animator == null || !animator.isHuman)
        {
            // o Skatista esta solto na raiz da cena: encaixa dentro do Player
            var skatista = GameObject.Find("Skatista");
            if (skatista == null)
            {
                Debug.LogError("Objeto 'Skatista' nao encontrado na cena.");
                return;
            }
            Undo.SetTransformParent(skatista.transform, player.transform, "Skatista no Player");
            skatista.transform.localPosition = new Vector3(0f, -1f, 0f); // pes na base da capsula
            skatista.transform.localRotation = Quaternion.identity;

            var capsula = player.GetComponent<MeshRenderer>();
            if (capsula != null) capsula.enabled = false;

            animator = skatista.GetComponentInChildren<Animator>();
            if (animator == null || !animator.isHuman)
            {
                Debug.LogError("O Skatista nao tem Animator humanoide.");
                return;
            }
        }

        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        Undo.RecordObject(animator, "Equipar Skatista");
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false; // o PlayerMovement move o transform

        Equipar(player, animator, "Garrafa", HumanBodyBones.RightHand);
        Equipar(player, animator, "vape", HumanBodyBones.LeftHand);

        EditorSceneManager.MarkSceneDirty(player.scene);
        Debug.Log("Skatista equipado. Ajuste posicao/rotacao dos itens na mao e salve a cena (Ctrl+S).");
    }

    static void Equipar(GameObject player, Animator animator, string nome, HumanBodyBones osso)
    {
        Transform item = null;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == nome && t.gameObject.scene == player.scene) { item = t; break; }

        var mao = animator.GetBoneTransform(osso);
        if (item == null || mao == null)
        {
            Debug.LogWarning("Nao encontrei '" + nome + "' ou o osso " + osso);
            return;
        }

        Undo.SetTransformParent(item, mao, "Equipar " + nome);
        item.localPosition = Vector3.zero;
        item.localRotation = Quaternion.identity;
    }
}
