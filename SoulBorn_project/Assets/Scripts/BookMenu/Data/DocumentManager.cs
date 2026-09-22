using System;
using System.Collections.Generic;
using UnityEngine;

// ============================================================================
// DOCUMENTOS — só DADOS (ids dos documentos que o jogador já encontrou). Quem
// mostra é o DocumentsPage. Fica no GameObject "Menu".
//
// ATENÇÃO: o SaveData atual NÃO tem campo pra documentos, então eles ainda não
// são gravados no save. GetSnapshot()/Restore() já estão prontos pra quando esse
// campo existir.
// ============================================================================
public class DocumentManager : MonoBehaviour
{
    public static DocumentManager Instance { get; private set; }

    [Header("Teste")]
    [Tooltip("Usado pelo menu de contexto 'Adicionar documento de teste' (botão direito no título do componente, em Play Mode).")]
    [SerializeField] private string debugDocumentId = "doc_diary_page1";

    private readonly List<string> documentIds = new List<string>();

    public IReadOnlyList<string> DocumentIds => documentIds;
    public int Count => documentIds.Count;

    /// <summary>Disparado sempre que a lista de documentos muda.</summary>
    public event Action Changed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[DocumentManager] Já existe uma instância — removendo este componente duplicado.");
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>Adiciona um documento (não duplica). Devolve true se entrou agora.</summary>
    public bool AddDocument(string documentId)
    {
        if (string.IsNullOrEmpty(documentId)) return false;
        if (documentIds.Contains(documentId)) return false;

        if (ItemDatabase.Instance == null)
        {
            Debug.LogError("[DocumentManager] ItemDatabase.Instance está nulo — ele vem da cena inicial (Startup).");
            return false;
        }

        if (ItemDatabase.Instance.GetDocument(documentId) == null) return false; // aviso já logado

        documentIds.Add(documentId);
        Changed?.Invoke();
        return true;
    }

    /// <summary>Adiciona de uma vez todos os documentos de um capítulo.</summary>
    public void AddChapterDocuments(int chapter)
    {
        if (ItemDatabase.Instance == null) return;

        foreach (ItemData doc in ItemDatabase.Instance.GetDocumentsByChapter(chapter))
            AddDocument(doc.id);
    }

    public bool HasDocument(string documentId)
    {
        return documentIds.Contains(documentId);
    }

    public List<string> GetSnapshot()
    {
        return new List<string>(documentIds);
    }

    public void Restore(List<string> savedIds)
    {
        documentIds.Clear();

        if (savedIds != null)
        {
            foreach (string id in savedIds)
            {
                if (!string.IsNullOrEmpty(id) && !documentIds.Contains(id)) documentIds.Add(id);
            }
        }

        Changed?.Invoke();
    }

    [ContextMenu("Adicionar documento de teste")]
    private void DebugAddDocument()
    {
        bool added = AddDocument(debugDocumentId);
        Debug.Log($"[DocumentManager] Documento de teste '{debugDocumentId}' adicionado? {added}");
    }
}
