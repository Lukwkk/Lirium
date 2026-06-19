using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [Header("Audio Mixer")]
    public AudioMixer mainMixer;
    [Header("Música de fundo (persistente)")]
    public AudioSource musicSource;
    [Header("Sliders (arraste aqui no Inspector)")]
    public Slider generalAudioSlider;
    public Slider musicSlider;
    public Slider effectsSlider;
    [Header("Textos de valor (mostram 0-100)")]
    public TextMeshProUGUI GeneralAudio;
    public TextMeshProUGUI Music;
    public TextMeshProUGUI Effects;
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
        // Carrega volumes salvos (padrão = 1 = 100%)
        float general = PlayerPrefs.GetFloat(GENERAL_PREF, 1f);
        float music = PlayerPrefs.GetFloat(MUSIC_PREF, 1f);
        float effects = PlayerPrefs.GetFloat(EFFECTS_PREF, 1f);
        // Aplica no mixer
        SetGeneralVolume(general);
        SetMusicVolume(music);
        SetEffectsVolume(effects);
        // Atualiza visualmente os sliders e textos, se estiverem ligados
        if (generalAudioSlider != null)
        {
            generalAudioSlider.value = general;
            generalAudioSlider.onValueChanged.AddListener(SetGeneralVolume);
        }
        if (musicSlider != null)
        {
            musicSlider.value = music;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        if (effectsSlider != null)
        {
            effectsSlider.value = effects;
            effectsSlider.onValueChanged.AddListener(SetEffectsVolume);
        }

        // Mostra o valor inicial nos textos (ex: "100")
        UpdateValueText(GeneralAudio, general);
        UpdateValueText(Music, music);
        UpdateValueText(Effects, effects);
    }
    // Slider vai de 0 a 1, convertemos pra decibéis (log) pro AudioMixer
    public void SetGeneralVolume(float value)
    {
        SetVolume(GENERAL_PARAM, value);
        PlayerPrefs.SetFloat(GENERAL_PREF, value);
        UpdateValueText(GeneralAudio, value);
    }
    public void SetMusicVolume(float value)
    {
        SetVolume(MUSIC_PARAM, value);
        PlayerPrefs.SetFloat(MUSIC_PREF, value);
        UpdateValueText(Music, value);
    }
    public void SetEffectsVolume(float value)
    {
        SetVolume(EFFECTS_PARAM, value);
        PlayerPrefs.SetFloat(EFFECTS_PREF, value);
        UpdateValueText(Effects, value);
    }
    // Converte 0-1 para 0-100 e escreve no texto, ex: "100"
    private void UpdateValueText(TextMeshProUGUI text, float sliderValue)
    {
        if (text != null)
        {
            int percent = Mathf.RoundToInt(sliderValue * 100f);
            text.text = percent.ToString();
        }
    }
    private void SetVolume(string parameter, float sliderValue)
    {
        // Evita log(0) que dá erro; valor mínimo vira -80dB (silêncio)
        float dB = sliderValue > 0.0001f ? Mathf.Log10(sliderValue) * 20f : -80f;
        mainMixer.SetFloat(parameter, dB);
    }
}