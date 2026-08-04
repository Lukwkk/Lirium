using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla os elementos visuais de UM painel de diálogo (esquerdo OU
/// direito — use uma instância deste componente pra cada lado). Cuida do
/// retrato, nome do personagem, texto (via DialogueTextPager), blipe de
/// voz (via DialogueVoicePlayer), indicador de "continuar", e a animação
/// de abrir/fechar (efeito de "desdobrar" verticalmente).
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class DialoguePanelUI : MonoBehaviour
{
    [Header("Retrato")]
    [SerializeField] private Image portrait;

    [Header("Nome do personagem")]
    [SerializeField] private TMP_Text speakerNameText;

    [Header("Texto")]
    [SerializeField] private DialogueTextPager pager;

    [Header("Voz (blipe)")]
    [SerializeField] private DialogueVoicePlayer voicePlayer;

    [Header("Indicador de continuar")]
    [SerializeField] private GameObject continueIndicator;

    [Header("Animação de abrir/fechar")]
    [Tooltip("Duração (segundos) da animação de abrir/fechar o painel")]
    [SerializeField] private float animationDuration = 0.2f;

    /// <summary>Disparado quando a fala atual (todas as páginas dela) terminou de ser exibida.</summary>
    public event Action OnLineFullyFinished;

    private CanvasGroup canvasGroup;
    private Coroutine animationCoroutine;
    private string currentVoiceId;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        pager.OnPageFullyTyped += HandlePageFullyTyped;
        pager.OnLineFullyConsumed += HandleLineFullyConsumed;
        pager.OnCharacterRevealed += HandleCharacterRevealed;

        // Começa fechado (escala 0, invisível)
        SetVisualState(0f);
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        pager.OnPageFullyTyped -= HandlePageFullyTyped;
        pager.OnLineFullyConsumed -= HandleLineFullyConsumed;
        pager.OnCharacterRevealed -= HandleCharacterRevealed;
    }

    /// <summary>Mostra o painel instantaneamente, sem animação (uso raro, ex: debug).</summary>
    public void Show()
    {
        gameObject.SetActive(true);
        SetVisualState(1f);
    }

    /// <summary>Esconde o painel instantaneamente, sem animação (uso raro, ex: debug).</summary>
    public void Hide()
    {
        SetVisualState(0f);
        gameObject.SetActive(false);
    }

    /// <summary>Anima a abertura do painel (efeito de "desdobrar" verticalmente).</summary>
    public void PlayOpenAnimation()
    {
        gameObject.SetActive(true);

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(AnimateVisualState(0f, 1f, null));
    }

    /// <summary>Anima o fechamento do painel; ao terminar, desativa o objeto e chama o callback.</summary>
    public void PlayCloseAnimation(Action onComplete)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(AnimateVisualState(1f, 0f, () =>
        {
            gameObject.SetActive(false);
            onComplete?.Invoke();
        }));
    }

    public void SetPortrait(Sprite sprite)
    {
        if (portrait == null) return;

        portrait.sprite = sprite;
        portrait.enabled = sprite != null;
    }

    public void SetSpeakerName(string name)
    {
        if (speakerNameText == null) return;

        speakerNameText.text = name ?? string.Empty;
    }

    public void DisplayLine(string text, float velocidadeDeEscrita, string voiceId)
    {
        currentVoiceId = voiceId;
        continueIndicator.SetActive(false);
        pager.BeginLine(text, velocidadeDeEscrita);
    }

    /// <summary>Chamado pelo DialogueManager quando o jogador aperta o botão de avançar.</summary>
    public void Advance()
    {
        if (pager.IsTyping)
            pager.CompleteCurrentPageInstantly();
        else
            pager.ShowNextPage();
    }

    private void HandlePageFullyTyped()
    {
        continueIndicator.SetActive(true);
    }

    private void HandleLineFullyConsumed()
    {
        continueIndicator.SetActive(false);
        OnLineFullyFinished?.Invoke();
    }

    private void HandleCharacterRevealed()
    {
        if (voicePlayer != null)
            voicePlayer.PlayBlip(currentVoiceId);
    }

    private IEnumerator AnimateVisualState(float from, float to, Action onComplete)
    {
        float elapsed = 0f;
        SetVisualState(from);

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / animationDuration);
            SetVisualState(Mathf.Lerp(from, to, progress));
            yield return null;
        }

        SetVisualState(to);
        animationCoroutine = null;
        onComplete?.Invoke();
    }

    private void SetVisualState(float value)
    {
        // Escala vertical (efeito de "desdobrar") + fade, igual referência do Celeste
        transform.localScale = new Vector3(1f, value, 1f);
        canvasGroup.alpha = value;
    }
}
