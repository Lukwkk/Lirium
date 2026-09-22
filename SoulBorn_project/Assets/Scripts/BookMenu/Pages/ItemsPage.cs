using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ============================================================================
// ABA ITENS
//   Esquerda: lista dos itens que o jogador está carregando.
//   Direita : ícone, nome e descrição do item selecionado + botão "Jogar fora".
// ============================================================================
public class ItemsPage : BookPage
{
    [Header("Página esquerda")]
    [SerializeField] private BookListView itemList;

    [Header("Página direita")]
    [SerializeField] private BookDetailPanel detail;
    [SerializeField] private Button throwAwayButton;

    private InventoryManager inventory;

    protected override void Awake()
    {
        base.Awake();

        if (itemList != null) itemList.SelectionChanged += OnSelectionChanged;
        if (throwAwayButton != null) throwAwayButton.onClick.AddListener(ThrowAwaySelected);
    }

    private void OnDestroy()
    {
        if (itemList != null) itemList.SelectionChanged -= OnSelectionChanged;
        if (throwAwayButton != null) throwAwayButton.onClick.RemoveListener(ThrowAwaySelected);
        Unsubscribe();
    }

    protected override void OnShown()
    {
        inventory = InventoryManager.Instance;
        if (inventory == null)
        {
            Debug.LogError("[ItemsPage] InventoryManager.Instance está nulo — falta o componente InventoryManager no objeto 'Menu'.");
            if (detail != null) detail.ShowEmpty();
            return;
        }

        inventory.Changed -= OnInventoryChanged;
        inventory.Changed += OnInventoryChanged;

        Rebuild(0);
    }

    protected override void OnHidden()
    {
        Unsubscribe();
    }

    public override void FocusDefault()
    {
        if (itemList != null) itemList.FocusSelected();
    }

    private void Unsubscribe()
    {
        if (inventory != null) inventory.Changed -= OnInventoryChanged;
    }

    private void OnInventoryChanged()
    {
        Rebuild(itemList != null ? itemList.SelectedIndex : 0);

        // A linha em foco foi destruída no rebuild — devolve o foco pra lista.
        if (IsShown) FocusDefault();
    }

    private void Rebuild(int preferredIndex)
    {
        if (itemList == null || inventory == null) return;

        List<BookListEntry> entries = new List<BookListEntry>();
        foreach (string id in inventory.ItemIds)
        {
            ItemData data = ItemDatabase.Instance != null ? ItemDatabase.Instance.GetItem(id) : null;
            entries.Add(new BookListEntry(data != null ? data.name : id, ItemIconLoader.GetSprite(id)));
        }

        itemList.Populate(entries, preferredIndex);
    }

    private void OnSelectionChanged(int index)
    {
        bool hasSelection = inventory != null && index >= 0 && index < inventory.ItemIds.Count;

        if (throwAwayButton != null) throwAwayButton.interactable = hasSelection;

        if (detail == null) return;

        if (!hasSelection)
        {
            detail.ShowEmpty();
            return;
        }

        string id = inventory.ItemIds[index];
        ItemData data = ItemDatabase.Instance != null ? ItemDatabase.Instance.GetItem(id) : null;

        detail.Show(
            ItemIconLoader.GetSprite(id),
            data != null ? data.name : id,
            null,
            data != null ? data.description : string.Empty);
    }

    // "Jogar fora": tira do inventário e faz o item reaparecer no mundo, perto do jogador.
    private void ThrowAwaySelected()
    {
        if (inventory == null || itemList == null) return;

        int index = itemList.SelectedIndex;
        if (index < 0 || index >= inventory.ItemIds.Count) return;

        string id = inventory.ItemIds[index];

        // Confere ANTES de remover: se não tem como o item reaparecer no mundo, ele não
        // pode sumir do inventário (senão o jogador perderia o item pra sempre).
        if (ItemDropManager.Instance == null)
        {
            Debug.LogError("[ItemsPage] ItemDropManager.Instance está nulo — mantenha o componente ItemDropManager no objeto 'Menu'. O item NÃO foi removido.");
            return;
        }
        if (ItemWorldPrefabDatabase.Instance == null || ItemWorldPrefabDatabase.Instance.GetPrefab(id) == null)
        {
            Debug.LogWarning($"[ItemsPage] Não há prefab de mundo configurado pro item '{id}' (ItemWorldPrefabDatabase). O item NÃO foi removido.");
            return;
        }

        inventory.RemoveItemAt(index);          // dispara Changed -> a lista se refaz sozinha
        ItemDropManager.Instance.SpawnDroppedItem(id);
    }
}
