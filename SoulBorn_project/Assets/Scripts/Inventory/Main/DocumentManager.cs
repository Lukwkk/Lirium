using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Coloque este script no GameObject "DocumentsPage".
public class DocumentManager : MonoBehaviour
{
    public static DocumentManager Instance { get; private set; }

    [Tooltip("GameObject com um Layout Group (ex: Vertical Layout Group) onde as linhas de documento vão ser criadas.")]
    public Transform contentParent;

    [Tooltip("Prefab de uma linha de documento (com DocumentEntryUI + TextMeshPro).")]
    public DocumentEntryUI documentEntryPrefab;

    [Tooltip("Arraste aqui o texto de descrição da página de documentos.")]
    public TMP_Text descriptionText;

    private readonly List<DocumentEntryUI> entries = new List<DocumentEntryUI>();
    private readonly HashSet<string> collectedIds = new HashSet<string>();

    public int Count => entries.Count;

    private void Awake()
    {
        Instance = this;
    }

    // Adiciona um documento à lista (não duplica se já foi coletado)
    public bool AddDocument(string documentId)
    {
        if (collectedIds.Contains(documentId)) return false;

        ItemData data = ItemDatabase.Instance.GetDocument(documentId);
        if (data == null) return false;

        DocumentEntryUI entry = Instantiate(documentEntryPrefab, contentParent);
        entry.Setup(data);

        entries.Add(entry);
        collectedIds.Add(documentId);
        return true;
    }

    // Adiciona de uma vez todos os documentos de um capítulo
    // (chame isso, por exemplo, ao avançar de capítulo na história)
    public void AddChapterDocuments(int chapter)
    {
        List<ItemData> docs = ItemDatabase.Instance.GetDocumentsByChapter(chapter);
        foreach (ItemData doc in docs)
            AddDocument(doc.id);
    }

    public DocumentEntryUI GetEntry(int index)
    {
        if (index < 0 || index >= entries.Count) return null;
        return entries[index];
    }

    // Chamado pelo DocumentSelector sempre que a seta muda de documento
    public void UpdateDescription(int index)
    {
        if (descriptionText == null) return;

        DocumentEntryUI entry = GetEntry(index);
        if (entry == null)
        {
            descriptionText.text = "";
            return;
        }

        ItemData data = ItemDatabase.Instance.GetDocument(entry.DocumentId);
        descriptionText.text = data != null ? data.description : "";
    }
}