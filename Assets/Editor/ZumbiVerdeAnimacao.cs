using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class ZumbiVerdeAnimacao
{
    const string Modelo = "Assets/Prefab/zombie+3d+model/zombie+3d+model/Zombie01.fbx";
    const string Pasta = "Assets/Animations/Zumbi/";
    const string ControllerPath = "Assets/Animations/ZumbiVerde.controller";
    const string PrefabPath = "Assets/Prefab/Zumbi.prefab";

    [MenuItem("Tools/Animar zumbi verde")]
    public static void Aplicar()
    {
        AssetDatabase.Refresh();
        Humanoide(Modelo, null);
        Humanoide(Pasta + "Idle.fbx", true);
        Humanoide(Pasta + "Walk.fbx", true);
        Humanoide(Pasta + "Attack.fbx", false);

        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        if (controller.parameters.Length == 0)
        {
            controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);

            var sm = controller.layers[0].stateMachine;
            var idle = sm.AddState("Idle");
            var walk = sm.AddState("Walk");
            var attack = sm.AddState("Attack");
            idle.motion = Clip(Pasta + "Idle.fbx");
            walk.motion = Clip(Pasta + "Walk.fbx");
            attack.motion = Clip(Pasta + "Attack.fbx");
            sm.defaultState = idle;

            var t1 = idle.AddTransition(walk);
            t1.hasExitTime = false; t1.duration = 0.15f;
            t1.AddCondition(AnimatorConditionMode.If, 0, "IsMoving");
            var t2 = walk.AddTransition(idle);
            t2.hasExitTime = false; t2.duration = 0.15f;
            t2.AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");

            var ta = sm.AddAnyStateTransition(attack);
            ta.hasExitTime = false; ta.duration = 0.1f; ta.canTransitionToSelf = false;
            ta.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            var volta = attack.AddTransition(idle);
            volta.hasExitTime = true; volta.exitTime = 0.9f; volta.duration = 0.1f;
        }
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        var raiz = PrefabUtility.LoadPrefabContents(PrefabPath);
        var filho = raiz.transform.Find("Modelo");
        var animator = filho != null ? filho.GetComponent<Animator>() : null;
        if (animator == null)
        {
            Debug.LogError("Modelo com Animator nao encontrado no prefab " + PrefabPath);
            PrefabUtility.UnloadPrefabContents(raiz);
            return;
        }
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Modelo))
            if (o is Avatar av) animator.avatar = av;
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.enabled = true;
        if (raiz.GetComponent<ZombieAnimacao>() == null) raiz.AddComponent<ZombieAnimacao>();
        var animRaiz = raiz.GetComponent<Animator>();
        if (animRaiz != null) animRaiz.enabled = false;

        PrefabUtility.SaveAsPrefabAsset(raiz, PrefabPath);
        PrefabUtility.UnloadPrefabContents(raiz);
        Debug.Log("Zumbi verde animado (Idle/Walk/Attack).");
    }

    static void Humanoide(string caminho, bool? loop)
    {
        var importer = AssetImporter.GetAtPath(caminho) as ModelImporter;
        if (importer == null) { Debug.LogWarning("Sem importer: " + caminho); return; }
        importer.animationType = ModelImporterAnimationType.Human;
        if (loop.HasValue)
        {
            var clips = importer.defaultClipAnimations;
            foreach (var c in clips) c.loopTime = loop.Value;
            importer.clipAnimations = clips;
        }
        importer.SaveAndReimport();
    }

    static AnimationClip Clip(string caminho)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(caminho))
            if (o is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
        return null;
    }
}
