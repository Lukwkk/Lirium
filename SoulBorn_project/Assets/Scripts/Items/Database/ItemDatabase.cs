using System.Collections.Generic;
using UnityEngine;

// Carrega Assets/Resources/Items/items.json e permite buscar itens e documentos por id.
// Coloque este script em um GameObject vazio na cena (ex: dentro de "Entity" ou "GameplayGeneral").
public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase Instance { get; private set; }

    // Caminho relativo dentro de uma pasta "Resources" (sem extensão .json)
    [SerializeField] private string jsonResourcePath = "Items/items";

    private Dictionary<string, ItemData> itemsById = new Dictionary<string, ItemData>();
    private Dictionary<string, ItemData> documentsById = new Dictionary<string, ItemData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadDatabase();
    }

    private void LoadDatabase()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(jsonResourcePath);
        if (jsonFile == null)
        {
            Debug.LogError($"[ItemDatabase] Não encontrei o arquivo em Resources/{jsonResourcePath}.json");
            return;
        }

        ItemDatabaseWrapper wrapper = JsonUtility.FromJson<ItemDatabaseWrapper>(jsonFile.text);

        itemsById.Clear();
        FillDictionary(itemsById, wrapper.items, "items");

        documentsById.Clear();
        FillDictionary(documentsById, wrapper.documents, "documents");
    }

    private void FillDictionary(Dictionary<string, ItemData> target, List<ItemData> source, string listName)
    {
        if (source == null) return;

        foreach (ItemData data in source)
        {
            if (!target.ContainsKey(data.id))
                target.Add(data.id, data);
            else
                Debug.LogWarning($"[ItemDatabase] Id duplicado em \"{listName}\": {data.id}");
        }
    }

    // Retorna um item (não documento) pelo id, ou null se não existir
    public ItemData GetItem(string id)
    {
        if (itemsById.TryGetValue(id, out ItemData data))
            return data;

        Debug.LogWarning($"[ItemDatabase] Item com id '{id}' não encontrado em \"items\".");
        return null;
    }

    // Retorna um documento pelo id, ou null se não existir
    public ItemData GetDocument(string id)
    {
        if (documentsById.TryGetValue(id, out ItemData data))
            return data;

        Debug.LogWarning($"[ItemDatabase] Documento com id '{id}' não encontrado em \"documents\".");
        return null;
    }

    // Útil pra tela de Inventário: itens de um capítulo específico
    public List<ItemData> GetItemsByChapter(int chapter)
    {
        return FilterByChapter(itemsById, chapter);
    }

    // Útil pra tela de Documentos: documentos de um capítulo específico
    public List<ItemData> GetDocumentsByChapter(int chapter)
    {
        return FilterByChapter(documentsById, chapter);
    }

    private List<ItemData> FilterByChapter(Dictionary<string, ItemData> source, int chapter)
    {
        List<ItemData> result = new List<ItemData>();
        foreach (ItemData data in source.Values)
        {
            if (data.chapter == chapter)
                result.Add(data);
        }
        return result;
    }
}
