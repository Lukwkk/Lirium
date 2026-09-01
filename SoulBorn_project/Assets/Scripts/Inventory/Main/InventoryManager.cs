using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Coloque este script no GameObject "InventoryPage" (ou em "SlotItem").
// Arraste item1..item13 no array "slots" pelo Inspector, na ordem.
public class InventoryManager : MonoBehaviour
{
    private static InventoryManager _instance;

    // IMPORTANTE: este script fica dentro do painel "InventoryPage", que só é
    // ativado quando o jogador abre o menu in-game. Enquanto o menu nunca foi
    // aberto, o Awake() deste objeto nunca roda (Unity não chama Awake em
    // objetos desativados por causa de um PAI inativo), e "Instance" ficaria
    // null pra sempre — quebrando a coleta de itens (NullReferenceException)
    // pra quem tenta pegar algo antes de abrir o menu pelo menos uma vez.
    // Por isso, se ninguém ainda "acordou" o componente, procuramos ele
    // manualmente (inclusive desativado) na primeira vez que algo pedir a
    // Instance. Depois disso, o Awake() normal assume e mantém tudo certinho.
    public static InventoryManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindFirstObjectByType<InventoryManager>(FindObjectsInactive.Include);
            return _instance;
        }
        private set { _instance = value; }
    }

    [Tooltip("Arraste aqui os GameObjects item1 até item13, na ordem.")]
    public ItemSlotUI[] slots;

    [Tooltip("Arraste aqui o GameObject txtDescription (TextMeshPro).")]
    public TMP_Text descriptionText;

    [Tooltip("Arraste aqui o Image que mostra o ícone do item selecionado (ex: ImageItem).")]
    public Image iconImage;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Chamado pelo WorldItem quando o jogador aperta E e pega o item.
    // Sempre preenche o primeiro slot vazio, então os itens ficam sempre
    // "grudados" no começo da lista, sem buracos no meio.
    public bool AddItem(string itemId)
    {
        ItemData data = ItemDatabase.Instance.GetItem(itemId);
        if (data == null) return false;

        foreach (ItemSlotUI slot in slots)
        {
            if (slot.IsEmpty)
            {
                slot.SetItem(data);
                return true;
            }
        }

        Debug.Log("[InventoryManager] Inventário cheio, não foi possível pegar o item.");
        return false;
    }

    // Remove o item de um slot (usado no "Throw Away") e COMPACTA os demais,
    // pra nunca sobrar um buraco vazio no meio dos itens que a seta precisaria pular.
    // Retorna o id do item removido (ou null se não havia nada nesse slot),
    // pra quem chamou poder recolocá-lo no mundo, por exemplo.
    public string RemoveItem(int slotIndex)
    {
        if (!IsValidIndex(slotIndex) || slots[slotIndex].IsEmpty) return null;

        string removedId = slots[slotIndex].ItemId;

        List<string> remainingIds = new List<string>();
        foreach (ItemSlotUI slot in slots)
        {
            if (!slot.IsEmpty) remainingIds.Add(slot.ItemId);
        }
        remainingIds.RemoveAt(slotIndex);

        foreach (ItemSlotUI slot in slots) slot.Clear();

        for (int i = 0; i < remainingIds.Count; i++)
        {
            ItemData data = ItemDatabase.Instance.GetItem(remainingIds[i]);
            if (data != null) slots[i].SetItem(data);
        }

        return removedId;
    }

    // Quantos slots estão ocupados agora (usado pelo InventorySelector pra
    // saber até onde a seta pode se mover)
    public int GetOccupiedCount()
    {
        int count = 0;
        foreach (ItemSlotUI slot in slots)
        {
            if (!slot.IsEmpty) count++;
        }
        return count;
    }

    // Chamado pelo InventorySelector sempre que a seta muda de slot.
    public void UpdateDescription(int slotIndex)
    {
        if (descriptionText == null) return;

        if (!IsValidIndex(slotIndex) || slots[slotIndex].IsEmpty)
        {
            descriptionText.text = "";
            return;
        }

        ItemData data = ItemDatabase.Instance.GetItem(slots[slotIndex].ItemId);
        descriptionText.text = data != null ? data.description : "";
    }

    // Chamado pelo InventorySelector sempre que a seta muda de slot.
    // Troca o Sprite do Image pro ícone do item selecionado (ou esconde,
    // se o slot estiver vazio / o ícone não existir).
    public void UpdateIcon(int slotIndex)
    {
        if (iconImage == null) return;

        if (!IsValidIndex(slotIndex) || slots[slotIndex].IsEmpty)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
            return;
        }

        Sprite sprite = ItemIconLoader.GetSprite(slots[slotIndex].ItemId);
        iconImage.sprite = sprite;
        iconImage.enabled = sprite != null;
    }

    private bool IsValidIndex(int index)
    {
        return slots != null && index >= 0 && index < slots.Length;
    }

    // --- Save / Load ---

    /// <summary>Retorna os ids dos itens ocupados, na ordem dos slots (sem buracos).
    /// Usado pelo GameSaveManager pra gravar o inventário no save.</summary>
    public List<string> GetInventorySnapshot()
    {
        List<string> ids = new List<string>();
        foreach (ItemSlotUI slot in slots)
        {
            if (!slot.IsEmpty) ids.Add(slot.ItemId);
        }
        return ids;
    }

    /// <summary>Limpa o inventário atual e recoloca os itens do save, na mesma ordem.
    /// Chamado pelo ChapterEntryPoint ao entrar na cena de gameplay.</summary>
    public void RestoreInventory(List<string> itemIds)
    {
        foreach (ItemSlotUI slot in slots) slot.Clear();

        if (itemIds == null) return;

        foreach (string id in itemIds)
        {
            if (!string.IsNullOrEmpty(id)) AddItem(id);
        }
    }
}