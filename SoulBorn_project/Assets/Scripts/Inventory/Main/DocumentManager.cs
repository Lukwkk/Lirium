using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Coloque este script no GameObject "DocumentsPage".
public class DocumentManager : MonoBehaviour
{
    private static DocumentManager _instance;

    // Mesmo caso do InventoryManager: este script fica dentro de um painel do
    // menu in-game que só é ativado quando o jogador abre o menu, então o
    // Awake() dele pode nunca ter rodado ainda quando algo pedir a Instance.
    public static DocumentManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindFirstObjectByType<DocumentManager>(FindObjectsInactive.Include);
            return _instance;
        }
        private set { _instance = value; }
    }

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
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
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