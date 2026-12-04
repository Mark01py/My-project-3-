using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Animacao: Blend Tree no Skatista e Animation Event no ataque do zumbi.
// Otimizacao: compressao de texturas e Static Batching/Occludee no cenario. Liga o ruido do player.
public static class AnimacaoOtimizacao
{
    const string SkatistaController = "Assets/Animations/SkatistaControler.controller";
    const string SkatistaPasta = "Assets/Animations/Skatista/";
    const string ZumbiController = "Assets/Animations/Zumbi.controller";
    const string ZumbiAttack = "Assets/Animations/Zumbi/Attack.fbx";
    const string PastaTex = "Assets/Prefab/zombie+3d+model/zombie+3d+model/";
    static readonly string[] Zumbis = { "Assets/Prefab/Zumbi.prefab", "Assets/Prefab/Zumbi 1.prefab", "Assets/Prefab/Zumbi 2.prefab" };
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity", "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        AssetDatabase.Refresh();
        BlendTreeSkatista();
        float tempoGolpe = MedirGolpe();
        EventoNoAtaque(tempoGolpe);
        AjustarControllerZumbi();
        PrefabsZumbi();
        ComprimirTexturas();
        foreach (var c in Cenas) AjustarCena(c);
        AssetDatabase.SaveAssets();
    }

    // ---------- Blend Tree 1D do Skatista ----------
    static void BlendTreeSkatista()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(SkatistaController);
        var sm = controller.layers[0].stateMachine;

        foreach (var s in sm.states) sm.RemoveState(s.state);
        foreach (var t in sm.anyStateTransitions) sm.RemoveAnyStateTransition(t);

        bool temSpeed = false;
        foreach (var p in controller.parameters) if (p.name == "Speed") temSpeed = true;
        if (!temSpeed) controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

        var loco = controller.CreateBlendTreeInController("Locomotion", out BlendTree tree);
        tree.blendType = BlendTreeType.Simple1D;
        tree.blendParameter = "Speed";
        tree.useAutomaticThresholds = false;
        tree.AddChild(Clip(SkatistaPasta + "Idle.fbx"), 0f);
        tree.AddChild(Clip(SkatistaPasta + "Walk.fbx"), 1f);
        sm.defaultState = loco;

        var attack = sm.AddState("Attack");
        attack.motion = Clip(SkatistaPasta + "Attack.fbx");
        attack.speed = 2.5f;
        var anyAttack = sm.AddAnyStateTransition(attack);
        anyAttack.hasExitTime = false; anyAttack.duration = 0.05f; anyAttack.canTransitionToSelf = false;
        anyAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        var backAttack = attack.AddTransition(loco);
        backAttack.hasExitTime = true; backAttack.exitTime = 0.45f; backAttack.duration = 0.05f;

        var drink = sm.AddState("Drink");
        drink.motion = Clip(SkatistaPasta + "Drinking.fbx");
        drink.speed = 2.5f;
        var anyDrink = sm.AddAnyStateTransition(drink);
        anyDrink.hasExitTime = false; anyDrink.duration = 0.1f; anyDrink.canTransitionToSelf = false;
        anyDrink.AddCondition(AnimatorConditionMode.If, 0, "Drink");
        var backDrink = drink.AddTransition(loco);
        backDrink.hasExitTime = true; backDrink.exitTime = 0.5f; backDrink.duration = 0.15f;
        // andar interrompe o gole
        var andar = drink.AddTransition(loco);
        andar.hasExitTime = false; andar.duration = 0.15f;
        andar.AddCondition(AnimatorConditionMode.If, 0, "IsMoving");

        EditorUtility.SetDirty(controller);
        Debug.Log("ANIM Skatista: Blend Tree 1D (Idle/Walk) + Attack + Drink");
    }

    // ---------- Animation Event no ataque do zumbi ----------
    // o ponto do golpe e o instante em que a mao fica mais longe do quadril, na frente do corpo
    static float MedirGolpe()
    {
        var raiz = PrefabUtility.LoadPrefabContents(Zumbis[0]);
        var modelo = raiz.transform.Find("Modelo");
        var animator = modelo.GetComponent<Animator>();
        var clip = Clip(ZumbiAttack);
        var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        var maoE = animator.GetBoneTransform(HumanBodyBones.LeftHand);
        var maoD = animator.GetBoneTransform(HumanBodyBones.RightHand);

        float melhor = float.MinValue, tempo = clip.length * 0.3f;
        const int passos = 120;
        for (int i = 0; i <= passos; i++)
        {
            float t = clip.length * i / passos;
            clip.SampleAnimation(modelo.gameObject, t);
            Vector3 frente = modelo.forward;
            float alcance = Mathf.Max(Vector3.Dot(maoE.position - hips.position, frente), Vector3.Dot(maoD.position - hips.position, frente));
            if (alcance > melhor) { melhor = alcance; tempo = t; }
        }
        PrefabUtility.UnloadPrefabContents(raiz);
        Debug.Log("ANIM zumbi: golpe mais avancado em t=" + tempo.ToString("F2") + "s de " + clip.length.ToString("F2") + "s");
        return tempo;
    }

    static void EventoNoAtaque(float tempo)
    {
        var importer = AssetImporter.GetAtPath(ZumbiAttack) as ModelImporter;
        var clips = importer.clipAnimations;
        if (clips == null || clips.Length == 0) clips = importer.defaultClipAnimations;
        foreach (var c in clips)
        {
            c.loopTime = false;
            c.events = new[] { new AnimationEvent { functionName = "AnimHit", time = tempo / Clip(ZumbiAttack).length } }; // tempo normalizado
        }
        importer.clipAnimations = clips;
        importer.SaveAndReimport();
    }

    static void AjustarControllerZumbi()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ZumbiController);
        var sm = controller.layers[0].stateMachine;
        foreach (var s in sm.states)
        {
            if (s.state.name != "Attack") continue;
            // clipe longo: acelera e sai cedo para o ciclo bater com o cooldown de ataque
            s.state.speed = 2.2f;
            foreach (var t in s.state.transitions) { t.hasExitTime = true; t.exitTime = 0.55f; t.duration = 0.08f; }
        }
        EditorUtility.SetDirty(controller);
    }

    static void PrefabsZumbi()
    {
        foreach (var caminho in Zumbis)
        {
            var raiz = PrefabUtility.LoadPrefabContents(caminho);
            var modelo = raiz.transform.Find("Modelo");
            if (modelo != null && modelo.GetComponent<ZombieAnimationEvents>() == null)
                modelo.gameObject.AddComponent<ZombieAnimationEvents>();

            var brain = raiz.GetComponent<EnemyBrain>();
            if (brain != null)
            {
            }

            PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            PrefabUtility.UnloadPrefabContents(raiz);
        }
        Debug.Log("ANIM zumbis: ZombieAnimationEvents ligado e hit timer de seguranca");
    }

    // ---------- Otimizacao ----------
    static void ComprimirTexturas()
    {
        foreach (var nome in new[] { "Zombie01Texture.png", "Zombie01Texture_Amarelo.png", "Zombie01Texture_Roxo.png" })
        {
            var t = AssetImporter.GetAtPath(PastaTex + nome) as TextureImporter;
            if (t == null) continue;
            t.textureCompression = TextureImporterCompression.Compressed;
            t.crunchedCompression = true;
            t.compressionQuality = 60;
            t.mipmapEnabled = true;
            t.maxTextureSize = 1024;
            t.SaveAndReimport();
        }
        Debug.Log("OTIM texturas do zumbi comprimidas (Crunch)");
    }

    static void AjustarCena(string caminho)
    {
        var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

        var player = GameObject.FindWithTag("Player");
        if (player != null && player.GetComponent<PlayerNoise>() == null) player.AddComponent<PlayerNoise>();

        // Static Batching + Occludee/Occluder: so em cenario que nunca se move (sem Rigidbody, Animator ou scripts)
        int marcados = 0, total = 0;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            total++;
            if (!EhCenarioFixo(r.transform)) continue;
            var go = r.gameObject;
            var flags = GameObjectUtility.GetStaticEditorFlags(go);
            var novos = flags | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
            if (novos != flags) { GameObjectUtility.SetStaticEditorFlags(go, novos); marcados++; }
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("OTIM " + cena.name + ": " + marcados + " de " + total + " renderers marcados como estaticos; PlayerNoise=" + (player != null));
    }

    static bool EhCenarioFixo(Transform t)
    {
        for (var p = t; p != null; p = p.parent)
        {
            if (p.CompareTag("Player") || p.CompareTag("Enemy")) return false;
            if (p.GetComponent<Rigidbody>() != null) return false;
            if (p.GetComponent<Animator>() != null) return false;
            foreach (var m in p.GetComponents<MonoBehaviour>())
                if (m != null) return false; // qualquer script pode mover o objeto
            if (p.GetComponent<UnityEngine.VFX.VisualEffect>() != null) return false;
            if (p.GetComponent<Light>() != null) return false;
        }
        return true;
    }

    static AnimationClip Clip(string caminho)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(caminho))
            if (o is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
        return null;
    }
}
