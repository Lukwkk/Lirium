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
    }

    private void Start()
    {
        // Garante que a música está tocando, sem reiniciar se já estava
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }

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

    private void SetVolume(string parameter, float sliderValue)
    {
        // Evita log(0) que dá erro; valor mínimo vira -80dB (silêncio)
        float dB = sliderValue > 0.0001f ? Mathf.Log10(sliderValue) * 20f : -80f;
        mainMixer.SetFloat(parameter, dB);
    }
}