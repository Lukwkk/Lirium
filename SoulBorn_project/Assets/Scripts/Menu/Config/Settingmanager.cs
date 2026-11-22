using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Obs.: o ARQUIVO se chama Settingmanager.cs e a CLASSE OptionsManager (já era assim). Não renomeie
// o arquivo aqui: o .meta (GUID) é o que liga este script aos objetos das cenas.
public class OptionsManager : MonoBehaviour
{
    [Header("Textos que mostram o valor atual")]
    public TMP_Text ResolutionActual;
    public TMP_Text ScreenActual;
    public TMP_Text BrightActual;

    [Header("Overlay de Brilho (opcional)")]
    public UnityEngine.UI.Graphic brightnessOverlay;

    // Mesma ordem de DisplaySettingsManager.ScreenModes (0 Janela, 1 Sem Borda, 2 Tela Cheia).
    private readonly (FullScreenMode mode, string label)[] screenOptions =
    {
        (FullScreenMode.Windowed,            "Janela"),
        (FullScreenMode.FullScreenWindow,    "Sem Borda"),
        (FullScreenMode.ExclusiveFullScreen, "Tela Cheia"),
    };
    private readonly string[] brightnessOptions = { "20%", "40%", "60%", "80%", "100%" };
    private readonly float[] brightnessAlphas = { 0.80f, 0.60f, 0.40f, 0.20f, 0.00f };

    // A lista de resoluções NÃO é mais fixa: vem do DisplaySettingsManager e só tem tamanhos que
    // cabem no monitor (em tela cheia, também só os que têm a proporção dele).
    private List<Vector2Int> resolutions = new List<Vector2Int>();
    private int resIndex;
    private int screenIndex;
    private int brightIndex;

    void Start()
    {
        // Já foi aplicado no início do jogo pelo DisplayRuntime; aqui é só garantia (não faz nada se já rodou).
        DisplaySettingsManager.ApplyAtStartup();

        SettingsData data = ConfigFileManager.Current;
        screenIndex = Mathf.Clamp(data.screenIndex, 0, screenOptions.Length - 1);
        brightIndex = Mathf.Clamp(data.brightIndex, 0, brightnessOptions.Length - 1);

        RebuildResolutions();
        RefreshTexts();
        RefreshBrightness();
    }

    public void ResolutionNext() => ChangeRes(+1);
    public void ResolutionPrevious() => ChangeRes(-1);
    public void ScreenNext() => ChangeScreen(+1);
    public void ScreenPrevious() => ChangeScreen(-1);
    public void BrightnessNext() => ChangeBright(+1);
    public void BrightnessPrevious() => ChangeBright(-1);

    void RebuildResolutions()
    {
        resolutions = DisplaySettingsManager.GetAvailableResolutions(screenOptions[screenIndex].mode);
        resIndex = DisplaySettingsManager.IndexOfClosest(resolutions, DisplaySettingsManager.CurrentResolution);
    }

    void ChangeRes(int dir)
    {
        if (resolutions.Count == 0) return;

        resIndex = (resIndex + dir + resolutions.Count) % resolutions.Count;
        DisplaySettingsManager.SetResolution(resolutions[resIndex]);

        RefreshTexts();
        ConfigFileManager.Save();
    }

    void ChangeScreen(int dir)
    {
        screenIndex = (screenIndex + dir + screenOptions.Length) % screenOptions.Length;
        DisplaySettingsManager.SetMode(screenOptions[screenIndex].mode);

        // A lista muda com o modo (Janela x tela cheia), e a resolução pode ter sido corrigida.
        RebuildResolutions();
        RefreshTexts();
        ConfigFileManager.Save();
    }

    void ChangeBright(int dir)
    {
        brightIndex = (brightIndex + dir + brightnessOptions.Length) % brightnessOptions.Length;
        BrightActual.text = brightnessOptions[brightIndex];
        RefreshBrightness();

        ConfigFileManager.Current.brightIndex = brightIndex;
        ConfigFileManager.Save();
    }

    void RefreshBrightness()
    {
        if (brightnessOverlay == null) return;
        Color c = brightnessOverlay.color;
        c.a = brightnessAlphas[brightIndex];
        brightnessOverlay.color = c;
    }

    void RefreshTexts()
    {
        if (ResolutionActual != null && resolutions.Count > 0)
        {
            Vector2Int r = resolutions[Mathf.Clamp(resIndex, 0, resolutions.Count - 1)];
            ResolutionActual.text = r.x + "x" + r.y;
        }

        if (ScreenActual != null) ScreenActual.text = screenOptions[screenIndex].label;
        if (BrightActual != null) BrightActual.text = brightnessOptions[brightIndex];
    }
}