using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ============================================================================
// Painel "Vídeo" (página direita das Configurações): Resolução e Tela.
// Usa as MESMAS opções e o MESMO arquivo (config.rpgsave) do menu principal
// (OptionsManager) — o que o jogador escolhe lá vale aqui e vice-versa.
// Se mudar as listas abaixo, mude também no OptionsManager.
//
// Brilho ficou de fora: depende de um "overlay" de brilho que só existe nas cenas
// do menu principal.
// ============================================================================
public class SettingsVideoPanel : MonoBehaviour, ISettingsPanel
{
    [Header("Resolução")]
    [SerializeField] private TMP_Text resolutionValueText;
    [SerializeField] private Button resolutionPreviousButton;
    [SerializeField] private Button resolutionNextButton;

    [Header("Tela")]
    [SerializeField] private TMP_Text screenValueText;
    [SerializeField] private Button screenPreviousButton;
    [SerializeField] private Button screenNextButton;

    private static readonly string[] ResolutionOptions = { "1280x720", "1920x1080", "2560x1440", "3840x2160" };

    private static readonly FullScreenMode[] ScreenModes =
    {
        FullScreenMode.Windowed,
        FullScreenMode.FullScreenWindow,
        FullScreenMode.ExclusiveFullScreen,
    };

    private static readonly string[] ScreenLabelKeys =
    {
        "op_video.windowed",
        "op_video.borderless",
        "op_video.fullscreen",
    };

    private int resolutionIndex;
    private int screenIndex;
    private bool dirty;

    private void Awake()
    {
        if (resolutionPreviousButton != null) resolutionPreviousButton.onClick.AddListener(() => ChangeResolution(-1));
        if (resolutionNextButton != null) resolutionNextButton.onClick.AddListener(() => ChangeResolution(+1));
        if (screenPreviousButton != null) screenPreviousButton.onClick.AddListener(() => ChangeScreen(-1));
        if (screenNextButton != null) screenNextButton.onClick.AddListener(() => ChangeScreen(+1));
    }

    private void OnEnable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged += UpdateTexts;
    }

    private void OnDisable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= UpdateTexts;
    }

    public void Refresh()
    {
        SettingsData data = ConfigFileManager.Current;
        resolutionIndex = Mathf.Clamp(data.resIndex, 0, ResolutionOptions.Length - 1);
        screenIndex = Mathf.Clamp(data.screenIndex, 0, ScreenModes.Length - 1);
        UpdateTexts();
    }

    public void Commit()
    {
        if (!dirty) return;
        dirty = false;
        ConfigFileManager.Save();
    }

    private void ChangeResolution(int direction)
    {
        resolutionIndex = (resolutionIndex + direction + ResolutionOptions.Length) % ResolutionOptions.Length;

        string[] parts = ResolutionOptions[resolutionIndex].Split('x');
        Screen.SetResolution(int.Parse(parts[0]), int.Parse(parts[1]), ScreenModes[screenIndex]);

        ConfigFileManager.Current.resIndex = resolutionIndex;
        dirty = true;
        UpdateTexts();
    }

    private void ChangeScreen(int direction)
    {
        screenIndex = (screenIndex + direction + ScreenModes.Length) % ScreenModes.Length;
        Screen.fullScreenMode = ScreenModes[screenIndex];

        ConfigFileManager.Current.screenIndex = screenIndex;
        dirty = true;
        UpdateTexts();
    }

    private void UpdateTexts()
    {
        if (resolutionValueText != null) resolutionValueText.text = ResolutionOptions[resolutionIndex];
        if (screenValueText != null) screenValueText.text = BookUi.Loc(ScreenLabelKeys[screenIndex]);
    }
}
