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
        if (Instance != null && Instance != this)
        {
            // Mesmo problema do MenuFadeController: como este script mora no
            // "Menu" (persistente entre cenas), sem essa checagem a Instance
            // seria sobrescrita por uma cópia nova a cada recarga da gameplay
            // e ficaria "morta" assim que essa cópia fosse destruída logo em
            // seguida (pelo MenuAvailability, no mesmo GameObject).
            Destroy(gameObject);
            return;
        }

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

        // O Player é recriado toda vez que a cena de gameplay recarrega (sair e
        // voltar pro mesmo save, por exemplo), mas este manager é persistente —
        // então a referência arrastada no Inspector pode ficar obsoleta. Se
        // sumiu, procura de novo pela tag antes de desistir.
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        Vector3 spawnPos = player != null
            ? player.position + (Vector3)(Random.insideUnitCircle.normalized * dropDistance)
            : Vector3.zero;

        GameObject spawned = Instantiate(prefab, spawnPos, Quaternion.identity);

        WorldItem worldItem = spawned.GetComponent<WorldItem>();
        if (worldItem != null) worldItem.itemId = itemId; // garante que bate, mesmo que o prefab venha diferente
    }
}
