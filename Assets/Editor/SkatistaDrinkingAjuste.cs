using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// o clipe de beber dura ~9s: acelera, corta o final e deixa o personagem sair dele ao andar
public static class SkatistaDrinkingAjuste
{
    public static void Aplicar()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/SkatistaControler.controller");
        var sm = controller.layers[0].stateMachine;
        AnimatorState drink = null, walk = null;
        foreach (var s in sm.states)
        {
            if (s.state.name == "Drink") drink = s.state;
            if (s.state.name == "Walk") walk = s.state;
        }
        drink.speed = 2.5f;
        foreach (var t in drink.transitions) { t.exitTime = 0.5f; t.duration = 0.15f; }

        var andar = drink.AddTransition(walk);
        andar.hasExitTime = false;
        andar.duration = 0.15f;
        andar.AddCondition(AnimatorConditionMode.If, 0, "IsMoving");

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("DRINK ajustado");
    }
}
