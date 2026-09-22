using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ============================================================================
// A página DIREITA de Home / Itens / Documentos: imagem no topo, título, um
// subtítulo opcional e a descrição (rolável) embaixo. Só mostra o que a página
// mandar — não sabe de onde vêm os dados.
// ============================================================================
public class BookDetailPanel : MonoBehaviour
{
    [Header("Estados")]
    [Tooltip("Objeto que agrupa tudo do detalhe (imagem, título, descrição). Some quando não há nada selecionado.")]
    [SerializeField] private GameObject contentRoot;

    [Tooltip("Objeto com a mensagem 'nada aqui' (ex: 'Você não tem itens'). Aparece só quando a lista está vazia.")]
    [SerializeField] private GameObject emptyRoot;

    [Header("Conteúdo")]
    [SerializeField] private Image icon;

    [Tooltip("Imagem usada quando o item/documento não tem ícone próprio (opcional).")]
    [SerializeField] private Sprite fallbackIcon;

    [SerializeField] private TMP_Text titleText;

    [Tooltip("Linha abaixo do título (ex: a idade). Some se estiver vazia. Opcional.")]
    [SerializeField] private TMP_Text subtitleText;

    [SerializeField] private TMP_Text bodyText;

    [Tooltip("ScrollRect que contém o texto da descrição (opcional). Volta pro topo a cada troca.")]
    [SerializeField] private ScrollRect bodyScroll;

    public void Show(Sprite sprite, string title, string subtitle, string body)
    {
        SetEmptyState(false);

        Sprite shown = sprite != null ? sprite : fallbackIcon;
        if (icon != null)
        {
            icon.sprite = shown;
            icon.preserveAspect = true;
            icon.gameObject.SetActive(shown != null);
        }

        if (titleText != null) titleText.text = title ?? string.Empty;

        if (subtitleText != null)
        {
            subtitleText.text = subtitle ?? string.Empty;
            subtitleText.gameObject.SetActive(!string.IsNullOrEmpty(subtitle));
        }

        if (bodyText != null) bodyText.text = body ?? string.Empty;

        ResetScroll();
    }

    public void ShowEmpty()
    {
        SetEmptyState(true);
    }

    private void SetEmptyState(bool empty)
    {
        if (contentRoot != null) contentRoot.SetActive(!empty);
        if (emptyRoot != null) emptyRoot.SetActive(empty);
    }

    private void ResetScroll()
    {
        if (bodyScroll == null || bodyScroll.content == null) return;

        // O 'Content' do scroll deve ter o pivot no topo (Y = 1): y = 0 é o começo do texto.
        Vector2 position = bodyScroll.content.anchoredPosition;
        bodyScroll.content.anchoredPosition = new Vector2(position.x, 0f);
    }
}
