using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// gera a build para Windows (64 bits) com as cenas do Build Settings
public static class BuildWindows
{
    public static void Gerar()
    {
        string pasta = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Build/MercadoZombie"));
        Directory.CreateDirectory(pasta);

        var cenas = new System.Collections.Generic.List<string>();
        foreach (var s in EditorBuildSettings.scenes) if (s.enabled) cenas.Add(s.path);

        var opcoes = new BuildPlayerOptions
        {
            scenes = cenas.ToArray(),
            locationPathName = Path.Combine(pasta, "MercadoZombie.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        };

        BuildReport r = BuildPipeline.BuildPlayer(opcoes);
        Debug.Log("BUILD resultado=" + r.summary.result + " tamanho=" + (r.summary.totalSize / (1024 * 1024)) + "MB erros=" + r.summary.totalErrors + " tempo=" + r.summary.totalTime);
        EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
