using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ============================================================================
// Painel "Vídeo" (página direita das Configurações): Resolução e Tela.
// Usa o MESMO arquivo (config.rpgsave) e a MESMA lógica do menu principal (OptionsManager):
// as duas telas pedem a lista de resoluções e aplicam as mudanças pelo DisplaySettingsManager,
// então não há mais listas duplicadas pra manter iguais.
//
// A lista só mostra resoluções que CABEM no monitor (em tela cheia, só as da mesma proporção dele).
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

    // Mesma ordem de DisplaySettingsManager.ScreenModes (0 Janela, 1 Sem Borda, 2 Tela Cheia).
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

    private List<Vector2Int> resolutions = new List<Vector2Int>();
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
        DisplaySettingsManager.ApplyAtStartup(); // garantia; não faz nada se já rodou

        SettingsData data = ConfigFileManager.Current;
        screenIndex = Mathf.Clamp(data.screenIndex, 0, ScreenModes.Length - 1);
        RebuildResolutions();
        UpdateTexts();
    }

    public void Commit()
    {
        if (!dirty) return;
        dirty = false;
        ConfigFileManager.Save();
    }

    // A lista depende do monitor E do modo (Janela x tela cheia), então é refeita quando o modo muda.
    private void RebuildResolutions()
    {
        resolutions = DisplaySettingsManager.GetAvailableResolutions(ScreenModes[screenIndex]);
        resolutionIndex = DisplaySettingsManager.IndexOfClosest(resolutions, DisplaySettingsManager.CurrentResolution);
    }

    private void ChangeResolution(int direction)
    {
        if (resolutions.Count == 0) return;

        resolutionIndex = (resolutionIndex + direction + resolutions.Count) % resolutions.Count;
        DisplaySettingsManager.SetResolution(resolutions[resolutionIndex]);

        dirty = true;
        UpdateTexts();
    }

    private void ChangeScreen(int direction)
    {
        screenIndex = (screenIndex + direction + ScreenModes.Length) % ScreenModes.Length;
        DisplaySettingsManager.SetMode(ScreenModes[screenIndex]);

        RebuildResolutions(); // a resolução pode ter sido corrigida pro modo novo
        dirty = true;
        UpdateTexts();
    }

    private void UpdateTexts()
    {
        if (resolutionValueText != null && resolutions.Count > 0)
        {
            Vector2Int r = resolutions[Mathf.Clamp(resolutionIndex, 0, resolutions.Count - 1)];
            resolutionValueText.text = r.x + "x" + r.y;
        }

        if (screenValueText != null) screenValueText.text = BookUi.Loc(ScreenLabelKeys[screenIndex]);
    }
}
