using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Animator organizado: Blend Tree 2D (Skatista: MoveX/MoveY; zumbis: Speed x Alert), Layer "UpperBody" com Avatar Mask
// para atacar/beber sem parar as pernas, e Animation Event no golpe do Skatista.
public static class AnimacaoEntrega
{
    const string PastaSk = "Assets/Animations/Skatista/";
    const string ControllerSk = "Assets/Animations/SkatistaControler.controller";
    const string ControllerZ = "Assets/Animations/Zumbi.controller";
    const string PastaZ = "Assets/Animations/Zumbi/";
    static readonly string[] Cenas =
    {
        "Assets/Scenes/Scene 1.unity", "Assets/Scenes/Scene 2.unity",
        "Assets/Scenes/Scene 3.unity", "Assets/Scenes/Scenes Test.unity",
    };

    public static void Aplicar()
    {
        AssetDatabase.Refresh();
        var mascara = CriarMascara();
        ControllerSkatista(mascara);
        float golpe = MedirGolpeSkatista();
        EventoGolpe(golpe);
        ControllerZumbi();
        foreach (var c in Cenas) EventosNaCena(c);
        AssetDatabase.SaveAssets();
    }

    // ---------- Avatar Mask: so a parte de cima do corpo ----------
    static AvatarMask CriarMascara()
    {
        string caminho = PastaSk + "MascaraCorpoSuperior.mask";
        var m = AssetDatabase.LoadAssetAtPath<AvatarMask>(caminho);
        if (m == null) { m = new AvatarMask(); AssetDatabase.CreateAsset(m, caminho); }

        foreach (AvatarMaskBodyPart p in System.Enum.GetValues(typeof(AvatarMaskBodyPart)))
        {
            if (p == AvatarMaskBodyPart.LastBodyPart) continue;
            bool superior = p == AvatarMaskBodyPart.Body || p == AvatarMaskBodyPart.Head
                || p == AvatarMaskBodyPart.LeftArm || p == AvatarMaskBodyPart.RightArm
                || p == AvatarMaskBodyPart.LeftFingers || p == AvatarMaskBodyPart.RightFingers
                || p == AvatarMaskBodyPart.LeftHandIK || p == AvatarMaskBodyPart.RightHandIK;
            m.SetHumanoidBodyPartActive(p, superior);
        }
        EditorUtility.SetDirty(m);
        Debug.Log("ANIM mascara criada: " + caminho);
        return m;
    }

    // ---------- Skatista ----------
    static void ControllerSkatista(AvatarMask mascara)
    {
        var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerSk);

        // limpa a base e as camadas extras (o asset e o GUID continuam os mesmos)
        for (int i = c.layers.Length - 1; i >= 1; i--) c.RemoveLayer(i);
        var sm = c.layers[0].stateMachine;
        foreach (var s in sm.states) sm.RemoveState(s.state);
        foreach (var t in sm.anyStateTransitions) sm.RemoveAnyStateTransition(t);
        for (int i = c.parameters.Length - 1; i >= 0; i--) c.RemoveParameter(c.parameters[i]);

        c.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
        c.AddParameter("Speed", AnimatorControllerParameterType.Float);
        c.AddParameter("MoveX", AnimatorControllerParameterType.Float);
        c.AddParameter("MoveY", AnimatorControllerParameterType.Float);
        c.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Drink", AnimatorControllerParameterType.Trigger);

        // Base Layer: locomocao em Blend Tree 2D (velocidade relativa ao corpo)
        var idle = Clip(PastaSk + "Idle.fbx");
        var walk = Clip(PastaSk + "Walk.fbx");
        var loco = c.CreateBlendTreeInController("Locomotion", out BlendTree tree);
        tree.blendType = BlendTreeType.FreeformCartesian2D;
        tree.blendParameter = "MoveX";
        tree.blendParameterY = "MoveY";
        tree.useAutomaticThresholds = false;
        tree.AddChild(idle, new Vector2(0f, 0f));
        tree.AddChild(walk, new Vector2(0f, 1f));    // frente
        tree.AddChild(walk, new Vector2(0f, -1f));   // tras: o mesmo clipe tocado ao contrario
        tree.AddChild(walk, new Vector2(1f, 0f));    // lados: mesmo clipe (nao ha clipes de strafe)
        tree.AddChild(walk, new Vector2(-1f, 0f));
        var filhos = tree.children;
        filhos[2].timeScale = -1f;
        tree.children = filhos;
        sm.defaultState = loco;

        // Layer "UpperBody": Override + Avatar Mask (so tronco, cabeca e bracos); estado vazio deixa passar a locomocao
        c.AddLayer("UpperBody");
        var camadas = c.layers;
        camadas[1].defaultWeight = 1f;
        camadas[1].blendingMode = AnimatorLayerBlendingMode.Override;
        camadas[1].avatarMask = mascara;
        c.layers = camadas;

        var up = c.layers[1].stateMachine;
        var vazio = up.AddState("Empty");
        up.defaultState = vazio;

        var attack = up.AddState("Attack");
        attack.motion = Clip(PastaSk + "Attack.fbx");
        attack.speed = 2.5f;
        var drink = up.AddState("Drink");
        drink.motion = Clip(PastaSk + "Drinking.fbx");
        drink.speed = 2.5f;

        var anyA = up.AddAnyStateTransition(attack);
        anyA.hasExitTime = false; anyA.duration = 0.05f; anyA.canTransitionToSelf = false;
        anyA.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        var backA = attack.AddTransition(vazio);
        backA.hasExitTime = true; backA.exitTime = 0.45f; backA.duration = 0.05f;

        var anyD = up.AddAnyStateTransition(drink);
        anyD.hasExitTime = false; anyD.duration = 0.1f; anyD.canTransitionToSelf = false;
        anyD.AddCondition(AnimatorConditionMode.If, 0, "Drink");
        var backD = drink.AddTransition(vazio);
        backD.hasExitTime = true; backD.exitTime = 0.5f; backD.duration = 0.15f;

        EditorUtility.SetDirty(c);
        Debug.Log("ANIM Skatista: Base Layer (Blend Tree 2D) + UpperBody (mascara, Attack/Drink); camadas=" + c.layers.Length);
    }

    // instante do golpe: mao mais avancada em relacao ao quadril
    static float MedirGolpeSkatista()
    {
        var fbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Skatista+Generico/Skatista+Generico/Skatista.fbx");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
        var anim = go.GetComponent<Animator>();
        var clip = Clip(PastaSk + "Attack.fbx");
        var hips = anim.GetBoneTransform(HumanBodyBones.Hips);
        var maoD = anim.GetBoneTransform(HumanBodyBones.RightHand);
        var maoE = anim.GetBoneTransform(HumanBodyBones.LeftHand);

        float melhor = float.MinValue, tempo = clip.length * 0.3f;
        for (int i = 0; i <= 120; i++)
        {
            float t = clip.length * i / 120f;
            clip.SampleAnimation(go, t);
            float a = Mathf.Max(Vector3.Dot(maoD.position - hips.position, go.transform.forward), Vector3.Dot(maoE.position - hips.position, go.transform.forward));
            if (a > melhor) { melhor = a; tempo = t; }
        }
        Object.DestroyImmediate(go);
        Debug.Log("ANIM Skatista: golpe mais avancado em t=" + tempo.ToString("F2") + "s de " + clip.length.ToString("F2") + "s");
        return tempo;
    }

    static void EventoGolpe(float tempo)
    {
        var imp = AssetImporter.GetAtPath(PastaSk + "Attack.fbx") as ModelImporter;
        var clips = imp.clipAnimations;
        if (clips == null || clips.Length == 0) clips = imp.defaultClipAnimations;
        foreach (var c in clips)
        {
            c.loopTime = false;
            // em clipes importados do FBX o tempo do evento e NORMALIZADO (0 a 1), nao em segundos
            c.events = new[] { new AnimationEvent { functionName = "AttackHit", time = tempo / Clip(PastaSk + "Attack.fbx").length } };
        }
        imp.clipAnimations = clips;
        imp.SaveAndReimport();
    }

    static void EventosNaCena(string caminho)
    {
        var cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
        var player = GameObject.FindWithTag("Player");
        int n = 0;
        foreach (var a in player.GetComponentsInChildren<Animator>(true))
        {
            if (!a.isHuman) continue;
            if (a.GetComponent<SkatistaAnimationEvents>() == null) a.gameObject.AddComponent<SkatistaAnimationEvents>();
            n++;
        }
        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("ANIM " + cena.name + ": SkatistaAnimationEvents em " + n + " animator(es)");
    }

    // ---------- Zumbis ----------
    static void ControllerZumbi()
    {
        var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerZ);
        var sm = c.layers[0].stateMachine;
        foreach (var s in sm.states) sm.RemoveState(s.state);
        foreach (var t in sm.anyStateTransitions) sm.RemoveAnyStateTransition(t);
        for (int i = c.parameters.Length - 1; i >= 0; i--) c.RemoveParameter(c.parameters[i]);

        c.AddParameter("Speed", AnimatorControllerParameterType.Float);
        c.AddParameter("Alert", AnimatorControllerParameterType.Float);
        c.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Dead", AnimatorControllerParameterType.Bool);

        // Blend Tree 2D: eixo X = velocidade do agente, eixo Y = alerta (0 calmo, 1 perseguindo);
        // o mesmo clipe de andar toca mais rapido conforme a velocidade e o alerta
        var idle = Clip(PastaZ + "Idle.fbx");
        var walk = Clip(PastaZ + "Walk.fbx");
        var loco = c.CreateBlendTreeInController("Locomotion", out BlendTree tree);
        tree.blendType = BlendTreeType.FreeformCartesian2D;
        tree.blendParameter = "Speed";
        tree.blendParameterY = "Alert";
        tree.useAutomaticThresholds = false;
        tree.AddChild(idle, new Vector2(0f, 0f));
        tree.AddChild(walk, new Vector2(1.5f, 0f));   // patrulha
        tree.AddChild(walk, new Vector2(3.5f, 1f));   // perseguicao normal
        tree.AddChild(walk, new Vector2(6f, 1f));     // perseguicao rapida
        var f = tree.children;
        f[1].timeScale = 0.8f; f[2].timeScale = 1.5f; f[3].timeScale = 2.4f;
        tree.children = f;
        sm.defaultState = loco;

        var attack = sm.AddState("Attack");
        attack.motion = Clip(PastaZ + "Attack.fbx");
        attack.speed = 2.2f;
        var any = sm.AddAnyStateTransition(attack);
        any.hasExitTime = false; any.duration = 0.08f; any.canTransitionToSelf = false;
        any.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        var back = attack.AddTransition(loco);
        back.hasExitTime = true; back.exitTime = 0.55f; back.duration = 0.08f;

        EditorUtility.SetDirty(c);
        Debug.Log("ANIM Zumbi: Blend Tree 2D (Speed x Alert) + Attack");
    }

    static AnimationClip Clip(string caminho)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(caminho))
            if (o is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
        return null;
    }
}

// reaplica so os Animation Events (tempo normalizado) nos clipes de ataque do Skatista e do zumbi
public static class CorrigirEventosAnimacao
{
    public static void Aplicar()
    {
        AssetDatabase.Refresh();
        // Skatista: mao mais avancada em 1.00 s de 2.13 s; zumbi: 0.89 s de 3.83 s (medidos amostrando o clipe)
        Definir("Assets/Animations/Skatista/Attack.fbx", "AttackHit", 0.467f);
        Definir("Assets/Animations/Zumbi/Attack.fbx", "AnimHit", 0.2335f);
    }

    static void Definir(string caminho, string funcao, float normalizado)
    {
        var imp = AssetImporter.GetAtPath(caminho) as ModelImporter;
        var clips = imp.clipAnimations;
        if (clips == null || clips.Length == 0) clips = imp.defaultClipAnimations;
        foreach (var c in clips)
        {
            c.loopTime = false;
            c.events = new[] { new AnimationEvent { functionName = funcao, time = normalizado } };
        }
        imp.clipAnimations = clips;
        imp.SaveAndReimport();
        Debug.Log("EVT " + caminho + ": " + funcao + " em " + normalizado + " (normalizado)");
    }
}
