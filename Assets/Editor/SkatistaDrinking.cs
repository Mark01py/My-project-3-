using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// adiciona o estado Drink (animacao de beber) ao controller do Skatista
public static class SkatistaDrinking
{
    const string Clipe = "Assets/Animations/Skatista/Drinking.fbx";
    const string ControllerPath = "Assets/Animations/SkatistaControler.controller";

    public static void Aplicar()
    {
        AssetDatabase.Refresh();
        var importer = AssetImporter.GetAtPath(Clipe) as ModelImporter;
        importer.animationType = ModelImporterAnimationType.Human;
        var clips = importer.defaultClipAnimations;
        foreach (var c in clips) c.loopTime = false;
        importer.clipAnimations = clips;
        importer.SaveAndReimport();

        AnimationClip clip = null;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Clipe))
            if (o is AnimationClip c && !c.name.StartsWith("__preview__")) clip = c;
        Debug.Log("DRINK clipe " + clip.name + " dur=" + clip.length + " humano=" + clip.isHumanMotion);

        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        bool temParametro = false;
        foreach (var p in controller.parameters) if (p.name == "Drink") temParametro = true;
        if (!temParametro) controller.AddParameter("Drink", AnimatorControllerParameterType.Trigger);

        var sm = controller.layers[0].stateMachine;
        AnimatorState idle = null;
        foreach (var s in sm.states)
        {
            if (s.state.name == "Drink") { Debug.Log("DRINK ja existe"); return; }
            if (s.state.name == "Idle") idle = s.state;
        }

        var drink = sm.AddState("Drink");
        drink.motion = clip;
        // mais rapido que o original para o personagem nao ficar parado tempo demais
        drink.speed = 1.5f;

        var entrada = sm.AddAnyStateTransition(drink);
        entrada.hasExitTime = false;
        entrada.duration = 0.1f;
        entrada.canTransitionToSelf = false;
        entrada.AddCondition(AnimatorConditionMode.If, 0, "Drink");

        var saida = drink.AddTransition(idle);
        saida.hasExitTime = true;
        saida.exitTime = 0.85f;
        saida.duration = 0.15f;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("DRINK estado criado");
    }
}
