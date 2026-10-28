using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// monta o Animator (Blend Tree 1D + Attack/Hurt/Dead) e liga a IA nos 3 tipos de zumbi
public static class ZumbiIA
{
    const string Modelo = "Assets/Prefab/zombie+3d+model/zombie+3d+model/Zombie01.fbx";
    const string Pasta = "Assets/Animations/Zumbi/";
    const string ControllerPath = "Assets/Animations/Zumbi.controller";
    static readonly string[] Prefabs =
    {
        "Assets/Prefab/Zumbi.prefab",
        "Assets/Prefab/Zumbi 1.prefab",
        "Assets/Prefab/Zumbi 2.prefab",
    };

    [MenuItem("Tools/Aplicar IA nos zumbis")]
    public static void Aplicar()
    {
        AssetDatabase.Refresh();
        bool temHurt = File.Exists(Pasta + "Hurt.fbx");
        bool temDead = File.Exists(Pasta + "Dead.fbx");

        if (temHurt) ConfigurarClip(Pasta + "Hurt.fbx", false);
        if (temDead) ConfigurarClip(Pasta + "Dead.fbx", false);

        var controller = CriarController(temHurt, temDead);

        foreach (var caminho in Prefabs)
        {
            var raiz = PrefabUtility.LoadPrefabContents(caminho);

            // a IA nova substitui os scripts antigos de perseguir/dano/animacao
            Remover<EnemyFollowPlayer>(raiz);
            Remover<EnemyDamage>(raiz);
            Remover<ZombieAnimacao>(raiz);

            var filho = raiz.transform.Find("Modelo");
            var animator = filho != null ? filho.GetComponent<Animator>() : null;
            if (animator != null)
            {
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Modelo))
                    if (o is Avatar av) animator.avatar = av;
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                animator.enabled = true;
            }
            else Debug.LogWarning("Sem Animator no Modelo de " + caminho);

            var animRaiz = raiz.GetComponent<Animator>();
            if (animRaiz != null) animRaiz.enabled = false;

            if (raiz.GetComponent<EnemyPerception>() == null) raiz.AddComponent<EnemyPerception>();
            var brain = raiz.GetComponent<EnemyBrain>();
            if (brain == null) brain = raiz.AddComponent<EnemyBrain>();
            brain.proceduralDeath = !temDead;

            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
            Debug.Log("IA aplicada: " + caminho);
        }
        AssetDatabase.SaveAssets();
    }

    static AnimatorController CriarController(bool temHurt, bool temDead)
    {
        AssetDatabase.DeleteAsset(ControllerPath);
        var c = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        c.AddParameter("Speed", AnimatorControllerParameterType.Float);
        c.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Dead", AnimatorControllerParameterType.Bool);

        var sm = c.layers[0].stateMachine;

        // Blend Tree 1D: parado -> andando conforme a velocidade do NavMeshAgent
        var locomotion = c.CreateBlendTreeInController("Locomotion", out BlendTree tree);
        tree.blendType = BlendTreeType.Simple1D;
        tree.blendParameter = "Speed";
        tree.useAutomaticThresholds = false;
        tree.AddChild(Clip(Pasta + "Idle.fbx"), 0f);
        tree.AddChild(Clip(Pasta + "Walk.fbx"), 1.5f);
        sm.defaultState = locomotion;

        var attack = sm.AddState("Attack");
        attack.motion = Clip(Pasta + "Attack.fbx");
        var anyAttack = sm.AddAnyStateTransition(attack);
        anyAttack.hasExitTime = false; anyAttack.duration = 0.1f; anyAttack.canTransitionToSelf = false;
        anyAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        var backAttack = attack.AddTransition(locomotion);
        backAttack.hasExitTime = true; backAttack.exitTime = 0.9f; backAttack.duration = 0.1f;

        if (temHurt)
        {
            var hurt = sm.AddState("Hurt");
            hurt.motion = Clip(Pasta + "Hurt.fbx");
            var anyHurt = sm.AddAnyStateTransition(hurt);
            anyHurt.hasExitTime = false; anyHurt.duration = 0.05f; anyHurt.canTransitionToSelf = false;
            anyHurt.AddCondition(AnimatorConditionMode.If, 0, "Hurt");
            var backHurt = hurt.AddTransition(locomotion);
            backHurt.hasExitTime = true; backHurt.exitTime = 0.9f; backHurt.duration = 0.1f;
        }

        if (temDead)
        {
            var dead = sm.AddState("Dead");
            dead.motion = Clip(Pasta + "Dead.fbx");
            var anyDead = sm.AddAnyStateTransition(dead);
            anyDead.hasExitTime = false; anyDead.duration = 0.1f; anyDead.canTransitionToSelf = false;
            anyDead.AddCondition(AnimatorConditionMode.If, 0, "Dead");
        }

        EditorUtility.SetDirty(c);
        AssetDatabase.SaveAssets();
        return c;
    }

    static void ConfigurarClip(string caminho, bool loop)
    {
        var importer = AssetImporter.GetAtPath(caminho) as ModelImporter;
        if (importer == null) return;
        importer.animationType = ModelImporterAnimationType.Human;
        var clips = importer.defaultClipAnimations;
        foreach (var c in clips) c.loopTime = loop;
        importer.clipAnimations = clips;
        importer.SaveAndReimport();
    }

    static void Remover<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        if (c != null) Object.DestroyImmediate(c);
    }

    static AnimationClip Clip(string caminho)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(caminho))
            if (o is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
        return null;
    }
}
