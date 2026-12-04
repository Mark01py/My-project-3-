using UnityEditor;
using UnityEngine;

// icone do jogo (logo da FANS) e limpeza das preferencias gravadas pelos testes automatizados
public static class IconeEPrefs
{
    public static void Aplicar()
    {
        var logo = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Materials/novo_logo_FANS (1).png");
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Standalone, new[] { logo }, IconKind.Application);
        PlayerSettings.productName = "Mercado Zombie";
        PlayerSettings.companyName = "FANS";
        PlayerSettings.bundleVersion = "1.0.0";

        PlayerPrefs.DeleteKey("VolMusicaSlider");
        PlayerPrefs.DeleteKey("VolEfeitosSlider");
        PlayerPrefs.Save();
        AssetDatabase.SaveAssets();
        Debug.Log("ICO icone definido; versao " + PlayerSettings.bundleVersion + "; preferencias de teste apagadas");
    }
}
