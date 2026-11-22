using System;
using System.Collections.Generic;
using UnityEngine;

// ============================================================================
// DisplaySettingsManager — ÚNICA fonte de verdade de resolução e modo de tela.
//
// O que resolve:
//  - Primeira execução (sem config.rpgsave): usa a resolução NATIVA do monitor,
//    em "Sem Borda" (FullScreenWindow). Nunca maior que o monitor.
//  - Config antiga/salva: respeita, mas VALIDA contra o monitor atual
//    (ex.: 1920x1080 salvo + monitor 1366x768 => corrige sozinho pra 1366x768).
//  - Lista de resoluções do menu: só o que cabe no monitor. Em tela cheia só
//    tamanhos com a MESMA proporção do monitor (evita imagem esticada pelo
//    monitor/GPU). No modo Janela, só o que cabe na área útil (sem a barra de
//    tarefas e a barra de título).
//  - Aplica a config salva LOGO NO INÍCIO do jogo (antes, só era aplicada se o
//    jogador abrisse o menu de Vídeo).
//
// Não precisa colocar em nenhuma cena: o DisplayRuntime chama ApplyAtStartup()
// automaticamente ([RuntimeInitializeOnLoadMethod]).
//
// Quem salva em disco continua sendo o ConfigFileManager.Save() (chamado pelos
// menus de Vídeo depois de SetResolution/SetMode).
// ============================================================================
public static class DisplaySettingsManager
{
    public const int ConfigVersion = 1;

    // Quanto a janela (modo "Janela") ocupa além da área do jogo: barra de título + bordas.
    private const int WindowedChromeWidth = 16;
    private const int WindowedChromeHeight = 48;

    // Em tela cheia só oferecemos resoluções com a MESMA proporção do monitor (diferença máx. 1,2%).
    // 1280x720 num monitor 1366x768, por exemplo, passa; 1024x768 num monitor 16:9 não.
    private const float AspectTolerance = 0.012f;

    private const int MinWidth = 960;
    private const int MinHeight = 540;

    /// <summary>Mesma ordem dos índices salvos em SettingsData.screenIndex (0 Janela, 1 Sem Borda, 2 Tela Cheia).</summary>
    public static readonly FullScreenMode[] ScreenModes =
    {
        FullScreenMode.Windowed,
        FullScreenMode.FullScreenWindow,
        FullScreenMode.ExclusiveFullScreen,
    };

    // Lista FIXA antiga (SettingsData.resIndex). Só é usada pra ler configs antigas.
    private static readonly Vector2Int[] LegacyResolutions =
    {
        new Vector2Int(1280, 720),
        new Vector2Int(1920, 1080),
        new Vector2Int(2560, 1440),
        new Vector2Int(3840, 2160),
    };

    // Candidatas. O que realmente aparece no menu é o filtro disso + o tamanho nativo do monitor.
    private static readonly Vector2Int[] CommonResolutions =
    {
        new Vector2Int(960, 540),
        new Vector2Int(1024, 576),
        new Vector2Int(1024, 768),
        new Vector2Int(1152, 648),
        new Vector2Int(1152, 720),
        new Vector2Int(1280, 720),
        new Vector2Int(1280, 800),
        new Vector2Int(1280, 960),
        new Vector2Int(1280, 1024),
        new Vector2Int(1366, 768),
        new Vector2Int(1440, 900),
        new Vector2Int(1600, 900),
        new Vector2Int(1600, 1200),
        new Vector2Int(1680, 1050),
        new Vector2Int(1920, 1080),
        new Vector2Int(1920, 1200),
        new Vector2Int(2560, 1080),
        new Vector2Int(2560, 1440),
        new Vector2Int(2560, 1600),
        new Vector2Int(3440, 1440),
        new Vector2Int(3840, 2160),
    };

    private static bool _started;

    /// <summary>Disparado quando resolução/modo mudam (menu, validação no início, janela movida pra outro monitor).</summary>
    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        // Necessário se "Enter Play Mode > Reload Domain" estiver desligado no Editor.
        _started = false;
        Changed = null;
    }

    // ------------------------------------------------------------------ estado atual (da config)

    public static int ScreenIndex
    {
        get { return Mathf.Clamp(ConfigFileManager.Current.screenIndex, 0, ScreenModes.Length - 1); }
    }

    public static FullScreenMode CurrentMode
    {
        get { return ScreenModes[ScreenIndex]; }
    }

    public static Vector2Int CurrentResolution
    {
        get
        {
            SettingsData data = ConfigFileManager.Current;
            if (data.resWidth > 0 && data.resHeight > 0)
                return new Vector2Int(data.resWidth, data.resHeight);
            return GetMonitorSize();
        }
    }

    // ------------------------------------------------------------------ monitor

    /// <summary>
    /// Tamanho NATIVO (em pixels físicos) do monitor onde a janela do jogo está.
    /// Junta as fontes que a Unity oferece e fica com a de maior área, porque em tela
    /// cheia exclusiva Screen.currentResolution devolve a resolução ATUAL (que pode ser
    /// menor que a nativa), e não a do monitor.
    /// </summary>
    public static Vector2Int GetMonitorSize()
    {
        int bestW = 0;
        int bestH = 0;

        try
        {
            DisplayInfo info = Screen.mainWindowDisplayInfo;
            Consider(info.width, info.height, ref bestW, ref bestH);
        }
        catch (Exception) { /* plataforma sem DisplayInfo: segue pras outras fontes */ }

        try
        {
            if (Display.main != null)
                Consider(Display.main.systemWidth, Display.main.systemHeight, ref bestW, ref bestH);
        }
        catch (Exception) { }

        if (bestW <= 0 || bestH <= 0)
        {
            Resolution current = Screen.currentResolution;
            Consider(current.width, current.height, ref bestW, ref bestH);
        }

        if (bestW <= 0 || bestH <= 0)
        {
            bestW = 1280; // último recurso: nunca devolve 0 (evitaria divisão por zero)
            bestH = 720;
        }

        return new Vector2Int(bestW, bestH);
    }

    private static void Consider(int w, int h, ref int bestW, ref int bestH)
    {
        if (w <= 0 || h <= 0) return;
        if ((long)w * h > (long)bestW * bestH)
        {
            bestW = w;
            bestH = h;
        }
    }

    private static RectInt GetWorkArea(Vector2Int monitor)
    {
        try
        {
            DisplayInfo info = Screen.mainWindowDisplayInfo;
            if (info.workArea.width > 0 && info.workArea.height > 0)
                return info.workArea;
        }
        catch (Exception) { }

        // Sem informação: assume uma barra de tarefas de 40 px.
        return new RectInt(0, 0, monitor.x, monitor.y - 40);
    }

    private static bool IsSupportedByDisplay(Vector2Int r)
    {
        Resolution[] list = Screen.resolutions;
        if (list == null || list.Length == 0) return true;

        for (int i = 0; i < list.Length; i++)
            if (list[i].width == r.x && list[i].height == r.y) return true;

        return false;
    }

    // ------------------------------------------------------------------ lista de resoluções

    private static bool Fits(Vector2Int r, FullScreenMode mode, Vector2Int monitor)
    {
        if (r.x < MinWidth || r.y < MinHeight) return false;

        if (mode == FullScreenMode.Windowed)
        {
            RectInt work = GetWorkArea(monitor);
            return r.x <= work.width - WindowedChromeWidth && r.y <= work.height - WindowedChromeHeight;
        }

        if (r.x > monitor.x || r.y > monitor.y) return false;

        float monitorAspect = (float)monitor.x / monitor.y;
        float aspect = (float)r.x / r.y;
        if (Mathf.Abs(aspect - monitorAspect) / monitorAspect > AspectTolerance) return false;

        if (mode == FullScreenMode.ExclusiveFullScreen && r != monitor && !IsSupportedByDisplay(r)) return false;

        return true;
    }

    /// <summary>Resoluções que o jogador pode escolher NESTE monitor e NESTE modo, em ordem crescente. Nunca vazia.</summary>
    public static List<Vector2Int> GetAvailableResolutions(FullScreenMode mode)
    {
        Vector2Int monitor = GetMonitorSize();
        List<Vector2Int> list = new List<Vector2Int>();

        for (int i = 0; i < CommonResolutions.Length; i++)
        {
            Vector2Int r = CommonResolutions[i];
            if (!list.Contains(r) && Fits(r, mode, monitor)) list.Add(r);
        }

        // O tamanho nativo do monitor sempre é opção em tela cheia (mesmo que não esteja na lista comum).
        if (mode != FullScreenMode.Windowed && !list.Contains(monitor)) list.Add(monitor);

        if (list.Count == 0)
        {
            // Monitor minúsculo em modo Janela: devolve o maior tamanho que cabe, pra lista nunca ficar vazia.
            RectInt work = GetWorkArea(monitor);
            list.Add(new Vector2Int(
                Mathf.Max(640, work.width - WindowedChromeWidth),
                Mathf.Max(360, work.height - WindowedChromeHeight)));
        }

        list.Sort((a, b) => ((long)a.x * a.y).CompareTo((long)b.x * b.y));
        return list;
    }

    /// <summary>Índice exato de "target" na lista; se não existir, o MAIOR que ainda cabe dentro da área dele.</summary>
    public static int IndexOfClosest(IList<Vector2Int> list, Vector2Int target)
    {
        if (list == null || list.Count == 0) return 0;

        long targetArea = (long)target.x * target.y;
        int best = 0;

        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] == target) return i;
            if ((long)list[i].x * list[i].y <= targetArea) best = i; // lista crescente: fica o maior que cabe
        }

        return best;
    }

    /// <summary>Resolução válida mais próxima (e nunca maior) do que o jogador pediu, pra este modo/monitor.</summary>
    public static Vector2Int ClampResolution(Vector2Int wanted, FullScreenMode mode)
    {
        List<Vector2Int> options = GetAvailableResolutions(mode);
        return options[IndexOfClosest(options, wanted)];
    }

    // ------------------------------------------------------------------ início do jogo

    /// <summary>
    /// Escolhe (primeira execução) ou valida (config salva) a resolução e aplica na tela.
    /// Idempotente: pode ser chamado várias vezes, só roda uma vez.
    /// </summary>
    public static void ApplyAtStartup()
    {
        if (_started) return;
        _started = true;

        SettingsData data = ConfigFileManager.Current;
        Vector2Int monitor = GetMonitorSize();

        FullScreenMode mode;
        Vector2Int res;
        bool needsSave;

        if (!ConfigFileManager.LoadedFromExistingFile)
        {
            // Primeira execução: nativa do monitor, sem borda.
            mode = FullScreenMode.FullScreenWindow;
            res = monitor;
            needsSave = true;
        }
        else
        {
            mode = ModeFromIndex(data.screenIndex);

            Vector2Int wanted = (data.resWidth > 0 && data.resHeight > 0)
                ? new Vector2Int(data.resWidth, data.resHeight)
                : LegacyResolution(data.resIndex);

            res = ClampResolution(wanted, mode);
            needsSave = res != wanted || data.displayVersion < ConfigVersion;
        }

        Store(data, mode, res);
        if (needsSave) ConfigFileManager.Save();

        Debug.Log("[Display] Monitor " + monitor.x + "x" + monitor.y + " -> aplicando " + res.x + "x" + res.y + " (" + mode + ")");

        Apply(mode, res);
        Changed?.Invoke();
    }

    // ------------------------------------------------------------------ mudanças feitas pelo jogador

    /// <summary>Troca a resolução (corrigida se não couber). O CHAMADOR deve chamar ConfigFileManager.Save().</summary>
    public static void SetResolution(Vector2Int res)
    {
        FullScreenMode mode = CurrentMode;
        res = ClampResolution(res, mode);

        Store(ConfigFileManager.Current, mode, res);
        Apply(mode, res);
        Changed?.Invoke();
    }

    /// <summary>
    /// Troca o modo de tela. Se a resolução atual não existir no modo novo (ex.: veio de Janela 1152x648
    /// e foi pra tela cheia), ela é trocada pela mais próxima válida. O CHAMADOR deve chamar ConfigFileManager.Save().
    /// </summary>
    public static void SetMode(FullScreenMode mode)
    {
        Vector2Int res = ClampResolution(CurrentResolution, mode);

        Store(ConfigFileManager.Current, mode, res);
        Apply(mode, res);
        Changed?.Invoke();
    }

    /// <summary>
    /// Chamado pelo DisplayRuntime quando o tamanho da janela muda. Se a janela ficou maior que o
    /// monitor (ex.: arrastada de um monitor grande pra um pequeno), encolhe pra caber.
    /// </summary>
    public static void EnsureWindowFitsDisplay()
    {
#if UNITY_EDITOR
        return; // no Editor o "Screen" é o Game view, que pode ser de qualquer tamanho de propósito.
#else
        if (Screen.fullScreenMode != FullScreenMode.Windowed) return;

        Vector2Int monitor = GetMonitorSize();
        if (Screen.width <= monitor.x && Screen.height <= monitor.y) return;

        Vector2Int fixedRes = ClampResolution(new Vector2Int(Screen.width, Screen.height), FullScreenMode.Windowed);
        Store(ConfigFileManager.Current, FullScreenMode.Windowed, fixedRes);
        Apply(FullScreenMode.Windowed, fixedRes);
        Changed?.Invoke();
#endif
    }

    // ------------------------------------------------------------------ internos

    private static FullScreenMode ModeFromIndex(int index)
    {
        return ScreenModes[Mathf.Clamp(index, 0, ScreenModes.Length - 1)];
    }

    private static Vector2Int LegacyResolution(int index)
    {
        return LegacyResolutions[Mathf.Clamp(index, 0, LegacyResolutions.Length - 1)];
    }

    private static void Store(SettingsData data, FullScreenMode mode, Vector2Int res)
    {
        int modeIndex = Array.IndexOf(ScreenModes, mode);
        data.screenIndex = modeIndex < 0 ? 1 : modeIndex;
        data.resWidth = res.x;
        data.resHeight = res.y;
        data.displayVersion = ConfigVersion;
    }

    private static void Apply(FullScreenMode mode, Vector2Int res)
    {
#if UNITY_EDITOR
        Debug.Log("[Display] (Editor) SetResolution(" + res.x + "x" + res.y + ", " + mode + ") ignorado no Editor. Pra testar tamanhos use SoulBorn > Resolucao > Janela de Testes.");
#else
        if (Screen.fullScreenMode == mode && Screen.width == res.x && Screen.height == res.y) return;
        Screen.SetResolution(res.x, res.y, mode);
#endif
    }
}
