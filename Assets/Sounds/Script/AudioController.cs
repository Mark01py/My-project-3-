using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Controla musica, efeitos e volumes do jogo.
//  - musica: uma AudioSource com loop (menu e fases);
//  - efeitos: PlayOneShot de um vetor de clipes, escolhidos por indice (constantes SOM_*);
//  - volumes: os sliders Musica e Efeitos (inclusive os do menu de pause, mesmo desativados)
//    alteram os parametros expostos do AudioMixer e o valor fica salvo (PlayerPrefs) entre cenas e execucoes.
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
    // valores dos sliders (0 a 1) guardados nas preferencias
    private const string PREF_MUSICA = "VolMusicaSlider";
    private const string PREF_EFEITOS = "VolEfeitosSlider";

    void Awake()
    {
        // liga cada fonte ao seu grupo do mixer (Musics / Effects) para os sliders terem efeito
        if (mixer != null)
        {
            LigarGrupo(musicaSource, "Musics");
            LigarGrupo(efeitoSource, "Effects");
        }
        if (musicaSource != null) musicaSource.loop = true;
    }

    void Start()
    {
        CarregarVolumes();
        BuscarSliders();
        TocarMusicaParaCena(SceneManager.GetActiveScene().name);
    }

    void LigarGrupo(AudioSource fonte, string grupo)
    {
        if (fonte == null || fonte.outputAudioMixerGroup != null) return;
        var grupos = mixer.FindMatchingGroups(grupo);
        if (grupos != null && grupos.Length > 0) fonte.outputAudioMixerGroup = grupos[0];
    }

    void CarregarVolumes()
    {
        AplicarMusica(PlayerPrefs.GetFloat(PREF_MUSICA, 1f));
        AplicarEfeitos(PlayerPrefs.GetFloat(PREF_EFEITOS, 1f));
    }

    void BuscarSliders()
    {
        if (sliderMusica != null) sliderMusica.onValueChanged.RemoveListener(AlterarVolumeMusica);
        if (sliderEfeitos != null) sliderEfeitos.onValueChanged.RemoveListener(AlterarVolumeEfeitos);

        // inclui objetos desativados: os sliders do menu de pause comecam escondidos
        Slider[] sliders = FindObjectsByType<Slider>(FindObjectsInactive.Include, FindObjectsSortMode.None);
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
            sliderMusica.minValue = 0f;
            sliderMusica.maxValue = 1f;
            sliderMusica.SetValueWithoutNotify(PlayerPrefs.GetFloat(PREF_MUSICA, 1f));
            sliderMusica.onValueChanged.AddListener(AlterarVolumeMusica);
        }
        if (sliderEfeitos != null)
        {
            sliderEfeitos.minValue = 0f;
            sliderEfeitos.maxValue = 1f;
            sliderEfeitos.SetValueWithoutNotify(PlayerPrefs.GetFloat(PREF_EFEITOS, 1f));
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

    public void TocarMusicaMenu() { TocarMusica(musicaMenu); }
    public void TocarMusicaGame() { TocarMusica(musicaGame); }

    void TocarMusica(AudioClip clipe)
    {
        if (musicaSource == null || clipe == null) return;
        if (musicaSource.clip == clipe && musicaSource.isPlaying) return;
        musicaSource.clip = clipe;
        musicaSource.loop = true;
        musicaSource.Play();
    }

    public void PararMusica()
    {
        if (musicaSource != null) musicaSource.Stop();
    }

    // toca o efeito do indice informado (constantes SOM_*); indice invalido ou clipe vazio e ignorado
    public void TocarEfeito(int indice)
    {
        if (efeitoSource == null || efeitos == null) return;
        if (indice < 0 || indice >= efeitos.Length || efeitos[indice] == null) return;
        efeitoSource.PlayOneShot(efeitos[indice]);
    }

    // valor do slider (0 a 1) -> decibeis do mixer; 0 = mudo
    static float ParaDecibeis(float valor)
    {
        return valor <= 0.0001f ? -80f : Mathf.Log10(valor) * 20f;
    }

    void AplicarMusica(float valor)
    {
        if (mixer != null) mixer.SetFloat(PARAM_MUSICA, ParaDecibeis(valor));
        else if (musicaSource != null) musicaSource.volume = valor;
    }

    void AplicarEfeitos(float valor)
    {
        if (mixer != null) mixer.SetFloat(PARAM_EFEITOS, ParaDecibeis(valor));
        else if (efeitoSource != null) efeitoSource.volume = valor;
    }

    public void AlterarVolumeMusica(float valor)
    {
        PlayerPrefs.SetFloat(PREF_MUSICA, valor);
        AplicarMusica(valor);
    }

    public void AlterarVolumeEfeitos(float valor)
    {
        PlayerPrefs.SetFloat(PREF_EFEITOS, valor);
        AplicarEfeitos(valor);
    }
}
