using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AudioController : MonoBehaviour
{
    public const int SOM_VITORIA = 0;
    public const int SOM_MOSQUITO = 1;
    public const int SOM_CHAVE = 2;
    public const int SOM_ESTOCADA = 3;
    public const int SOM_PASSOS = 4;
    public const int SOM_MORTE_LENTO = 5;
    public const int SOM_MORTE_RAPIDO = 6;
    public const int SOM_MORTE_FORTE = 7;
    public const int SOM_VAPE = 8;

    public AudioSource musicaSource;
    public AudioSource efeitoSource;
    public AudioClip musicaMenu;
    public AudioClip musicaGame;
    public AudioClip[] efeitos;
    public AudioMixer mixer;
    public Slider sliderMusica;
    public Slider sliderEfeitos;

    private const string PARAM_MUSICA = "VolMusica";
    private const string PARAM_EFEITOS = "VolEfeitos";

    void Start()
    {
        CarregarVolumes();
        BuscarSliders();
        TocarMusicaParaCena(SceneManager.GetActiveScene().name);
    }

    void CarregarVolumes()
    {
        if (mixer == null) return;
        float volMusica = PlayerPrefs.GetFloat("VolMusica", 0f);
        float volEfeitos = PlayerPrefs.GetFloat("VolEfeitos", 0f);
        mixer.SetFloat(PARAM_MUSICA, volMusica);
        mixer.SetFloat(PARAM_EFEITOS, volEfeitos);
    }

    void BuscarSliders()
    {
        if (sliderMusica != null) sliderMusica.onValueChanged.RemoveListener(AlterarVolumeMusica);
        if (sliderEfeitos != null) sliderEfeitos.onValueChanged.RemoveListener(AlterarVolumeEfeitos);

        Slider[] sliders = FindObjectsByType<Slider>(FindObjectsSortMode.None);
        foreach (Slider slider in sliders)
        {
            string name = slider.name.ToLower();
            if (name.Contains("musica") || name.Contains("music"))
                sliderMusica = slider;
            else if (name.Contains("efeito") || name.Contains("effect") || name.Contains("sfx"))
                sliderEfeitos = slider;
        }

        if (sliderMusica != null)
        {
            sliderMusica.value = Mathf.Clamp01(PlayerPrefs.GetFloat("VolMusica", 0f) / 80f + 1f);
            sliderMusica.onValueChanged.AddListener(AlterarVolumeMusica);
        }
        if (sliderEfeitos != null)
        {
            sliderEfeitos.value = Mathf.Clamp01(PlayerPrefs.GetFloat("VolEfeitos", 0f) / 80f + 1f);
            sliderEfeitos.onValueChanged.AddListener(AlterarVolumeEfeitos);
        }
    }

    void TocarMusicaParaCena(string sceneName)
    {
        if (sceneName == "MainMenu")
            TocarMusicaMenu();
        else if (sceneName.StartsWith("Scene") || sceneName.Contains("Fase"))
            TocarMusicaGame();
        else
            PararMusica();
    }

    public void TocarMusicaMenu() { /* ... */ }
    public void TocarMusicaGame() { /* ... */ }
    public void PararMusica() { /* ... */ }
    public void TocarEfeito(int indice) { /* ... */ }
    public void AlterarVolumeMusica(float valor) { /* ... */ }
    public void AlterarVolumeEfeitos(float valor) { /* ... */ }
}