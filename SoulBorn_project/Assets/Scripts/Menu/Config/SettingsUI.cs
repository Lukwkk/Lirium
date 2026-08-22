using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Esse script fica na cena de Settings (NÃO precisa de DontDestroyOnLoad)
// Ele conecta os sliders locais ao AudioManager e salva tudo em config.rpgsave
public class SettingsUI : MonoBehaviour
{
    [Header("Sliders desta cena")]
    public Slider generalAudioSlider;
    public Slider musicSlider;
    public Slider effectsSlider;

    [Header("Textos de valor desta cena")]
    public TextMeshProUGUI generalAudioText;
    public TextMeshProUGUI musicText;
    public TextMeshProUGUI effectsText;

    private void Start()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogWarning("AudioManager não encontrado! Verifique se ele existe na cena inicial.");
            return;
        }

        // Pega os valores salvos no config.rpgsave
        SettingsData data = ConfigFileManager.Current;
        float general = data.generalVolume;
        float music = data.musicVolume;
        float effects = data.effectsVolume;

        // Configura o slider de Audio Geral
        if (generalAudioSlider != null)
        {
            generalAudioSlider.value = general;
            generalAudioSlider.onValueChanged.RemoveAllListeners();
            generalAudioSlider.onValueChanged.AddListener((value) =>
            {
                AudioManager.Instance.SetGeneralVolume(value);
                UpdateText(generalAudioText, value);

                ConfigFileManager.Current.generalVolume = value;
                ConfigFileManager.Save();
            });
        }

        // Configura o slider de Música
        if (musicSlider != null)
        {
            musicSlider.value = music;
            musicSlider.onValueChanged.RemoveAllListeners();
            musicSlider.onValueChanged.AddListener((value) =>
            {
                AudioManager.Instance.SetMusicVolume(value);
                UpdateText(musicText, value);

                ConfigFileManager.Current.musicVolume = value;
                ConfigFileManager.Save();
            });
        }

        // Configura o slider de Efeitos
        if (effectsSlider != null)
        {
            effectsSlider.value = effects;
            effectsSlider.onValueChanged.RemoveAllListeners();
            effectsSlider.onValueChanged.AddListener((value) =>
            {
                AudioManager.Instance.SetEffectsVolume(value);
                UpdateText(effectsText, value);

                ConfigFileManager.Current.effectsVolume = value;
                ConfigFileManager.Save();
            });
        }

        // Mostra os valores iniciais nos textos
        UpdateText(generalAudioText, general);
        UpdateText(musicText, music);
        UpdateText(effectsText, effects);
    }

    private void UpdateText(TextMeshProUGUI text, float sliderValue)
    {
        if (text != null)
        {
            int percent = Mathf.RoundToInt(sliderValue * 100f);
            text.text = percent.ToString();
        }
    }
}