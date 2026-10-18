using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Mixer")]
    public AudioMixer mainMixer;

    [Header("Música de fundo (persistente)")]
    public AudioSource musicSource;

    private const string GENERAL_PARAM = "GeneralVolume";
    private const string MUSIC_PARAM = "MusicVolume";
    private const string EFFECTS_PARAM = "EffectsVolume";

    private const string GENERAL_PREF = "GeneralVolumePref";
    private const string MUSIC_PREF = "MusicVolumePref";
    private const string EFFECTS_PREF = "EffectsVolumePref";

    private void Awake()
    {
        // Singleton para persistir entre cenas
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Este AudioManager nasce na cena Startup (a intro em vídeo). A música do menu NÃO
        // pode começar aqui: quem dá o primeiro Play() é o SceneMusic da cena StartMenu, que
        // só carrega quando o vídeo da intro termina (VideoSceneSwitcher -> loopPointReached).
        // Esta é uma rede de segurança caso "Play On Awake" esteja marcado no AudioSource do
        // prefab (o ideal é desmarcar lá também — ver instruções do Editor).
        if (musicSource != null)
        {
            musicSource.playOnAwake = false;
            if (musicSource.isPlaying) musicSource.Stop();
        }
    }

    private void Start()
    {
        // IMPORTANTE: aqui NÃO damos Play() na música. Antes isto garantia que a música
        // tocasse desde o início do jogo, mas como o AudioManager vive na cena Startup (intro),
        // a música começava por cima do vídeo. Agora o gatilho é o SceneMusic da StartMenu
        // (ou o ChapterEntryPoint na gameplay), chamando TocarMusica().

        // Carrega volumes salvos (padrão = 1 = 100%) e aplica no mixer
        float general = PlayerPrefs.GetFloat(GENERAL_PREF, 1f);
        float music = PlayerPrefs.GetFloat(MUSIC_PREF, 1f);
        float effects = PlayerPrefs.GetFloat(EFFECTS_PREF, 1f);

        SetGeneralVolume(general);
        SetMusicVolume(music);
        SetEffectsVolume(effects);
    }

    // Chamado pelo SettingsUI.cs quando o jogador mexe nos sliders
    public void SetGeneralVolume(float value)
    {
        SetVolume(GENERAL_PARAM, value);
        PlayerPrefs.SetFloat(GENERAL_PREF, value);
    }

    public void SetMusicVolume(float value)
    {
        SetVolume(MUSIC_PARAM, value);
        PlayerPrefs.SetFloat(MUSIC_PREF, value);
    }

    public void SetEffectsVolume(float value)
    {
        SetVolume(EFFECTS_PARAM, value);
        PlayerPrefs.SetFloat(EFFECTS_PREF, value);
    }

    // Permite que o SettingsUI.cs leia o valor atual ao abrir a cena
    public float GetGeneralVolume() => PlayerPrefs.GetFloat(GENERAL_PREF, 1f);
    public float GetMusicVolume() => PlayerPrefs.GetFloat(MUSIC_PREF, 1f);
    public float GetEffectsVolume() => PlayerPrefs.GetFloat(EFFECTS_PREF, 1f);

    /// <summary>Para a música atual (ex: ao sair do menu e entrar na gameplay).</summary>
    public void PararMusica()
    {
        if (musicSource != null && musicSource.isPlaying)
            musicSource.Stop();
    }

    /// <summary>Troca a música atual por outro clipe (ex: trilha própria da gameplay/capítulo).
    /// Se "clip" for null, só troca de comportamento se quiser tocar silêncio — normalmente
    /// prefira chamar PararMusica() nesse caso.</summary>
    public void TocarMusica(AudioClip clip, bool loop = true)
    {
        if (musicSource == null || clip == null) return;

        if (musicSource.clip == clip && musicSource.isPlaying) return; // já tocando, evita reiniciar à toa

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    private void SetVolume(string parameter, float sliderValue)
    {
        // Evita log(0) que dá erro; valor mínimo vira -80dB (silêncio)
        float dB = sliderValue > 0.0001f ? Mathf.Log10(sliderValue) * 20f : -80f;
        mainMixer.SetFloat(parameter, dB);
    }
}