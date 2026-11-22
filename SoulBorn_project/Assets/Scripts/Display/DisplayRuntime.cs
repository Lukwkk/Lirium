using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// ============================================================================
// DisplayRuntime — roda sozinho (nenhum objeto de cena necessário).
//
// Nasce antes da primeira cena ([RuntimeInitializeOnLoadMethod]), vira DontDestroyOnLoad e:
//
//  1) Chama DisplaySettingsManager.ApplyAtStartup() (resolução nativa / config validada).
//  2) A cada cena carregada, garante que TODO Canvas (Overlay ou Camera) use
//     "Scale With Screen Size", referência 1920x1080, Screen Match Mode = Expand
//     (a área de 1920x1080 sempre aparece INTEIRA, sobra espaço só num dos lados).
//     Em 1920x1080 o resultado é idêntico ao de antes. Rede de segurança pra Canvas novos.
//  3) Letterbox/pillarbox: se a tela for mais "quadrada" que MinAspect ou mais "larga" que
//     MaxAspect, o jogo é desenhado numa área com a proporção-limite e o resto fica preto
//     (nunca estica). Entre MinAspect e MaxAspect (ex.: 16:10, 16:9, 21:9) não há barras.
//  4) Em telas pequenas (Canvas reduzido, tipo 768p), eleva o tamanho MÍNIMO de textos com
//     Auto Size pra um mínimo legível. Em 1080p ou mais, nada muda.
//  5) Se a janela passar do tamanho do monitor, encolhe.
//
// Ajustes rápidos: os campos estáticos abaixo (MinAspect, MaxAspect, LetterboxEnabled...).
// Ex.: pra travar o enquadramento SEMPRE em 16:9 exato, MinAspect = MaxAspect = 16f/9f.
// ============================================================================
public class DisplayRuntime : MonoBehaviour
{
    public static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);

    /// <summary>Proporção mínima (largura/altura). Mais "quadrada" que isso => barras em cima/embaixo.</summary>
    public static float MinAspect = 16f / 10f;

    /// <summary>Proporção máxima. Mais larga que isso => barras nas laterais. 3440x1440 (2,39) e 2560x1080 (2,37) passam.</summary>
    public static float MaxAspect = 2.4f;

    public static bool LetterboxEnabled = true;

    /// <summary>Força Scale With Screen Size / 1920x1080 / Expand em todo Canvas (menos os com CanvasScalerOptOut).</summary>
    public static bool ForceCanvasScalers = true;

    /// <summary>Tamanho mínimo de texto (em pixels reais da tela) pra textos com Auto Size.</summary>
    public const float MinReadablePixels = 16f;

    /// <summary>Área (0..1) da tela onde o jogo é desenhado. (0,0,1,1) = tela toda, sem barras.</summary>
    public static Rect ViewportRect { get; private set; } = new Rect(0f, 0f, 1f, 1f);

    private static DisplayRuntime _instance;

    private Camera _background;
    private int _lastWidth = -1;
    private int _lastHeight = -1;
    private FullScreenMode _lastMode;
    private int _lastCameraCount = -1;
    private bool _lastLetterbox = true;
    private int _fontFixCountdown;
    private float _nextWindowCheck;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _instance = null;
        ViewportRect = new Rect(0f, 0f, 1f, 1f);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        if (_instance != null) return;

        DisplaySettingsManager.ApplyAtStartup();

        GameObject go = new GameObject("[DisplayRuntime]");
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<DisplayRuntime>();
        go.AddComponent<ResolutionDebugOverlay>();
    }

    private void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (_instance == this) _instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FixCanvasScalers();
        RefreshViewport();
        _fontFixCountdown = 3; // espera os CanvasScalers calcularem a escala antes de olhar as fontes
    }

    private void LateUpdate()
    {
        bool changed =
            Screen.width != _lastWidth ||
            Screen.height != _lastHeight ||
            Screen.fullScreenMode != _lastMode ||
            Camera.allCamerasCount != _lastCameraCount ||
            LetterboxEnabled != _lastLetterbox;

        if (changed)
        {
            bool sizeChanged = Screen.width != _lastWidth || Screen.height != _lastHeight;
            RefreshViewport();
            if (sizeChanged) _fontFixCountdown = 3;
        }

        if (_fontFixCountdown > 0 && --_fontFixCountdown == 0)
            FixSmallFonts();

        if (Time.unscaledTime >= _nextWindowCheck)
        {
            _nextWindowCheck = Time.unscaledTime + 0.5f;
            DisplaySettingsManager.EnsureWindowFitsDisplay();
        }
    }

    // ------------------------------------------------------------------ letterbox / pillarbox

    /// <summary>Área da tela (0..1) usada pro jogo, dado o tamanho da tela. Pública pra testes/debug.</summary>
    public static Rect ComputeViewport(int screenWidth, int screenHeight)
    {
        if (!LetterboxEnabled || screenWidth <= 0 || screenHeight <= 0)
            return new Rect(0f, 0f, 1f, 1f);

        float aspect = (float)screenWidth / screenHeight;
        const float eps = 0.002f;

        if (aspect < MinAspect - eps)
        {
            // Tela mais "quadrada" que o mínimo: barras em cima e embaixo.
            int viewHeight = Mathf.Min(screenHeight, Mathf.RoundToInt(screenWidth / MinAspect));
            int offsetY = (screenHeight - viewHeight) / 2;
            return new Rect(0f, (float)offsetY / screenHeight, 1f, (float)viewHeight / screenHeight);
        }

        if (aspect > MaxAspect + eps)
        {
            // Tela mais larga que o máximo: barras nas laterais.
            int viewWidth = Mathf.Min(screenWidth, Mathf.RoundToInt(screenHeight * MaxAspect));
            int offsetX = (screenWidth - viewWidth) / 2;
            return new Rect((float)offsetX / screenWidth, 0f, (float)viewWidth / screenWidth, 1f);
        }

        return new Rect(0f, 0f, 1f, 1f);
    }

    private void RefreshViewport()
    {
        Rect rect = ComputeViewport(Screen.width, Screen.height);
        ViewportRect = rect;

        bool needsBars = rect.width < 0.9999f || rect.height < 0.9999f;
        EnsureBackgroundCamera(needsBars);

        Camera[] cameras = Camera.allCameras;
        for (int i = 0; i < cameras.Length; i++)
        {
            Camera cam = cameras[i];
            if (cam == null || cam == _background) continue;
            if (cam.targetTexture != null) continue;         // câmera de render texture não é a da tela
            if (cam.cameraType != CameraType.Game) continue; // ignora câmeras do Editor/preview
            cam.rect = rect;
        }

        _lastWidth = Screen.width;
        _lastHeight = Screen.height;
        _lastMode = Screen.fullScreenMode;
        _lastLetterbox = LetterboxEnabled;
        _lastCameraCount = Camera.allCamerasCount;
    }

    // Câmera que só pinta a tela toda de PRETO (renderiza primeiro). Só fica ligada quando há barras.
    // Sem ela, a área fora do viewport ficaria com lixo/frame antigo (o clear da câmera só vale dentro do rect dela).
    private void EnsureBackgroundCamera(bool needed)
    {
        if (needed && _background == null)
        {
            GameObject go = new GameObject("[LetterboxBackground]");
            go.transform.SetParent(transform, false);

            _background = go.AddComponent<Camera>();
            _background.clearFlags = CameraClearFlags.SolidColor;
            _background.backgroundColor = Color.black;
            _background.cullingMask = 0;
            _background.orthographic = true;
            _background.depth = -1000f;
            _background.rect = new Rect(0f, 0f, 1f, 1f);
            _background.allowHDR = false;
            _background.allowMSAA = false;
            _background.useOcclusionCulling = false;
        }

        if (_background != null) _background.enabled = needed;
    }

    // ------------------------------------------------------------------ Canvas

    private static void FixCanvasScalers()
    {
        if (!ForceCanvasScalers) return;

        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas canvas = canvases[i];
            if (canvas == null) continue;

            // Canvas aninhado (dentro de outro Canvas) herda a escala do raiz e não tem Canvas Scaler.
            Transform parent = canvas.transform.parent;
            if (parent != null && parent.GetComponentInParent<Canvas>(true) != null) continue;

            if (canvas.renderMode == RenderMode.WorldSpace) continue;
            if (canvas.GetComponent<CanvasScalerOptOut>() != null) continue;

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }
    }

    // ------------------------------------------------------------------ fontes

    // Só mexe quando a escala do Canvas é < 1 (tela menor que 1920x1080): sobe o MÍNIMO do Auto Size
    // pra o texto não ficar abaixo de MinReadablePixels na tela. Em 1080p ou mais nada muda.
    private static void FixSmallFonts()
    {
        TextMeshProUGUI[] texts = FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < texts.Length; i++)
        {
            TextMeshProUGUI text = texts[i];
            if (text == null || !text.enableAutoSizing) continue;

            Canvas canvas = text.canvas;
            if (canvas == null || canvas.renderMode == RenderMode.WorldSpace) continue;

            float scale = canvas.rootCanvas.scaleFactor;
            if (scale <= 0f || scale >= 1f) continue;

            float minReference = Mathf.Min(Mathf.Ceil(MinReadablePixels / scale), text.fontSizeMax);
            if (text.fontSizeMin < minReference) text.fontSizeMin = minReference;
        }
    }
}
