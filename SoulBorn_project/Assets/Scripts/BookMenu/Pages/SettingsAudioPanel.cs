using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ============================================================================
// Painel "Áudio" (página direita das Configurações): volume geral, música e efeitos.
// O texto de valor mostra o número já com o símbolo (ex: 80%), então NÃO precisa de um "%" separado.
// Mesma lógica e mesmo arquivo (config.rpgsave) do SettingsUI do menu principal.
// Os sliders devem ir de 0 a 1 (Min Value 0, Max Value 1, Whole Numbers desligado).
// ============================================================================
public class SettingsAudioPanel : MonoBehaviour, ISettingsPanel
{
    [Header("Volume geral")]
    [SerializeField] private Slider generalSlider;
    [SerializeField] private TMP_Text generalValueText;

    [Header("Música")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private TMP_Text musicValueText;

    [Header("Efeitos")]
    [SerializeField] private Slider effectsSlider;
    [SerializeField] private TMP_Text effectsValueText;

    private bool dirty;

    private void Awake()
    {
        if (generalSlider != null) generalSlider.onValueChanged.AddListener(OnGeneralChanged);
        if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicChanged);
        if (effectsSlider != null) effectsSlider.onValueChanged.AddListener(OnEffectsChanged);
    }

    public void Refresh()
    {
        SettingsData data = ConfigFileManager.Current;

        SetSlider(generalSlider, generalValueText, data.generalVolume);
        SetSlider(musicSlider, musicValueText, data.musicVolume);
        SetSlider(effectsSlider, effectsValueText, data.effectsVolume);
    }

    public void Commit()
    {
        if (!dirty) return;
        dirty = false;
        ConfigFileManager.Save();
    }

    private void OnGeneralChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetGeneralVolume(value);
        ConfigFileManager.Current.generalVolume = value;
        dirty = true;
        SetPercent(generalValueText, value);
    }

    private void OnMusicChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
        ConfigFileManager.Current.musicVolume = value;
        dirty = true;
        SetPercent(musicValueText, value);
    }

    private void OnEffectsChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetEffectsVolume(value);
        ConfigFileManager.Current.effectsVolume = value;
        dirty = true;
        SetPercent(effectsValueText, value);
    }

    // SetValueWithoutNotify: só posiciona o slider, sem disparar OnXChanged (que marcaria "alterado").
    private static void SetSlider(Slider slider, TMP_Text valueText, float value)
    {
        if (slider != null) slider.SetValueWithoutNotify(value);
        SetPercent(valueText, value);
    }

    private static void SetPercent(TMP_Text text, float value)
    {
        if (text != null) text.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}
