using System.Collections.Generic;
using UnityEngine;

// ============================================================================
// ABA DOCUMENTOS
//   Esquerda: lista dos documentos que o jogador já encontrou.
//   Direita : ícone (genérico), título e texto (rolável) do documento selecionado.
// ============================================================================
public class DocumentsPage : BookPage
{
    [Header("Página esquerda")]
    [SerializeField] private BookListView documentList;

    [Header("Página direita")]
    [SerializeField] private BookDetailPanel detail;

    private DocumentManager documents;

    protected override void Awake()
    {
        base.Awake();
        if (documentList != null) documentList.SelectionChanged += OnSelectionChanged;
    }

    private void OnDestroy()
    {
        if (documentList != null) documentList.SelectionChanged -= OnSelectionChanged;
        Unsubscribe();
    }

    protected override void OnShown()
    {
        documents = DocumentManager.Instance;
        if (documents == null)
        {
            Debug.LogError("[DocumentsPage] DocumentManager.Instance está nulo — falta o componente DocumentManager no objeto 'Menu'.");
            if (detail != null) detail.ShowEmpty();
            return;
        }

        documents.Changed -= OnDocumentsChanged;
        documents.Changed += OnDocumentsChanged;

        Rebuild(0);
    }

    protected override void OnHidden()
    {
        Unsubscribe();
    }

    public override void FocusDefault()
    {
        if (documentList != null) documentList.FocusSelected();
    }

    private void Unsubscribe()
    {
        if (documents != null) documents.Changed -= OnDocumentsChanged;
    }

    private void OnDocumentsChanged()
    {
        Rebuild(documentList != null ? documentList.SelectedIndex : 0);
        if (IsShown) FocusDefault();
    }

    private void Rebuild(int preferredIndex)
    {
        if (documentList == null || documents == null) return;

        List<BookListEntry> entries = new List<BookListEntry>();
        foreach (string id in documents.DocumentIds)
        {
            ItemData data = ItemDatabase.Instance != null ? ItemDatabase.Instance.GetDocument(id) : null;
            entries.Add(new BookListEntry(data != null ? data.name : id));
        }

        documentList.Populate(entries, preferredIndex);
    }

    private void OnSelectionChanged(int index)
    {
        if (detail == null) return;

        if (documents == null || index < 0 || index >= documents.DocumentIds.Count)
        {
            detail.ShowEmpty();
            return;
        }

        string id = documents.DocumentIds[index];
        ItemData data = ItemDatabase.Instance != null ? ItemDatabase.Instance.GetDocument(id) : null;

        // Sem ícone próprio: o BookDetailPanel usa a imagem genérica configurada nele.
        detail.Show(null, data != null ? data.name : id, null, data != null ? data.description : string.Empty);
    }
}
