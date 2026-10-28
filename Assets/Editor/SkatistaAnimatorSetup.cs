using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class SkatistaAnimatorSetup
{
    const string Pasta = "Assets/Animations/Skatista/";
    const string ControllerPath = "Assets/Animations/SkatistaControler.controller";

    [MenuItem("Tools/Configurar Animator do Skatista")]
    public static void Configurar()
    {
        ConfigurarImportacao(Pasta + "Idle.fbx", true);
        ConfigurarImportacao(Pasta + "Walk.fbx", true);
        ConfigurarImportacao(Pasta + "Attack.fbx", false);

        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            Debug.LogError("SkatistaControler.controller nao encontrado em " + ControllerPath);
            return;
        }

        if (controller.parameters.Length == 0)
        {
            controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        }

        var estados = controller.layers[0].stateMachine;
        if (estados.states.Length == 0)
        {
            var idle = estados.AddState("Idle");
            var walk = estados.AddState("Walk");
            var attack = estados.AddState("Attack");
            idle.motion = CarregarClip(Pasta + "Idle.fbx");
            walk.motion = CarregarClip(Pasta + "Walk.fbx");
            attack.motion = CarregarClip(Pasta + "Attack.fbx");
            estados.defaultState = idle;

            var paraWalk = idle.AddTransition(walk);
            paraWalk.hasExitTime = false;
            paraWalk.duration = 0.15f;
            paraWalk.AddCondition(AnimatorConditionMode.If, 0, "IsMoving");

            var paraIdle = walk.AddTransition(idle);
            paraIdle.hasExitTime = false;
            paraIdle.duration = 0.15f;
            paraIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");

            // ataque vem de qualquer estado e volta pro Idle quando o clipe termina
            var paraAttack = estados.AddAnyStateTransition(attack);
            paraAttack.hasExitTime = false;
            paraAttack.duration = 0.1f;
            paraAttack.canTransitionToSelf = false;
            paraAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");

            var voltar = attack.AddTransition(idle);
            voltar.hasExitTime = true;
            voltar.exitTime = 0.9f;
            voltar.duration = 0.1f;
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("Animator do Skatista configurado (Idle/Walk/Attack).");
        SkatistaEquiparItens.Equipar();
    }

    static void ConfigurarImportacao(string caminho, bool loop)
    {
        var importer = AssetImporter.GetAtPath(caminho) as ModelImporter;
        if (importer == null) return;
        importer.animationType = ModelImporterAnimationType.Human;
        var clips = importer.defaultClipAnimations;
        foreach (var clip in clips) clip.loopTime = loop;
        importer.clipAnimations = clips;
        importer.SaveAndReimport();
    }

    static AnimationClip CarregarClip(string caminho)
    {
        foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(caminho))
            if (obj is AnimationClip c && !c.name.StartsWith("__preview__"))
                return c;
        return null;
    }
}
