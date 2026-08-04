using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// Responsável por três coisas:
/// 1) Efeito de escrita (typewriter), com velocidade configurável por fala.
/// 2) Paginação automática: se o texto não couber no número máximo de
///    linhas visíveis, corta exatamente no fim da última linha que cabe,
///    e continua do ponto exato onde parou quando o jogador avançar.
/// 3) Pausas dramáticas: uma pausa extra depois de pontuação (. ! ? , ; :)
///    e uma pausa maior depois de reticências (...), pra dar um ritmo mais
///    natural/emocional à fala.
///
/// Fica no MESMO GameObject que o TMP_Text usado como área de texto do
/// painel. Deixe o "Overflow" do TMP_Text como "Overflow" (não "Truncate"),
/// pois este script é quem decide manualmente quanto texto mostrar.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class DialogueTextPager : MonoBehaviour
{
    [Tooltip("Número máximo de linhas visíveis por página")]
    [SerializeField] private int maxLinesPerPage = 4;

    [Header("Pausas dramáticas")]
    [Tooltip("Pausa extra (segundos) depois de . ! ?")]
    [SerializeField] private float pauseAfterSentenceEnd = 0.35f;

    [Tooltip("Pausa extra (segundos) depois de , ; :")]
    [SerializeField] private float pauseAfterComma = 0.15f;

    [Tooltip("Pausa (segundos) depois de reticências (dois ou mais pontos seguidos)")]
    [SerializeField] private float pauseAfterEllipsis = 0.6f;

    [Tooltip("Se marcado, cada ponto da reticência aparece um de cada vez, todos com a mesma pausa (efeito de 'pensando...'). Se desmarcado, a reticência inteira aparece de uma vez, com uma única pausa no final.")]
    [SerializeField] private bool digitarReticenciasUmAUm = true;

    private TMP_Text textComponent;

    /// <summary>Disparado quando uma página termina de ser digitada (mostrar indicador de continuar).</summary>
    public event Action OnPageFullyTyped;

    /// <summary>Disparado quando não há mais texto/páginas para esta fala (hora de ir para a próxima fala).</summary>
    public event Action OnLineFullyConsumed;

    /// <summary>Disparado a cada caractere visível revelado (espaços não disparam). Usado para o blipe de voz.</summary>
    public event Action OnCharacterRevealed;

    public bool IsTyping { get; private set; }

    private string fullText;
    private int consumedCharCount;
    private string currentPageText;
    private float charsPerSecond;
    private Coroutine typingCoroutine;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }

    /// <summary>Inicia a exibição de uma fala inteira (pode gerar várias páginas).</summary>
    public void BeginLine(string text, float velocidadeDeEscrita)
    {
        fullText = text ?? string.Empty;
        consumedCharCount = 0;
        charsPerSecond = Mathf.Max(1f, velocidadeDeEscrita);

        ShowNextPage();
    }

    /// <summary>Mostra a próxima página da fala atual, ou finaliza a fala se não houver mais texto.</summary>
    public void ShowNextPage()
    {
        string remaining = fullText.Substring(consumedCharCount);

        if (string.IsNullOrEmpty(remaining))
        {
            OnLineFullyConsumed?.Invoke();
            return;
        }

        int pageLength = CalculatePageLength(remaining);
        currentPageText = remaining.Substring(0, pageLength);
        consumedCharCount += pageLength;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeRoutine(currentPageText));
    }

    /// <summary>Se ainda estiver digitando, revela o resto da página instantaneamente.</summary>
    public void CompleteCurrentPageInstantly()
    {
        if (!IsTyping) return;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        textComponent.text = currentPageText;
        IsTyping = false;
        typingCoroutine = null;

        OnPageFullyTyped?.Invoke();
    }

    private int CalculatePageLength(string remaining)
    {
        // Mede o texto inteiro restante para descobrir onde a N-ésima linha termina,
        // respeitando a quebra de palavra automática do próprio TMP.
        textComponent.text = remaining;
        textComponent.ForceMeshUpdate();

        TMP_TextInfo info = textComponent.textInfo;

        if (info.lineCount <= maxLinesPerPage)
            return remaining.Length;

        TMP_LineInfo lineInfo = info.lineInfo[maxLinesPerPage - 1];
        return lineInfo.lastCharacterIndex + 1;
    }

    private IEnumerator TypeRoutine(string pageText)
    {
        IsTyping = true;

        var builder = new StringBuilder();
        textComponent.text = string.Empty;

        float baseDelay = 1f / charsPerSecond;
        int i = 0;

        while (i < pageText.Length)
        {
            char c = pageText[i];

            // Reticências (2+ pontos seguidos)
            if (c == '.' && i + 1 < pageText.Length && pageText[i + 1] == '.')
            {
                int dotStart = i;
                while (i < pageText.Length && pageText[i] == '.')
                    i++;

                int dotCount = i - dotStart;

                if (digitarReticenciasUmAUm)
                {
                    // Cada ponto aparece individualmente, e TODOS levam a mesma pausa
                    // (não só o último) — dá o efeito de "pensando... pensando...".
                    for (int d = 0; d < dotCount; d++)
                    {
                        builder.Append('.');
                        textComponent.text = builder.ToString();

                        yield return new WaitForSeconds(pauseAfterEllipsis);
                    }
                }
                else
                {
                    // A reticência inteira aparece de uma vez, com uma única pausa no final.
                    builder.Append(pageText.Substring(dotStart, dotCount));
                    textComponent.text = builder.ToString();

                    yield return new WaitForSeconds(pauseAfterEllipsis);
                }

                continue;
            }

            builder.Append(c);
            textComponent.text = builder.ToString();

            if (!char.IsWhiteSpace(c))
                OnCharacterRevealed?.Invoke();

            i++;

            yield return new WaitForSeconds(baseDelay + GetExtraPause(c));
        }

        IsTyping = false;
        typingCoroutine = null;

        OnPageFullyTyped?.Invoke();
    }

    private float GetExtraPause(char c)
    {
        switch (c)
        {
            case '.':
            case '!':
            case '?':
                return pauseAfterSentenceEnd;
            case ',':
            case ';':
            case ':':
                return pauseAfterComma;
            default:
                return 0f;
        }
    }
}
