using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

// ============================================================================
// CAIXA DE DICA DE CONTROLES — CONTROLADOR (um por cena de gameplay)
//
// Fica no GameObject raiz "HintCanvas" (Canvas Screen Space - Camera, Order 6).
// Recebe pedidos das HintZone, mostra "Aperte [F] para interagir" com keycaps,
// conta o tempo, detecta se o jogador fez a ação pedida e some sozinho.
//
// REGRAS DESTE SISTEMA
//  - NÃO bloqueia nada: não mexe em Time.timeScale, não captura input, não usa
//    Selectable/EventSystem. Só LÊ o input (KeybindManager / Input System).
//  - Esconde por CanvasGroup (alpha / interactable / blocksRaycasts). Nenhum
//    SetActive no painel; o Awake deixa tudo escondido de qualquer jeito.
//  - Sem DontDestroyOnLoad: nasce e morre com a cena de gameplay.
//  - Singleton duplicado: Destroy(this) (só o componente).
//  - Timer com Time.deltaTime (para com o jogo pausado); fade com unscaledDeltaTime.
//
// ESCONDE (e pausa o timer) enquanto: menu aberto, diálogo ativo, introdução
// de capítulo tocando ou Time.timeScale == 0. Quando isso termina, a dica
// reaparece de onde parou (se o jogador ainda estiver na zona e não tiver cumprido).
// ============================================================================
[DisallowMultipleComponent]
[RequireComponent(typeof(Canvas))]
public class HintBoxController : MonoBehaviour
{
    public static HintBoxController Instance { get; private set; }

    private enum State { Hidden, FadingIn, Visible, FadingOut }

    private class Keycap
    {
        public GameObject go;
        public TMP_Text label;
    }

    private const string Token = "{key}";

    [Header("Referências (obrigatórias)")]
    [Tooltip("CanvasGroup do objeto 'HintBox' (a caixa em si). Só o alpha dele é animado.")]
    [SerializeField] private CanvasGroup boxGroup;

    [Tooltip("Texto ANTES dos keycaps (ex: 'Aperte'). Filho direto de HintBox.")]
    [SerializeField] private TMP_Text textBefore;

    [Tooltip("Texto DEPOIS dos keycaps (ex: 'para interagir'). Filho direto de HintBox.")]
    [SerializeField] private TMP_Text textAfter;

    [Tooltip("Modelo de keycap (fica DESATIVADO, filho direto de HintBox, e tem um TextMeshPro filho). É clonado uma vez por tecla.")]
    [SerializeField] private RectTransform keycapTemplate;

    [Header("Posição")]
    [Tooltip("Canto/lado da tela onde a caixa fica. Padrão: parte de baixo, centralizada.")]
    [SerializeField] private HintScreenAnchor anchor = HintScreenAnchor.BottomCenter;

    [Tooltip("Distância da borda da tela em pixels da resolução de referência (1920x1080). Sempre empurra a caixa PARA DENTRO da tela.")]
    [SerializeField] private Vector2 margin = new Vector2(0f, 90f);

    [Header("Fade (tempo real, funciona com o jogo pausado)")]
    [SerializeField, Min(0.01f)] private float fadeInSeconds = 0.25f;
    [SerializeField, Min(0.01f)] private float fadeOutSeconds = 0.25f;

    [Header("Detecção da ação")]
    [Tooltip("Mover: por quanto tempo o jogador precisa andar (contínuo) pra contar como 'fez a ação'.")]
    [SerializeField, Min(0.05f)] private float moveHoldSeconds = 0.3f;

    [Tooltip("Mover no controle: o analógico esquerdo passa disso pra contar como andando.")]
    [SerializeField, Range(0.1f, 0.9f)] private float stickDeadzone = 0.4f;

    [Tooltip("Espera antes de a dica reaparecer depois de um diálogo/menu que a escondeu.")]
    [SerializeField, Min(0f)] private float resumeDelaySeconds = 0.2f;

    [Header("Integração")]
    [Tooltip("Esconde a dica enquanto a introdução do capítulo (ChapterEntryPoint.IsPlayingIntro) está tocando — o player está travado nela.")]
    [SerializeField] private bool hideDuringChapterIntro = true;

    [SerializeField] private bool verboseLogging = false;

    // ---------------------------------------------------------------- estado
    private Canvas canvas;
    private RectTransform boxRect;
    private bool refsOk;

    private State state = State.Hidden;
    private HintZone active;              // zona cuja dica está na tela (ou esperando pra aparecer)
    private float delayRemaining;
    private float elapsed;                // tempo "visível" acumulado (para com menu/diálogo)
    private bool pendingComplete;         // ação já feita, esperando o tempo mínimo na tela
    private bool shownThisVisit;
    private float moveHeld;

    private readonly List<HintZone> inside = new List<HintZone>();
    private readonly HashSet<string> doneIds = new HashSet<string>();
    private readonly HashSet<HintZone> doneAnonymous = new HashSet<HintZone>();

    // Estado "do fim do frame anterior": o input deste frame é julgado pelo que o
    // jogador VIA quando apertou, e não pela ordem em que os Update rodam.
    private bool menuWasOpenLastFrame;
    private bool suppressedLastFrame;
    private bool menuOpenEdge;            // o menu abriu no fim do frame anterior (o Update dele rodou DEPOIS do nosso)
    private bool menuEdgeHandledInUpdate;

    // Último dispositivo usado (teclado x controle) e conteúdo montado.
    private bool usingPad;
    private bool stickWasActive;
    private bool builtWithPad;
    private bool contentDirty;

    private bool locSubscribed;
    private bool keybindSubscribed;
    private bool warnedNoLocalization;

    private TMP_Text keycapLabelTemplate;
    private readonly List<Keycap> keycaps = new List<Keycap>();
    private readonly List<string> labelBuffer = new List<string>();

    public bool IsVisible => state != State.Hidden;

    private void Log(string msg)
    {
        if (verboseLogging) Debug.Log($"[HintBoxController] {msg}");
    }

    // =========================================================== ciclo de vida
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[HintBoxController] Já existe uma instância — removendo este componente duplicado.");
            Destroy(this); // só o componente, nunca o GameObject
            return;
        }
        Instance = this;

        canvas = GetComponent<Canvas>();
        refsOk = ValidateReferences();
        if (!refsOk) return;

        boxRect = (RectTransform)boxGroup.transform;
        keycapLabelTemplate = keycapTemplate.GetComponentInChildren<TMP_Text>(true);

        // Tudo escondido e "invisível" pro mouse/teclado, não importa como foi salvo no Editor.
        boxGroup.alpha = 0f;
        boxGroup.interactable = false;
        boxGroup.blocksRaycasts = false;
        keycapTemplate.gameObject.SetActive(false); // é só um modelo

        DisableRaycastTargets();
        CheckNoSelectables();
        CheckCanvasSettings();
        ApplyPlacement();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();
        if (Instance == this) Instance = null;
    }

    private bool ValidateReferences()
    {
        bool ok = true;

        if (boxGroup == null) { Debug.LogError($"[HintBoxController] '{name}': campo 'Box Group' não foi configurado no Inspector.", this); ok = false; }
        if (textBefore == null) { Debug.LogError($"[HintBoxController] '{name}': campo 'Text Before' não foi configurado no Inspector.", this); ok = false; }
        if (textAfter == null) { Debug.LogError($"[HintBoxController] '{name}': campo 'Text After' não foi configurado no Inspector.", this); ok = false; }
        if (keycapTemplate == null) { Debug.LogError($"[HintBoxController] '{name}': campo 'Keycap Template' não foi configurado no Inspector.", this); ok = false; }
        if (!ok) return false;

        if (keycapTemplate.GetComponentInChildren<TMP_Text>(true) == null)
        {
            Debug.LogError($"[HintBoxController] '{name}': o 'Keycap Template' ({keycapTemplate.name}) precisa ter um TextMeshPro filho (o rótulo da tecla).", this);
            ok = false;
        }

        Transform box = boxGroup.transform;
        if (textBefore.transform.parent != box || textAfter.transform.parent != box || keycapTemplate.parent != box)
        {
            Debug.LogError($"[HintBoxController] '{name}': 'Text Before', 'Text After' e 'Keycap Template' precisam ser filhos DIRETOS de '{box.name}' (o Box Group).", this);
            ok = false;
        }

        return ok;
    }

    private void DisableRaycastTargets()
    {
        // A caixa nunca pode receber clique nem foco.
        foreach (Graphic g in GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = false;
    }

    private void CheckNoSelectables()
    {
        foreach (Selectable s in GetComponentsInChildren<Selectable>(true))
            Debug.LogError($"[HintBoxController] '{s.name}' tem um {s.GetType().Name} dentro do HintCanvas. " +
                           "Remova: um Selectable aqui rouba a navegação por teclado do menu.", s);
    }

    private void CheckCanvasSettings()
    {
        if (canvas.renderMode != RenderMode.ScreenSpaceCamera)
            Debug.LogWarning($"[HintBoxController] '{name}': o Canvas deveria estar em 'Screen Space - Camera' (igual ao menu).", this);
        else if (canvas.worldCamera == null)
            Debug.LogError($"[HintBoxController] '{name}': o Canvas está sem 'Render Camera'. Arraste a Main Camera (a mesma do Canvas do Menu).", this);

        if (canvas.sortingOrder <= 5 || canvas.sortingOrder >= 7)
            Debug.LogWarning($"[HintBoxController] '{name}': Sort Order = {canvas.sortingOrder}. O esperado é 6 (entre o diálogo = 5 e o menu = 7).", this);
    }

    private void ApplyPlacement()
    {
        float ax = 0.5f, ay = 0f;      // âncora = pivot (a caixa cresce pra dentro da tela)
        float sx = 0f, sy = 1f;        // sinal da margem
        switch (anchor)
        {
            case HintScreenAnchor.BottomCenter: ax = 0.5f; ay = 0f; sx = 0f; sy = 1f; break;
            case HintScreenAnchor.BottomLeft: ax = 0f; ay = 0f; sx = 1f; sy = 1f; break;
            case HintScreenAnchor.BottomRight: ax = 1f; ay = 0f; sx = -1f; sy = 1f; break;
            case HintScreenAnchor.TopCenter: ax = 0.5f; ay = 1f; sx = 0f; sy = -1f; break;
            case HintScreenAnchor.TopLeft: ax = 0f; ay = 1f; sx = 1f; sy = -1f; break;
            case HintScreenAnchor.TopRight: ax = 1f; ay = 1f; sx = -1f; sy = -1f; break;
            case HintScreenAnchor.MiddleCenter: ax = 0.5f; ay = 0.5f; sx = 1f; sy = 1f; break;
        }

        Vector2 a = new Vector2(ax, ay);
        boxRect.anchorMin = a;
        boxRect.anchorMax = a;
        boxRect.pivot = a;
        boxRect.anchoredPosition = new Vector2(margin.x * (sx == 0f ? 1f : sx), margin.y * sy);
    }

    // ============================================================ API das zonas
    public void ZoneEntered(HintZone zone)
    {
        if (!refsOk || zone == null) return;

        if (!inside.Contains(zone)) inside.Add(zone);
        if (zone == active) return;
        if (IsDone(zone))
        {
            Log($"'{zone.name}' ignorada: dica '{zone.HintId}' já cumprida.");
            return;
        }

        Request(zone);
    }

    public void ZoneExited(HintZone zone)
    {
        if (!refsOk || zone == null) return;

        inside.Remove(zone);
        if (zone != active) return;
        if (!zone.HideOnExit) return; // fica até o tempo acabar / ação cumprida

        if (zone.RepeatMode == HintRepeatMode.OnlyOnce && shownThisVisit)
            MarkDone(zone);

        HintZone next = PickNextInside(zone);
        if (next != null) Request(next);
        else ClearActive();
    }

    private HintZone PickNextInside(HintZone except)
    {
        for (int i = inside.Count - 1; i >= 0; i--)
        {
            HintZone z = inside[i];
            if (z == null) { inside.RemoveAt(i); continue; }
            if (z != except && !IsDone(z)) return z;
        }
        return null;
    }

    private void Request(HintZone zone)
    {
        bool wasShowing = state == State.FadingIn || state == State.Visible;

        active = zone;
        elapsed = 0f;
        pendingComplete = false;
        shownThisVisit = wasShowing; // se já havia uma dica na tela, ela só foi trocada de conteúdo
        moveHeld = 0f;
        delayRemaining = wasShowing ? 0f : zone.DelayBeforeShow;
        contentDirty = true;

        if (zone.Action == HintAction.Custom) zone.CustomActionIsValid(); // valida (e loga) uma vez

        Log($"Pedido da zona '{zone.name}' (id '{zone.HintId}', ação {zone.Action}).");
    }

    // =============================================================== Update
    private void Update()
    {
        if (!refsOk) return;

        EnsureSubscriptions();
        TrackLastInput();

        bool menuOpen = IsMenuOpen();
        bool suppressed = ComputeSuppressed(menuOpen);
        // "O menu abriu": vale tanto se o Update do MenuFadeController rodou antes do nosso (vemos na hora)
        // quanto depois (vemos no frame seguinte, via menuOpenEdge). Assim não depende da ordem dos Update.
        bool openedNow = menuOpen && !menuWasOpenLastFrame;
        bool menuJustOpened = openedNow || menuOpenEdge;
        menuOpenEdge = false;
        if (openedNow) menuEdgeHandledInUpdate = true;

        bool inputAllowed = !suppressedLastFrame;

        bool showing = state == State.FadingIn || state == State.Visible;

        // A zona ativa foi destruída/desativada.
        if (showing && active == null)
        {
            state = State.FadingOut;
            showing = false;
        }

        // Escondida, mas com uma dica esperando a vez.
        if (state == State.Hidden && active != null && !suppressed)
        {
            delayRemaining -= Time.deltaTime;
            if (delayRemaining <= 0f)
            {
                BeginShow();
                showing = true;
            }
        }

        if (showing && active != null)
            TickActive(suppressed, inputAllowed, menuJustOpened);

        // Mudou o dispositivo (teclado <-> controle) ou o controle sumiu: refaz os keycaps.
        if ((state == State.FadingIn || state == State.Visible) && builtWithPad != ShouldShowPad())
            contentDirty = true;

        if (contentDirty && active != null && (state == State.FadingIn || state == State.Visible))
            BuildContent();

        UpdateFade();
    }

    private void LateUpdate()
    {
        if (!refsOk) return;

        // Guarda "como o frame terminou" pra julgar o input do próximo frame.
        bool menuNow = IsMenuOpen();
        if (menuNow && !menuWasOpenLastFrame && !menuEdgeHandledInUpdate)
            menuOpenEdge = true;
        menuEdgeHandledInUpdate = false;

        menuWasOpenLastFrame = menuNow;
        suppressedLastFrame = ComputeSuppressed(menuNow);
    }

    private void BeginShow()
    {
        state = State.FadingIn;
        shownThisVisit = true;
        contentDirty = true;
        moveHeld = 0f;
        Log($"Mostrando dica '{active.name}'.");
    }

    private void TickActive(bool suppressed, bool inputAllowed, bool menuJustOpened)
    {
        HintZone z = active;

        if (!suppressed) elapsed += Time.deltaTime; // Time.deltaTime de propósito: para junto com o jogo

        if (!pendingComplete && CheckActionDone(z, inputAllowed, menuJustOpened))
            pendingComplete = true;

        if (pendingComplete && (suppressed || z.Action == HintAction.OpenMenu || elapsed >= z.MinVisibleSeconds))
        {
            CompleteActive();
        }
        else if (suppressed)
        {
            // Menu/diálogo por cima: some agora, mas a dica continua "ativa" e volta depois.
            state = State.FadingOut;
            delayRemaining = resumeDelaySeconds;
            Log("Escondida (menu/diálogo/intro/pausa).");
        }
        else if (elapsed >= z.VisibleSeconds)
        {
            ExpireActive();
        }
    }

    private void CompleteActive()
    {
        HintZone z = active;
        Log($"Ação cumprida: '{z.name}'.");
        if (z.RepeatMode != HintRepeatMode.Always) MarkDone(z);
        ClearActive();
    }

    private void ExpireActive()
    {
        HintZone z = active;
        Log($"Tempo acabou: '{z.name}'.");
        if (z.RepeatMode == HintRepeatMode.OnlyOnce) MarkDone(z);
        ClearActive();
    }

    private void ClearActive()
    {
        active = null;
        pendingComplete = false;
        elapsed = 0f;
        moveHeld = 0f;
        if (state == State.FadingIn || state == State.Visible)
            state = State.FadingOut;
    }

    private void UpdateFade()
    {
        // Reafirma a cada frame: a caixa nunca recebe clique nem foco.
        boxGroup.interactable = false;
        boxGroup.blocksRaycasts = false;

        bool wantVisible = state == State.FadingIn || state == State.Visible;
        float target = wantVisible ? 1f : 0f;
        float duration = wantVisible ? fadeInSeconds : fadeOutSeconds;

        if (!Mathf.Approximately(boxGroup.alpha, target))
            boxGroup.alpha = Mathf.MoveTowards(boxGroup.alpha, target, Time.unscaledDeltaTime / duration); // fade em tempo real

        if (state == State.FadingIn && boxGroup.alpha >= 1f) state = State.Visible;
        else if (state == State.FadingOut && boxGroup.alpha <= 0f) state = State.Hidden;
    }

    // ==================================================== supressão (menu etc.)
    private static bool IsMenuOpen()
    {
        return MenuFadeController.Instance != null && MenuFadeController.Instance.IsOpen;
    }

    private bool ComputeSuppressed(bool menuOpen)
    {
        if (menuOpen) return true;
        if (Time.timeScale <= 0f) return true; // qualquer pausa (o menu deixa timeScale=0 até o fim do fade)
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return true;
        if (hideDuringChapterIntro && ChapterEntryPoint.IsPlayingIntro) return true;
        return false;
    }

    // ============================================================ detecção da ação
    private bool CheckActionDone(HintZone z, bool inputAllowed, bool menuJustOpened)
    {
        // Abrir o menu: conta quando ele REALMENTE abre (se estiver bloqueado, não abre e não conta).
        if (z.Action == HintAction.OpenMenu)
            return menuJustOpened;

        // Só conta com o menu fechado, sem diálogo etc. (julgado pelo fim do frame anterior).
        if (!inputAllowed)
        {
            moveHeld = 0f;
            return false;
        }

        KeybindManager km = KeybindManager.Instance;
        Gamepad pad = Gamepad.current;

        if (z.Action == HintAction.Move)
        {
            bool moving = km != null
                && (km.IsPressed("Up") || km.IsPressed("Down") || km.IsPressed("Left") || km.IsPressed("Right"));

            if (!moving && pad != null)
                moving = pad.leftStick.ReadValue().sqrMagnitude >= stickDeadzone * stickDeadzone;

            moveHeld = moving ? moveHeld + Time.deltaTime : 0f;
            return moveHeld >= moveHoldSeconds;
        }

        // Interagir / Custom: apertou a tecla (KeybindManager) ou o botão do controle.
        string actionName = z.Action == HintAction.Interact ? "Interact" : z.CustomActionName;

        if (z.Action == HintAction.Custom && !z.CustomActionIsValid())
            return false;

        if (km != null && !string.IsNullOrEmpty(actionName) && km.WasPressedThisFrame(actionName))
            return true;

        if (pad != null && z.GamepadButton != HintPadButton.None)
        {
            ButtonControl b = HintLabels.GetPadButton(pad, z.GamepadButton);
            if (b != null && b.wasPressedThisFrame) return true;
        }

        return false;
    }

    // ===================================================== teclado x controle
    private bool ShouldShowPad()
    {
        return usingPad && Gamepad.current != null;
    }

    private void TrackLastInput()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.anyKey.wasPressedThisFrame)
            SetPadMode(false);

        Gamepad pad = Gamepad.current;
        if (pad == null)
        {
            stickWasActive = false;
            return;
        }

        bool stickNow = pad.leftStick.ReadValue().sqrMagnitude > 0.36f;
        bool padActivity = stickNow && !stickWasActive; // só a "virada" (analógico solto/com drift não vira o modo toda hora)
        stickWasActive = stickNow;

        if (!padActivity) padActivity = AnyPadButtonPressed(pad);
        if (padActivity) SetPadMode(true);
    }

    private static bool AnyPadButtonPressed(Gamepad pad)
    {
        return pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame
            || pad.buttonWest.wasPressedThisFrame || pad.buttonNorth.wasPressedThisFrame
            || pad.startButton.wasPressedThisFrame || pad.selectButton.wasPressedThisFrame
            || pad.leftShoulder.wasPressedThisFrame || pad.rightShoulder.wasPressedThisFrame
            || pad.leftTrigger.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame
            || pad.dpad.up.wasPressedThisFrame || pad.dpad.down.wasPressedThisFrame
            || pad.dpad.left.wasPressedThisFrame || pad.dpad.right.wasPressedThisFrame;
    }

    private void SetPadMode(bool value)
    {
        if (usingPad == value) return;
        usingPad = value;
        contentDirty = true;
    }

    // ====================================================== conteúdo (texto + keycaps)
    private void BuildContent()
    {
        contentDirty = false;
        HintZone z = active;
        if (z == null) return;

        bool usePad = ShouldShowPad();
        builtWithPad = usePad;

        HintLabels.Fill(labelBuffer, z.Action, z.CustomActionName, z.GamepadButton, usePad, z);

        string before, after;
        SplitTemplate(ResolveTemplate(z), z, out before, out after);

        textBefore.text = before;
        textBefore.gameObject.SetActive(before.Length > 0);
        textAfter.text = after;
        textAfter.gameObject.SetActive(after.Length > 0);

        for (int i = 0; i < labelBuffer.Count; i++)
        {
            Keycap kc = GetKeycap(i);
            kc.label.text = labelBuffer[i];
            kc.go.SetActive(true);
        }
        for (int i = labelBuffer.Count; i < keycaps.Count; i++)
            keycaps[i].go.SetActive(false);

        // Ordem final dos irmãos: TextBefore, keycaps..., TextAfter.
        textBefore.transform.SetAsFirstSibling();
        for (int i = 0; i < labelBuffer.Count; i++)
            keycaps[i].go.transform.SetAsLastSibling();
        textAfter.transform.SetAsLastSibling();

        LayoutRebuilder.ForceRebuildLayoutImmediate(boxRect);
    }

    private Keycap GetKeycap(int index)
    {
        while (keycaps.Count <= index)
        {
            GameObject go = Instantiate(keycapTemplate.gameObject, keycapTemplate.parent);
            go.name = "HintKeycap_" + keycaps.Count;
            keycaps.Add(new Keycap { go = go, label = go.GetComponentInChildren<TMP_Text>(true) });
        }
        return keycaps[index];
    }

    private string ResolveTemplate(HintZone z)
    {
        string key = z.TextKeyOverride;
        if (string.IsNullOrEmpty(key))
        {
            switch (z.Action)
            {
                case HintAction.Move: key = "hints.move"; break;
                case HintAction.Interact: key = "hints.interact"; break;
                case HintAction.OpenMenu: key = "hints.open_menu"; break;
                default: key = "hints.generic"; break;
            }
        }

        if (LocalizationManager.Instance == null)
        {
            if (!warnedNoLocalization)
            {
                warnedNoLocalization = true;
                Debug.LogError("[HintBoxController] LocalizationManager.Instance não existe — mostrando só as teclas, sem texto. " +
                               "Comece o jogo pela cena Startup/StartMenu (o LocalizationManager vem de lá).", this);
            }
            return Token;
        }

        return LocalizationManager.Instance.GetText(key);
    }

    private static void SplitTemplate(string template, HintZone z, out string before, out string after)
    {
        int index = string.IsNullOrEmpty(template) ? -1 : template.IndexOf(Token, System.StringComparison.Ordinal);
        if (index < 0)
        {
            Debug.LogWarning($"[HintBoxController] O texto da dica '{z.name}' não tem o marcador {Token}: os keycaps vão no fim. Texto: '{template}'", z);
            before = template == null ? "" : template.Trim();
            after = "";
            return;
        }

        before = template.Substring(0, index).Trim();
        after = template.Substring(index + Token.Length).Trim();
    }

    // ===================================================== "já cumprida" (sessão + save)
    private bool IsDone(HintZone z)
    {
        if (string.IsNullOrEmpty(z.HintId))
            return doneAnonymous.Contains(z);

        if (doneIds.Contains(z.HintId)) return true;

        if (z.RememberInSave && GameSaveManager.Instance != null
            && GameSaveManager.Instance.TemFlag(HintZone.FlagPrefix + z.HintId))
        {
            doneIds.Add(z.HintId);
            return true;
        }
        return false;
    }

    private void MarkDone(HintZone z)
    {
        if (z == null) return;

        if (string.IsNullOrEmpty(z.HintId))
        {
            doneAnonymous.Add(z);
            return;
        }

        doneIds.Add(z.HintId);

        if (z.RememberInSave && GameSaveManager.Instance != null)
        {
            GameSaveManager.Instance.DefinirFlag(HintZone.FlagPrefix + z.HintId); // só em memória até o próximo save

            if (z.SaveToDiskOnComplete && GameSaveManager.Instance.CurrentSave != null)
                GameSaveManager.Instance.SaveCurrent(false);
        }
    }

    // ================================================== eventos (idioma / teclas)
    private void EnsureSubscriptions()
    {
        if (!locSubscribed && LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += MarkContentDirty;
            locSubscribed = true;
        }

        if (!keybindSubscribed && KeybindManager.Instance != null)
        {
            KeybindManager.Instance.OnKeybindChanged += OnKeybindChanged;
            keybindSubscribed = true;
        }
    }

    private void Unsubscribe()
    {
        if (locSubscribed && LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= MarkContentDirty;
        locSubscribed = false;

        if (keybindSubscribed && KeybindManager.Instance != null)
            KeybindManager.Instance.OnKeybindChanged -= OnKeybindChanged;
        keybindSubscribed = false;
    }

    private void MarkContentDirty() { contentDirty = true; }

    private void OnKeybindChanged(string action, Key key) { contentDirty = true; }
}
