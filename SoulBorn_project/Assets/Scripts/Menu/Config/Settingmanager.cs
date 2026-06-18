using UnityEngine;
using TMPro;

public class OptionsManager : MonoBehaviour
{
    [Header("Textos que mostram o valor atual")]
    public TMP_Text ResolutionActual;
    public TMP_Text ScreenActual;
    public TMP_Text BrightActual;

    [Header("Overlay de Brilho (opcional)")]
    public UnityEngine.UI.Graphic brightnessOverlay;

    private readonly string[] resolutionOptions = { "1280x720", "1920x1080", "2560x1440", "3840x2160" };
    private readonly (FullScreenMode mode, string label)[] screenOptions =
    {
        (FullScreenMode.Windowed,            "Janela"),
        (FullScreenMode.FullScreenWindow,    "Sem Borda"),
        (FullScreenMode.ExclusiveFullScreen, "Tela Cheia"),
    };
    private readonly string[] brightnessOptions = { "20%", "40%", "60%", "80%", "100%" };
    private readonly float[] brightnessAlphas = { 0.80f, 0.60f, 0.40f, 0.20f, 0.00f };

    private int resIndex;
    private int screenIndex;
    private int brightIndex;

    void Start()
    {
        resIndex = PlayerPrefs.GetInt("Cfg_Res", 1);
        screenIndex = PlayerPrefs.GetInt("Cfg_Screen", 2);
        brightIndex = PlayerPrefs.GetInt("Cfg_Bright", 4);

        RefreshTexts();
        RefreshBrightness();
    }

    public void ResolutionNext() => ChangeRes(+1);
    public void ResolutionPrevious() => ChangeRes(-1);
    public void ScreenNext() => ChangeScreen(+1);
    public void ScreenPrevious() => ChangeScreen(-1);
    public void BrightnessNext() => ChangeBright(+1);
    public void BrightnessPrevious() => ChangeBright(-1);

    void ChangeRes(int dir)
    {
        resIndex = (resIndex + dir + resolutionOptions.Length) % resolutionOptions.Length;
        ResolutionActual.text = resolutionOptions[resIndex];
        var parts = resolutionOptions[resIndex].Split('x');
        Screen.SetResolution(int.Parse(parts[0]), int.Parse(parts[1]), screenOptions[screenIndex].mode);
        PlayerPrefs.SetInt("Cfg_Res", resIndex);
        PlayerPrefs.Save();
    }

    void ChangeScreen(int dir)
    {
        screenIndex = (screenIndex + dir + screenOptions.Length) % screenOptions.Length;
        ScreenActual.text = screenOptions[screenIndex].label;
        Screen.fullScreenMode = screenOptions[screenIndex].mode;
        PlayerPrefs.SetInt("Cfg_Screen", screenIndex);
        PlayerPrefs.Save();
    }

    void ChangeBright(int dir)
    {
        brightIndex = (brightIndex + dir + brightnessOptions.Length) % brightnessOptions.Length;
        BrightActual.text = brightnessOptions[brightIndex];
        RefreshBrightness();
        PlayerPrefs.SetInt("Cfg_Bright", brightIndex);
        PlayerPrefs.Save();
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
        ResolutionActual.text = resolutionOptions[resIndex];
        ScreenActual.text = screenOptions[screenIndex].label;
        BrightActual.text = brightnessOptions[brightIndex];
    }
}