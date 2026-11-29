using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// cria a cena Splash (logo da FANS), poe ela primeiro no Build Settings e ajusta a identidade do jogo
public static class SplashESettings
{
    const string Logo = "Assets/Materials/novo_logo_FANS (1).png";
    const string CenaSplash = "Assets/Scenes/Splash.unity";

    public static void Aplicar()
    {
        // logo como Sprite (UI)
        var imp = AssetImporter.GetAtPath(Logo) as TextureImporter;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.mipmapEnabled = false;
        imp.SaveAndReimport();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Logo);

        // cena
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera");
        var cam = camGo.AddComponent<Camera>();
        camGo.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.white; // o logo tem fundo branco

        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<CanvasGroup>();
        canvasGo.AddComponent<SplashScreen>();

        var imgGo = new GameObject("LogoFANS");
        imgGo.transform.SetParent(canvasGo.transform, false);
        var img = imgGo.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        var rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1000, 592);

        EditorSceneManager.SaveScene(cena, CenaSplash);

        // Build Settings: Splash primeiro, depois as demais cenas ja existentes
        var lista = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(CenaSplash, true) };
        foreach (var s in EditorBuildSettings.scenes)
            if (s.path != CenaSplash) lista.Add(s);
        EditorBuildSettings.scenes = lista.ToArray();

        // identidade do jogo
        PlayerSettings.companyName = "FANS";
        PlayerSettings.productName = "Mercado Zombie";
        PlayerSettings.SplashScreen.show = false; // o logo da FANS e a abertura (quando a licenca permitir)
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;

        AssetDatabase.SaveAssets();
        Debug.Log("SPLASH cena criada e Build Settings: " + string.Join(" > ", System.Array.ConvertAll(EditorBuildSettings.scenes, x => System.IO.Path.GetFileNameWithoutExtension(x.path))));
    }
}
