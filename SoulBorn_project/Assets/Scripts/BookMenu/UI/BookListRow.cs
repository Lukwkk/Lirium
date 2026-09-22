using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// ============================================================================
// Uma linha de qualquer lista da página esquerda (itens, documentos, personagens,
// categorias de configuração). É o componente do PREFAB "BookListRow" — um único
// prefab serve pras quatro listas.
//
// Selecionar acontece por clique OU por teclado/controle (OnSelect), e os dois
// caminhos fazem a mesma coisa: avisar a lista.
// ============================================================================
[RequireComponent(typeof(Button))]
public class BookListRow : MonoBehaviour, ISelectHandler
{
    [Tooltip("Texto com o nome.")]
    [SerializeField] private TMP_Text label;

    [Tooltip("Ícone à esquerda (opcional). Some sozinho se a linha não tem ícone.")]
    [SerializeField] private Image icon;

    [Tooltip("Objeto de destaque (ex: uma Image atrás do texto) que só aparece na linha selecionada.")]
    [SerializeField] private GameObject selectedMarker;

    private Button button;
    private BookListView owner;
    private int index;

    public void Setup(BookListView owner, int index, string text, Sprite sprite)
    {
        this.owner = owner;
        this.index = index;

        if (button == null) button = GetComponent<Button>();
        button.onClick.RemoveListener(HandleClicked);
        button.onClick.AddListener(HandleClicked);

        if (label != null) label.text = text;

        if (icon != null)
        {
            icon.sprite = sprite;
            icon.preserveAspect = true;
            icon.gameObject.SetActive(sprite != null);
        }

        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (selectedMarker != null) selectedMarker.SetActive(selected);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (owner != null) owner.HandleRowSelected(index);
    }

    private void HandleClicked()
    {
        if (owner != null) owner.HandleRowSelected(index);
    }
}
