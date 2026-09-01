using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Coloque este script no "GameManager" (ou outro GameObject que fique SEMPRE ativo).
// Esse fade funciona com Sprite Renderer + TextMeshPro soltos no mundo (sem
// usar Canvas/CanvasGroup), do jeito que o seu menu está montado.
public class MenuFadeController : MonoBehaviour
{
    public static MenuFadeController Instance { get; private set; }

    [Tooltip("GameObject raiz do menu (ex: 'Menu'), que contém o Background, botões e páginas.")]
    [SerializeField] private GameObject menuRoot;

    [Tooltip("Duração (segundos) do fade ao abrir/fechar")]
    [SerializeField] private float fadeDuration = 0.25f;

    [Tooltip("Opcional: se preenchido, toda vez que o menu abrir ele volta pra essa página (ex: HomePage/TopBar)")]
    [SerializeField] private MenuPageController pageController;
    [SerializeField] private GameObject defaultPage;

    public bool IsOpen { get; private set; }

    private SpriteRenderer[] spriteRenderers;
    private TMP_Text[] texts;
    private Graphic[] graphics; // cobre Image, RawImage e qualquer elemento de UI (Canvas)
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Já existe um MenuFadeController de uma sessão anterior (sobrevivendo
            // entre cenas via DontDestroyOnLoad). Este aqui é um duplicado criado
            // ao recarregar a cena de gameplay — destrua o Menu novo (não usado) e
            // a si mesmo, SEM sobrescrever a referência estática Instance. Sem essa
            // checagem, Instance passava a apontar pra este objeto (que é destruído
            // logo em seguida pelo DialogueManager, no mesmo GameObject), deixando
            // Instance "morto" pelo resto da sessão — e por isso o menu parava de
            // fechar/abrir direito depois da primeira vez que a gameplay recarregava.
            if (menuRoot != null) Destroy(menuRoot);
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (menuRoot == null)
        {
            Debug.LogError("[MenuFadeController] 'Menu Root' não foi configurado no Inspector.");
            return;
        }

        // O Menu inteiro precisa sobreviver entre cenas junto com este controller.
        // Sem isso, ao sair e voltar pro mesmo save, esta referência (e
        // pageController/defaultPage, que apontam pra filhos do mesmo Menu)
        // ficariam apontando pra um objeto já destruído da sessão anterior.
        DontDestroyOnLoad(menuRoot);

        CacheRenderers();
        SetGroupAlpha(0f);
        menuRoot.SetActive(false);
    }

    // Recolhe todos os Sprite Renderer / TextMeshPro de dentro do menu.
    // Chamado de novo toda vez que abre, caso slots de item/documento tenham
    // sido criados ou destruídos desde a última vez.
    private void CacheRenderers()
    {
        spriteRenderers = menuRoot.GetComponentsInChildren<SpriteRenderer>(true);
        texts = menuRoot.GetComponentsInChildren<TMP_Text>(true);
        graphics = menuRoot.GetComponentsInChildren<Graphic>(true);
    }

    private void Update()
    {
        if (!MenuAvailability.IsEnabled) return; // desligado nesta tela/cena
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Toggle();
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        if (!MenuAvailability.IsEnabled) return; // desligado nesta tela/cena
        if (IsOpen || menuRoot == null) return;
        IsOpen = true;

        menuRoot.SetActive(true);
        CacheRenderers();

        if (pageController != null && defaultPage != null)
            pageController.OpenPage(defaultPage);

        RestartFade(0f, 1f, null);
    }

    public void Close()
    {
        if (!IsOpen || menuRoot == null) return;
        IsOpen = false;

        RestartFade(1f, 0f, () => menuRoot.SetActive(false));
    }

    private void RestartFade(float from, float to, Action onComplete)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(Fade(from, to, onComplete));
    }

    private IEnumerator Fade(float from, float to, Action onComplete)
    {
        float elapsed = 0f;
        SetGroupAlpha(from);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            SetGroupAlpha(Mathf.Lerp(from, to, t));
            yield return null;
        }

        SetGroupAlpha(to);
        fadeCoroutine = null;
        onComplete?.Invoke();
    }

    private void SetGroupAlpha(float alpha)
    {
        if (spriteRenderers != null)
        {
            foreach (SpriteRenderer sr in spriteRenderers)
            {
                if (sr == null) continue;
                Color c = sr.color;
                c.a = alpha;
                sr.color = c;
            }
        }

        if (texts != null)
        {
            foreach (TMP_Text txt in texts)
            {
                if (txt == null) continue;
                txt.alpha = alpha;
            }
        }

        if (graphics != null)
        {
            foreach (Graphic g in graphics)
            {
                if (g == null) continue;
                // Se o objeto também tiver TMP_Text (TextMeshProUGUI), já foi tratado
                // acima via .alpha — mexer no .color aqui de novo não faz mal, é o mesmo valor.
                Color c = g.color;
                c.a = alpha;
                g.color = c;
            }
        }
    }
}