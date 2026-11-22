using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// ============================================================================
// Overlay de debug de resolução. Criado sozinho pelo DisplayRuntime (nada a colocar em cena).
//
//   F10 = liga/desliga      F9 = copia o relatório pra área de transferência (colar numa conversa)
//   F8  = liga/desliga o letterbox (só pra comparar com/sem barras)
//   Argumento de linha de comando "-showres" = já abre ligado (atalho do jogo: ... -showres)
//
// Pra pedir pro seu amigo: "abre o jogo, aperta F10 e tira um print (ou F9 e cola o texto)".
// Mostra o que o jogo ACHA que é a tela (Screen.*, Display.main, DisplayInfo, DPI), a config salva,
// se cabe no monitor, a proporção, a câmera (viewport, ortho, área visível) e os Canvas (escala/tamanho).
// A moldura VERDE mostra a área onde o jogo é desenhado; fora dela são as barras pretas.
// ============================================================================
public class ResolutionDebugOverlay : MonoBehaviour
{
    private const Key ToggleKey = Key.F10;
    private const Key CopyKey = Key.F9;
    private const Key LetterboxKey = Key.F8;

    private static bool _visible;

    /// <summary>Liga/desliga por código (ex.: um botão de debug).</summary>
    public static bool Visible
    {
        get { return _visible; }
        set { _visible = value; }
    }

    private GUIStyle _style;
    private string _report = "";
    private float _nextRefresh;

    private void Awake()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
            if (args[i] == "-showres") _visible = true;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard[ToggleKey].wasPressedThisFrame)
        {
            _visible = !_visible;
            if (_visible) Debug.Log("[Display] Relatório:\n" + BuildReport());
        }

        if (!_visible) return;

        if (keyboard[CopyKey].wasPressedThisFrame)
            GUIUtility.systemCopyBuffer = BuildReport();

        if (keyboard[LetterboxKey].wasPressedThisFrame)
            DisplayRuntime.LetterboxEnabled = !DisplayRuntime.LetterboxEnabled;
    }

    private void OnGUI()
    {
        if (!_visible) return;
        if (Event.current.type != EventType.Repaint) return;

        if (_style == null)
        {
            _style = new GUIStyle(GUI.skin.label);
            _style.fontSize = 14;
            _style.richText = false;
            _style.wordWrap = false;
            _style.normal.textColor = Color.white;
        }

        if (Time.unscaledTime >= _nextRefresh)
        {
            _report = BuildReport();
            _nextRefresh = Time.unscaledTime + 0.25f;
        }

        DrawViewportBorder();

        // Em telas grandes (4K) o texto ficaria minúsculo: escala o painel.
        float scale = Mathf.Max(1f, Screen.height / 900f);
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        Vector2 size = _style.CalcSize(new GUIContent(_report));
        GUI.color = new Color(0f, 0f, 0f, 0.82f);
        GUI.DrawTexture(new Rect(8f, 8f, size.x + 20f, size.y + 14f), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(18f, 14f, size.x + 4f, size.y + 4f), _report, _style);

        GUI.matrix = oldMatrix;
    }

    private static void DrawViewportBorder()
    {
        Rect vr = DisplayRuntime.ViewportRect;
        float x = vr.x * Screen.width;
        float w = vr.width * Screen.width;
        float h = vr.height * Screen.height;
        float y = Screen.height - (vr.y * Screen.height + h); // IMGUI tem o Y invertido

        const float t = 3f;
        GUI.color = Color.green;
        GUI.DrawTexture(new Rect(x, y, w, t), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x, y + h - t, w, t), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x, y, t, h), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x + w - t, y, t, h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    // ------------------------------------------------------------------ relatório

    public static string BuildReport()
    {
        StringBuilder sb = new StringBuilder(1400);

        int sw = Screen.width;
        int sh = Screen.height;
        float aspect = sh > 0 ? (float)sw / sh : 0f;
        Vector2Int monitor = DisplaySettingsManager.GetMonitorSize();

        sb.AppendLine("SOULBORN - DEBUG DE RESOLUCAO    [F10 fecha | F9 copia | F8 letterbox]");
        sb.AppendLine("Screen.width x height : " + sw + " x " + sh + "   aspecto " + aspect.ToString("0.000") + " (" + AspectName(aspect) + ")");

        Resolution current = Screen.currentResolution;
        sb.AppendLine("Screen.currentResolution: " + current.width + " x " + current.height + " @ " + current.refreshRateRatio.value.ToString("0.#") + " Hz");

        if (Display.main != null)
            sb.AppendLine("Display.main sistema : " + Display.main.systemWidth + " x " + Display.main.systemHeight + "   render " + Display.main.renderingWidth + " x " + Display.main.renderingHeight);

        DisplayInfo info = Screen.mainWindowDisplayInfo;
        sb.AppendLine("mainWindowDisplayInfo: " + info.width + " x " + info.height + "   area util " + info.workArea.width + " x " + info.workArea.height + "   " + info.name);
        sb.AppendLine("Monitor usado pelo jogo: " + monitor.x + " x " + monitor.y);
        sb.AppendLine("Modo: " + Screen.fullScreenMode + "   DPI: " + Screen.dpi.ToString("0") + "   VSync: " + QualitySettings.vSyncCount);

        Vector2Int saved = DisplaySettingsManager.CurrentResolution;
        sb.AppendLine("Config salva: " + saved.x + " x " + saved.y + "  " + DisplaySettingsManager.CurrentMode);

        bool fits = sw <= monitor.x && sh <= monitor.y;
        sb.AppendLine("Cabe no monitor: " + (fits ? "SIM" : "NAO  <<<<< PROBLEMA"));

        Rect vr = DisplayRuntime.ViewportRect;
        bool bars = vr.width < 0.9999f || vr.height < 0.9999f;
        sb.AppendLine("Letterbox: " + (DisplayRuntime.LetterboxEnabled ? "ligado" : "DESLIGADO")
            + "   limites " + DisplayRuntime.MinAspect.ToString("0.00") + " a " + DisplayRuntime.MaxAspect.ToString("0.00")
            + "   viewport " + vr.width.ToString("0.000") + " x " + vr.height.ToString("0.000") + (bars ? "  (COM barras)" : "  (sem barras)"));

        Camera cam = FindGameCamera();
        if (cam != null)
        {
            string line = "Camera '" + cam.name + "': aspecto " + cam.aspect.ToString("0.000") + "   " + cam.pixelWidth + " x " + cam.pixelHeight + " px";
            if (cam.orthographic)
            {
                float height = cam.orthographicSize * 2f;
                line += "   ortho " + cam.orthographicSize.ToString("0.##") + "  ve " + (height * cam.aspect).ToString("0.#") + " x " + height.ToString("0.#") + " un.";
            }
            sb.AppendLine(line);
        }
        else
        {
            sb.AppendLine("Camera: nenhuma ativa");
        }

        Canvas[] canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        int shown = 0;
        for (int i = 0; i < canvases.Length && shown < 8; i++)
        {
            Canvas c = canvases[i];
            if (c == null || !c.isRootCanvas) continue;

            string size = "";
            RectTransform rt = c.transform as RectTransform;
            if (rt != null) size = rt.rect.width.ToString("0") + "x" + rt.rect.height.ToString("0");

            string scalerText = "sem scaler";
            CanvasScaler scaler = c.GetComponent<CanvasScaler>();
            if (scaler != null)
                scalerText = scaler.uiScaleMode + " " + scaler.referenceResolution.x.ToString("0") + "x" + scaler.referenceResolution.y.ToString("0") + " " + scaler.screenMatchMode;

            sb.AppendLine(" Canvas '" + c.name + "' " + c.renderMode + "  escala " + c.scaleFactor.ToString("0.###") + "  area " + size + "  [" + scalerText + "]");
            shown++;
        }

        sb.AppendLine("Unity " + Application.unityVersion + " | " + Application.platform + " | " + SystemInfo.graphicsDeviceName + " | build " + Application.version);
        return sb.ToString();
    }

    private static Camera FindGameCamera()
    {
        Camera main = Camera.main;
        if (main != null) return main;

        Camera[] all = Camera.allCameras;
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != null && !all[i].name.StartsWith("[Letterbox"))
                return all[i];
        }

        return null;
    }

    private static string AspectName(float aspect)
    {
        if (aspect <= 0f) return "?";

        string[] names = { "5:4", "4:3", "3:2", "16:10", "16:9", "21:9", "32:9" };
        float[] values = { 5f / 4f, 4f / 3f, 3f / 2f, 16f / 10f, 16f / 9f, 21f / 9f, 32f / 9f };

        for (int i = 0; i < values.Length; i++)
            if (Mathf.Abs(aspect - values[i]) / values[i] < 0.015f) return names[i];

        return "fora do padrao";
    }
}
