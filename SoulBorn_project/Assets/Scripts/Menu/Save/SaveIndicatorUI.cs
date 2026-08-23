using System.Collections;
using UnityEngine;

/// <summary>
/// Ícone/texto pequeno de "Salvando..." que aparece rapidamente na tela toda
/// vez que o jogo salva de fato (os 3 gatilhos passam pelo GameSaveManager,
/// que dispara OnGameSaved). Se inscreve sozinho nesse evento.
///
/// MONTAGEM NO EDITOR:
/// 1. Crie um GameObject de UI (ex: dentro do Canvas de gameplay) com um
///    CanvasGroup + um texto/ícone "Salvando..." dentro.
/// 2. Coloque este script nesse GameObject.
/// 3. IMPORTANTE: deixe o GameObject ATIVO na cena (não desative pelo
///    Inspector). O script já deixa ele invisível (alpha 0) sozinho no
///    Awake — se o GameObject começar desativado, o Awake nunca roda e o
///    aviso nunca vai funcionar.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class SaveIndicatorUI : MonoBehaviour
{
    public static SaveIndicatorUI Instance { get; private set; }

    [Tooltip("Quanto tempo o aviso fica visível na tela")]
    [SerializeField] private float tempoVisivel = 1.2f;

    [Tooltip("Duração do fade in/out")]
    [SerializeField] private float duracaoFade = 0.25f;

    private CanvasGroup canvasGroup;
    private Coroutine rotina;

    private void Awake()
    {
        Instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    private void OnEnable()
    {
        TentarInscrever();
    }

    private void OnDisable()
    {
        if (GameSaveManager.Instance != null)
            GameSaveManager.Instance.OnGameSaved -= Mostrar;
    }

    private void TentarInscrever()
    {
        if (GameSaveManager.Instance != null)
            GameSaveManager.Instance.OnGameSaved += Mostrar;
        else
            Invoke(nameof(TentarInscrever), 0.1f);
    }

    /// <summary>Pode ser chamado manualmente também, se algum script quiser forçar o aviso.</summary>
    public void Mostrar()
    {
        if (rotina != null) StopCoroutine(rotina);
        rotina = StartCoroutine(RotinaMostrar());
    }

    private IEnumerator RotinaMostrar()
    {
        yield return Fade(0f, 1f);
        yield return new WaitForSecondsRealtime(tempoVisivel);
        yield return Fade(1f, 0f);
    }

    private IEnumerator Fade(float de, float para)
    {
        float t = 0f;
        canvasGroup.alpha = de;

        while (t < duracaoFade)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(de, para, t / duracaoFade);
            yield return null;
        }

        canvasGroup.alpha = para;
    }
}
