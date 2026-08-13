using UnityEngine;

// Coloque este script num objeto sempre ativo, junto dos outros managers
// (ex: o mesmo lugar do InventoryManager/DocumentManager).
public class ItemDropManager : MonoBehaviour
{
    public static ItemDropManager Instance { get; private set; }

    [Tooltip("Arraste aqui o PlayerOBJ, pra saber onde spawnar o item jogado fora.")]
    public Transform player;

    [Tooltip("Distância (unidades do mundo) na frente do player onde o item reaparece.")]
    public float dropDistance = 1f;

    private void Awake()
    {
        Instance = this;
    }

    // Chamado pelo InventorySelector quando o jogador joga um item fora.
    public void SpawnDroppedItem(string itemId)
    {
        if (ItemWorldPrefabDatabase.Instance == null)
        {
            Debug.LogWarning("[ItemDropManager] Nenhum ItemWorldPrefabDatabase encontrado na cena.");
            return;
        }

        GameObject prefab = ItemWorldPrefabDatabase.Instance.GetPrefab(itemId);
        if (prefab == null) return; // aviso já é logado dentro do GetPrefab

        Vector3 spawnPos = player != null
            ? player.position + (Vector3)(Random.insideUnitCircle.normalized * dropDistance)
            : Vector3.zero;

        GameObject spawned = Instantiate(prefab, spawnPos, Quaternion.identity);

        WorldItem worldItem = spawned.GetComponent<WorldItem>();
        if (worldItem != null) worldItem.itemId = itemId; // garante que bate, mesmo que o prefab venha diferente
    }
}
