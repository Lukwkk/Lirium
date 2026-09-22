using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// ============================================================================
// MENU IN-GAME — CONTROLADOR PRINCIPAL (abre/fecha, fade, pausa)
//
// Fica no GameObject "Menu" (que NUNCA é desativado). Só o Canvas dele fica
// invisível, via CanvasGroup — assim tudo dentro sempre inicializa no primeiro
// frame da cena. Sem DontDestroyOnLoad: o menu nasce e morre com a cena.
//
// API PÚBLICA MANTIDA (outros scripts do projeto dependem):
//   MenuFadeController.Instance.IsOpen   (PlayerMovement, PlayerAnimation, InvisibleMov)
//   MenuFadeController.Instance.Close()  (FadeScene)
// ============================================================================
public class MenuFadeController : MonoBehaviour
{
    public static MenuFadeController Instance { get; private set; }

    [Header("Referências")]
    [Tooltip("O GameObject 'Canvas' (filho de 'Menu'). Precisa ter um CanvasGroup.")]
    [SerializeField] private CanvasGroup menuCanvasGroup;

    [Tooltip("O componente BookMenuController (fica no mesmo objeto 'Menu').")]
    [SerializeField] private BookMenuController bookController;

    [Header("Comportamento")]
    [Tooltip("Duração do fade ao abrir/fechar, em segundos de tempo REAL (funciona com o jogo pausado).")]
    [SerializeField] private float fadeDuration = 0.25f;

    [Tooltip("Se marcado, o jogo pausa de verdade (Time.timeScale = 0) enquanto o menu está aberto.")]
    [SerializeField] private bool pauseGameWhileOpen = true;

    [SerializeField] private bool verboseLogging = false;

    public bool IsOpen { get; private set; }
    public bool IsAvailable { get; private set; } = true;

    private Coroutine fadeCoroutine;

    private void Log(string msg)
    {
        if (verboseLogging) Debug.Log($"[MenuFadeController] {msg}");
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[MenuFadeController] Já existe uma instância — removendo este componente duplicado.");
            Destroy(this); // só o componente: o GameObject pode ter outros scripts importantes
            return;
        }
        Instance = this;

        // Nunca "nasce" pausado por sobra de uma sessão anterior.
        Time.timeScale = 1f;

        if (menuCanvasGroup == null)
        {
            Debug.LogError("[MenuFadeController] 'Menu Canvas Group' não foi configurado no Inspector.");
            return;
        }
        if (bookController == null)
            Debug.LogError("[MenuFadeController] 'Book Controller' não foi configurado no Inspector — o livro não vai mostrar nada.");

        menuCanvasGroup.alpha = 0f;
        menuCanvasGroup.interactable = false;
        menuCanvasGroup.blocksRaycasts = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f; // troca de cena nunca deixa o jogo travado
        }
    }

    private void Update()
    {
        if (!IsAvailable) return;

        bool toggle = false;
        bool back = false;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            toggle = true;

        if (Gamepad.current != null)
        {
            if (Gamepad.current.startButton.wasPressedThisFrame) toggle = true;
            if (IsOpen && Gamepad.current.buttonEast.wasPressedThisFrame) back = true;
        }

        if (!toggle && !back) return;

        // Se a confirmação de saída está por cima, o primeiro ESC/B fecha só ela.
        if (IsOpen && bookController != null && bookController.TryDismissOverlay()) return;

        if (toggle) Toggle();
        else Close(); // back
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        if (menuCanvasGroup == null) return;
        if (!IsAvailable) { Log("Open() ignorado: menu indisponível (SetAvailable(false))."); return; }
        if (IsOpen) return;

        IsOpen = true;
        Log("Abrindo o menu.");

        menuCanvasGroup.blocksRaycasts = true;
        menuCanvasGroup.interactable = true;

        if (bookController != null) bookController.OnMenuOpened();

        if (pauseGameWhileOpen) Time.timeScale = 0f;

        RestartFade(menuCanvasGroup.alpha, 1f, null);
    }

    public void Close()
    {
        if (!IsOpen || menuCanvasGroup == null) return;
        IsOpen = false;
        Log("Fechando o menu.");

        // Para de aceitar clique/tecla na hora e solta o foco (senão Enter/Espaço
        // poderiam apertar um botão escondido depois que o jogo volta).
        menuCanvasGroup.interactable = false;
        BookUi.Focus(null);

        RestartFade(menuCanvasGroup.alpha, 0f, () =>
        {
            menuCanvasGroup.blocksRaycasts = false;
            if (bookController != null) bookController.OnMenuClosed();
            if (pauseGameWhileOpen) Time.timeScale = 1f;
        });
    }

    /// <summary>Liga/desliga a possibilidade de abrir o menu (ex: durante uma cutscene).
    /// Se estiver aberto ao desligar, fecha na hora.</summary>
    public void SetAvailable(bool available)
    {
        IsAvailable = available;
        if (!available && IsOpen) Close();
    }

    private void RestartFade(float from, float to, Action onComplete)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(Fade(from, to, onComplete));
    }

    private IEnumerator Fade(float from, float to, Action onComplete)
    {
        float elapsed = 0f;
        menuCanvasGroup.alpha = from;

        while (elapsed < fadeDuration)
        {
            // unscaledDeltaTime: o fade precisa rodar com o jogo pausado.
            elapsed += Time.unscaledDeltaTime;
            menuCanvasGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }

        menuCanvasGroup.alpha = to;
        fadeCoroutine = null;
        if (onComplete != null) onComplete();
    }
}
