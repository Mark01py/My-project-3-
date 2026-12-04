using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Estados de dano (zumbis e Skatista) e morte (Skatista) no Animator, com clipes de animacao criados no projeto
// (curvas de rotacao do corpo). Sao clipes simples, no lugar de capturas de movimento do Mixamo.
public static class ClipesDanoMorte
{
    const string Pasta = "Assets/Animations/";

    public static void Aplicar()
    {
        var danoZ = Clipe("Zumbi_Dano", 0.3f, new[] { (0f, 0f), (0.1f, -16f), (0.3f, 0f) }, "localEulerAnglesRaw.x");
        var danoS = Clipe("Skatista_Dano", 0.3f, new[] { (0f, 0f), (0.1f, -14f), (0.3f, 0f) }, "localEulerAnglesRaw.x");
        var morteS = Clipe("Skatista_Morte", 0.9f, new[] { (0f, 0f), (0.6f, -88f), (0.9f, -88f) }, "localEulerAnglesRaw.x");

        // zumbi: estado Hurt (trigger) na base
        var cz = AssetDatabase.LoadAssetAtPath<AnimatorController>(Pasta + "Zumbi.controller");
        AdicionarTrigger(cz, "Hurt");
        var smz = cz.layers[0].stateMachine;
        AnimatorState locoZ = null; foreach (var s in smz.states) if (s.state.name == "Locomotion") locoZ = s.state;
        EstadoDe(smz, "Hurt", danoZ, "Hurt", locoZ);
        EditorUtility.SetDirty(cz);

        // Skatista: Hurt e Dead na base layer
        var cs = AssetDatabase.LoadAssetAtPath<AnimatorController>(Pasta + "SkatistaControler.controller");
        AdicionarTrigger(cs, "Hurt");
        AdicionarTrigger(cs, "Die");
        AdicionarTrigger(cs, "Revive");
        var sms = cs.layers[0].stateMachine;
        AnimatorState locoS = null; foreach (var s in sms.states) if (s.state.name == "Locomotion") locoS = s.state;
        EstadoDe(sms, "Hurt", danoS, "Hurt", locoS);
        var dead = sms.AddState("Dead");
        dead.motion = morteS;
        var anyD = sms.AddAnyStateTransition(dead);
        anyD.hasExitTime = false; anyD.duration = 0.1f; anyD.canTransitionToSelf = false;
        anyD.AddCondition(AnimatorConditionMode.If, 0, "Die");
        var volta = dead.AddTransition(locoS);
        volta.hasExitTime = false; volta.duration = 0.15f;
        volta.AddCondition(AnimatorConditionMode.If, 0, "Revive");
        EditorUtility.SetDirty(cs);

        AssetDatabase.SaveAssets();
        Debug.Log("CLP estados de dano e morte criados");
    }

    static AnimationClip Clipe(string nome, float duracao, (float t, float v)[] pontos, string propriedade)
    {
        string caminho = Pasta + nome + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(caminho);
        if (clip == null) { clip = new AnimationClip { name = nome }; AssetDatabase.CreateAsset(clip, caminho); }
        var keys = new Keyframe[pontos.Length];
        for (int i = 0; i < pontos.Length; i++) keys[i] = new Keyframe(pontos[i].t, pontos[i].v);
        var curva = new AnimationCurve(keys);
        for (int i = 0; i < keys.Length; i++) curva.SmoothTangents(i, 0f);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), propriedade), curva);
        clip.legacy = false;
        EditorUtility.SetDirty(clip);
        return clip;
    }

    static void AdicionarTrigger(AnimatorController c, string nome)
    {
        foreach (var p in c.parameters) if (p.name == nome) return;
        c.AddParameter(nome, AnimatorControllerParameterType.Trigger);
    }

    static void EstadoDe(AnimatorStateMachine sm, string nome, AnimationClip clip, string trigger, AnimatorState volta)
    {
        foreach (var s in sm.states) if (s.state.name == nome) return;
        var st = sm.AddState(nome);
        st.motion = clip;
        var any = sm.AddAnyStateTransition(st);
        any.hasExitTime = false; any.duration = 0.03f; any.canTransitionToSelf = false;
        any.AddCondition(AnimatorConditionMode.If, 0, trigger);
        var back = st.AddTransition(volta);
        back.hasExitTime = true; back.exitTime = 0.9f; back.duration = 0.08f;
    }
}
