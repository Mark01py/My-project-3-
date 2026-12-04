using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// a saida do ataque do Skatista precisa ficar depois do Animation Event (instante do golpe)
public static class AjusteSaidaAtaque
{
    public static void Aplicar()
    {
        var c = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/SkatistaControler.controller");
        foreach (var camada in c.layers)
            foreach (var s in camada.stateMachine.states)
                if (s.state.name == "Attack")
                    foreach (var t in s.state.transitions) { t.exitTime = 0.62f; Debug.Log("AJ saida do Attack em 62% do clipe"); }
        EditorUtility.SetDirty(c);
        AssetDatabase.SaveAssets();
    }
}
