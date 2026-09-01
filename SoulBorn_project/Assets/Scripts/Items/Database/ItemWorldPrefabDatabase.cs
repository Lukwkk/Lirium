using System;
using System.Collections.Generic;
using UnityEngine;

// Coloque este script num GameObject sempre ativo (o mesmo lugar do
// InventoryManager/DocumentManager). Mapeia itemId -> Prefab do WorldItem
// correspondente, pra saber o que instanciar quando o jogador joga um
// item fora do inventário.
public class ItemWorldPrefabDatabase : MonoBehaviour
{
    public static ItemWorldPrefabDatabase Instance { get; private set; }

    [Serializable]
    public class Entry
    {
        [Tooltip("Precisa bater com um id de \"items\" no items.json")]
        public string itemId;

        [Tooltip("Prefab com o WorldItem já configurado (Sprite Renderer + Box Collider 2D trigger + itemId preenchido)")]
        public GameObject prefab;
    }

    [Tooltip("Um prefab por item que pode ser jogado fora e reaparecer no mundo")]
    public List<Entry> entries = new List<Entry>();

    private Dictionary<string, GameObject> prefabsById;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        prefabsById = new Dictionary<string, GameObject>();
        foreach (Entry entry in entries)
        {
            if (string.IsNullOrEmpty(entry.itemId) || entry.prefab == null) continue;

            if (!prefabsById.ContainsKey(entry.itemId))
                prefabsById.Add(entry.itemId, entry.prefab);
            else
                Debug.LogWarning($"[ItemWorldPrefabDatabase] Id duplicado: {entry.itemId}");
        }
    }

    public GameObject GetPrefab(string itemId)
    {
        if (prefabsById != null && prefabsById.TryGetValue(itemId, out GameObject prefab))
            return prefab;

        Debug.LogWarning($"[ItemWorldPrefabDatabase] Nenhum prefab configurado para o item '{itemId}'.");
        return null;
    }
}
