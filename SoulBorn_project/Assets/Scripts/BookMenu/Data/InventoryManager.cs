using System;
using System.Collections.Generic;
using UnityEngine;

// ============================================================================
// INVENTÁRIO — só DADOS (lista de ids dos itens carregados). Não tem nenhuma
// referência de UI: quem mostra os itens é o ItemsPage. Por isso não existe mais
// "array de slots pra arrastar" — não tem o que configurar errado.
//
// Fica no GameObject "Menu" (sempre ativo).
//
// API PÚBLICA MANTIDA (outros scripts do projeto dependem):
//   AddItem(string itemId) -> bool                 (WorldItem)
//   GetInventorySnapshot() -> List<string>         (GameSaveManager)
//   RestoreInventory(List<string> itemIds)         (ChapterEntryPoint)
// ============================================================================
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Tooltip("Quantos itens o jogador pode carregar ao mesmo tempo (antes eram os 8 slots).")]
    [SerializeField, Min(1)] private int maxItems = 8;

    [Header("Teste")]
    [Tooltip("Usado pelo menu de contexto 'Adicionar item de teste' (clique com o botão direito no título do componente, em Play Mode).")]
    [SerializeField] private string debugItemId = "key_rusty";

    private readonly List<string> itemIds = new List<string>();

    public IReadOnlyList<string> ItemIds => itemIds;
    public int Count => itemIds.Count;
    public int MaxItems => maxItems;
    public bool IsFull => itemIds.Count >= maxItems;

    /// <summary>Disparado sempre que a lista muda (item entrou, saiu ou foi restaurado).</summary>
    public event Action Changed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[InventoryManager] Já existe uma instância — removendo este componente duplicado.");
            Destroy(this); // só o componente, nunca o GameObject inteiro
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>Chamado pelo WorldItem ao pegar um item do mundo. Devolve false (e o item
    /// continua no mundo) se o inventário está cheio ou o item não existe no items.json.</summary>
    public bool AddItem(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return false;

        if (ItemDatabase.Instance == null)
        {
            Debug.LogError("[InventoryManager] ItemDatabase.Instance está nulo — ele vem da cena inicial (Startup). Abriu a GameplayGeneral direto no Editor?");
            return false;
        }

        if (ItemDatabase.Instance.GetItem(itemId) == null)
        {
            Debug.LogError($"[InventoryManager] AddItem: '{itemId}' não existe no items.json.");
            return false;
        }

        if (IsFull)
        {
            Debug.Log("[InventoryManager] Inventário cheio, não foi possível pegar o item.");
            return false;
        }

        itemIds.Add(itemId);
        Changed?.Invoke();
        return true;
    }

    /// <summary>Remove o item da posição e devolve o id dele (ou null se a posição não existe).</summary>
    public string RemoveItemAt(int index)
    {
        if (index < 0 || index >= itemIds.Count) return null;

        string removed = itemIds[index];
        itemIds.RemoveAt(index);
        Changed?.Invoke();
        return removed;
    }

    /// <summary>Remove a primeira ocorrência do id. Devolve true se removeu.</summary>
    public bool RemoveItem(string itemId)
    {
        int index = itemIds.IndexOf(itemId);
        if (index < 0) return false;

        RemoveItemAt(index);
        return true;
    }

    public bool HasItem(string itemId)
    {
        return itemIds.Contains(itemId);
    }

    // --- Save / Load ---

    /// <summary>Ids dos itens, na ordem. Usado pelo GameSaveManager ao salvar.</summary>
    public List<string> GetInventorySnapshot()
    {
        return new List<string>(itemIds);
    }

    /// <summary>Troca o inventário atual pelos itens do save, na mesma ordem.
    /// Chamado pelo ChapterEntryPoint ao entrar na cena de gameplay.
    /// Ids são mantidos mesmo se o ItemDatabase ainda não carregou — assim um save
    /// nunca perde item só por causa da ordem de inicialização.</summary>
    public void RestoreInventory(List<string> savedIds)
    {
        itemIds.Clear();

        if (savedIds != null)
        {
            foreach (string id in savedIds)
            {
                if (!string.IsNullOrEmpty(id)) itemIds.Add(id);
            }
        }

        if (itemIds.Count > maxItems)
            Debug.LogWarning($"[InventoryManager] O save tem {itemIds.Count} itens, mais que o máximo ({maxItems}). Mantive todos.");

        Changed?.Invoke();
    }

    [ContextMenu("Adicionar item de teste")]
    private void DebugAddItem()
    {
        bool added = AddItem(debugItemId);
        Debug.Log($"[InventoryManager] Item de teste '{debugItemId}' adicionado? {added}");
    }
}
