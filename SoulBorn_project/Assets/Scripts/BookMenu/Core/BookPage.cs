using UnityEngine;

// ============================================================================
// Base de toda "página" do livro (Home, Itens, Documentos, Configurações e a
// confirmação de saída). Cada página é um GameObject SEMPRE ATIVO na cena que
// tem um CanvasGroup: quem esconde/mostra é o CanvasGroup, nunca SetActive.
//
// Toda página começa escondida no Awake, não importa como ela foi salva no
// Editor — então não existe "estado inicial errado" pra consertar.
// ============================================================================
[RequireComponent(typeof(CanvasGroup))]
public abstract class BookPage : MonoBehaviour
{
    private CanvasGroup group;

    public bool IsShown { get; private set; }

    protected virtual void Awake()
    {
        group = GetComponent<CanvasGroup>();
        BookUi.SetVisible(group, false);
    }

    public void Show()
    {
        if (group == null) group = GetComponent<CanvasGroup>();
        if (IsShown) return;

        IsShown = true;
        BookUi.SetVisible(group, true);
        OnShown();
    }

    public void Hide()
    {
        if (group == null) group = GetComponent<CanvasGroup>();

        BookUi.SetVisible(group, false);
        if (!IsShown) return;

        IsShown = false;
        OnHidden();
    }

    /// <summary>Trava/destrava o clique e a navegação por teclado da página inteira
    /// (usado enquanto a confirmação de saída está por cima).</summary>
    public void SetInteractable(bool interactable)
    {
        if (group == null) group = GetComponent<CanvasGroup>();
        if (IsShown) group.interactable = interactable;
    }

    /// <summary>Coloca o foco do teclado/controle no elemento principal da página.</summary>
    public virtual void FocusDefault() { }

    /// <summary>A página acabou de ficar visível — carregue/atualize os dados aqui.</summary>
    protected virtual void OnShown() { }

    /// <summary>A página acabou de ser escondida — solte eventos aqui.</summary>
    protected virtual void OnHidden() { }
}
