using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Tela preta de transição criada 100% por código (nenhum objeto de cena/prefab necessário).
/// Usada pelo VideoSceneSwitcher pra fazer: fim da intro -> fade pra preto -> carrega a próxima
/// cena -> fade de volta (já na cena nova).
///
/// Por que existe: o FadeScene do projeto só vive nas cenas de menu (StartMenu etc.), então ele
/// não existe ainda na Startup. Este overlay nasce na Startup, recebe DontDestroyOnLoad pra
/// sobreviver à troca de cena, faz o fade-in sozinho quando a cena nova carrega e se destrói.
/// </summary>
public class IntroFadeOverlay : MonoBehaviour
{
    // Evita que um frame gigante (hitch ao carregar a cena) "engula" o fade inteiro.
    private const float MAX_DELTA = 0.05f;

    private CanvasGroup grupo;
    private float duracaoFadeIn;

    /// <summary>Cria o overlay (começa transparente) e já marca como persistente.</summary>
    public static IntroFadeOverlay Criar()
    {
        GameObject go = new GameObject("IntroFadeOverlay",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
        DontDestroyOnLoad(go);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue; // por cima de qualquer outra UI

        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = false;

        GameObject fundo = new GameObject("Preto", typeof(RectTransform), typeof(Image));
        fundo.transform.SetParent(go.transform, false);

        RectTransform rt = (RectTransform)fundo.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = fundo.GetComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = false;

        IntroFadeOverlay overlay = go.AddComponent<IntroFadeOverlay>();
        overlay.grupo = cg;
        return overlay;
    }

    /// <summary>Anima o alpha até "alvo" (0 = transparente, 1 = preto total). Pode ser usado
    /// com "yield return". A rotina roda neste objeto, então sobrevive à troca de cena.</summary>
    public Coroutine FadeTo(float alvo, float duracao)
    {
        return StartCoroutine(FadeRoutine(alvo, duracao));
    }

    /// <summary>Chame ANTES de carregar a próxima cena: assim que ela carregar, o overlay faz
    /// o fade de preto pra transparente sozinho e se destrói no final.</summary>
    public void FadeInQuandoProximaCenaCarregar(float duracao)
    {
        duracaoFadeIn = duracao;
        SceneManager.sceneLoaded -= AoCarregarCena; // evita assinar duas vezes
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
        StartCoroutine(FadeInEDestruir());
    }

    private IEnumerator FadeInEDestruir()
    {
        // Um frame de espera: o Awake/Start da cena nova (inclusive o SceneMusic) rodam
        // escondidos atrás do preto, e o fade-in começa junto com o menu "nascendo".
        yield return null;
        yield return StartCoroutine(FadeRoutine(0f, duracaoFadeIn));
        Destroy(gameObject);
    }

    private IEnumerator FadeRoutine(float alvo, float duracao)
    {
        if (grupo == null) yield break;

        float inicio = grupo.alpha;

        if (duracao <= 0f)
        {
            grupo.alpha = alvo;
            yield break;
        }

        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Mathf.Min(Time.unscaledDeltaTime, MAX_DELTA);
            // SmoothStep = começo e fim mais suaves que um Lerp linear
            grupo.alpha = Mathf.SmoothStep(inicio, alvo, tempo / duracao);
            yield return null;
        }

        grupo.alpha = alvo;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
    }
}
