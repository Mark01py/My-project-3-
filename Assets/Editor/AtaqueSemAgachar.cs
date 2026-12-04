using UnityEditor; using UnityEditor.Animations; using UnityEngine;

// O clipe de ataque do Mixamo abaixa o quadril (RootT.y 0,82..0,94) e, como a camada UpperBody inclui o Body,
// o personagem inteiro "afundava e subia" a cada golpe. Cria uma copia do clipe com a altura do quadril fixa
// (a mesma da pose parada, ~0,975) mantendo o balanco dos bracos/tronco e o Animation Event do golpe.
public static class AtaqueSemAgachar
{
    const string Controller = "Assets/Animations/SkatistaControler.controller";
    const string Saida = "Assets/Animations/Skatista/Skatista_Ataque.anim";

    public static void Gerar()
    {
        var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller);
        AnimatorState estado = null;
        foreach (var l in ac.layers) if (l.name == "UpperBody") foreach (var s in l.stateMachine.states) if (s.state.name == "Attack") estado = s.state;
        if (estado == null) { Debug.LogError("ATQ estado Attack nao encontrado"); return; }

        var original = estado.motion as AnimationClip;
        if (original == null || original.name == "Skatista_Ataque") { Debug.Log("ATQ ja convertido"); return; }

        var copia = Object.Instantiate(original);
        copia.name = "Skatista_Ataque";
        float alvo = 0.975f;
        foreach (var b in AnimationUtility.GetCurveBindings(copia))
            if (b.propertyName == "RootT.y")
            {
                var curva = new AnimationCurve(new Keyframe(0f, alvo), new Keyframe(copia.length, alvo));
                AnimationUtility.SetEditorCurve(copia, b, curva);
            }
        copia.events = new[] { new AnimationEvent { functionName = "AttackHit", time = 0.467f * original.length } };
        AssetDatabase.DeleteAsset(Saida);
        AssetDatabase.CreateAsset(copia, Saida);
        estado.motion = copia;
        EditorUtility.SetDirty(ac);
        AssetDatabase.SaveAssets();
        Debug.Log("ATQ clipe criado: " + Saida + " len=" + copia.length + " humano=" + copia.humanMotion);
    }
}
