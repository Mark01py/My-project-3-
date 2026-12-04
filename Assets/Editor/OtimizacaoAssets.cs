using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// compressao de texturas e audio, Dynamic Batching e organizacao dos assets
public static class OtimizacaoAssets
{
    public static void Aplicar()
    {
        Texturas();
        Audios();
        Batching();
        AssetDatabase.SaveAssets();
    }

    static void Texturas()
    {
        long antes = 0, depois = 0; int n = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" }))
        {
            string caminho = AssetDatabase.GUIDToAssetPath(guid);
            if (caminho.StartsWith("Assets/TextMesh Pro") || caminho.Contains("/_Recovery/")) continue;
            var imp = AssetImporter.GetAtPath(caminho) as TextureImporter;
            if (imp == null || imp.textureType != TextureImporterType.Default) continue; // sprites/UI ficam como estao

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(caminho);
            long a = UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(tex);

            imp.textureCompression = TextureImporterCompression.Compressed;
            imp.crunchedCompression = true;
            imp.compressionQuality = 60;
            imp.mipmapEnabled = true;
            imp.maxTextureSize = 1024;
            imp.SaveAndReimport();

            tex = AssetDatabase.LoadAssetAtPath<Texture2D>(caminho);
            long d = UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(tex);
            antes += a; depois += d; n++;
            Debug.Log("OTIM textura " + Path.GetFileName(caminho) + ": " + (a / 1024) + " KB -> " + (d / 1024) + " KB");
        }
        Debug.Log("OTIM TEXTURAS " + n + " arquivos: memoria " + (antes / (1024 * 1024)) + " MB -> " + (depois / (1024 * 1024)) + " MB");
    }

    static void Audios()
    {
        int n = 0; long antes = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Sounds" }))
        {
            string caminho = AssetDatabase.GUIDToAssetPath(guid);
            var imp = AssetImporter.GetAtPath(caminho) as AudioImporter;
            if (imp == null) continue;
            long tamanho = new FileInfo(caminho).Length;
            antes += tamanho;

            var cfg = imp.defaultSampleSettings;
            cfg.compressionFormat = AudioCompressionFormat.Vorbis;
            cfg.quality = 0.5f;
            // musicas longas (> 1 MB) tocam em streaming; efeitos curtos ficam comprimidos na memoria
            cfg.loadType = tamanho > 1024 * 1024 ? AudioClipLoadType.Streaming : AudioClipLoadType.CompressedInMemory;
            imp.defaultSampleSettings = cfg;
            imp.forceToMono = tamanho < 512 * 1024 && !caminho.Contains("Music");
            imp.SaveAndReimport();
            n++;
        }
        Debug.Log("OTIM AUDIOS " + n + " clipes em Vorbis (origem " + (antes / (1024 * 1024)) + " MB)");
    }

    static void Batching()
    {
        MedicaoRun.DefinirBatching(true, true); // static + dynamic no Standalone
        int n = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset"))
        {
            var asset = AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GUIDToAssetPath(guid));
            var so = new SerializedObject(asset);
            var p = so.FindProperty("m_SupportsDynamicBatching");
            if (p != null) { p.boolValue = true; so.ApplyModifiedProperties(); n++; }
        }
        Debug.Log("OTIM batching: Static + Dynamic ligados; Dynamic Batching nos " + n + " URP assets");
    }
}
