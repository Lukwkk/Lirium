using UnityEngine;

// Coloque este script no GameObject do item no mundo
// (o mesmo que tem o Sprite Renderer e o Box Collider 2D "Is Trigger" marcado).
public class WorldItem : MonoBehaviour
{
    [Tooltip("Precisa bater com um dos ids de \"items\" no items.json")]
    public string itemId;

    [Tooltip("Tag usada pelo GameObject do jogador (PlayerOBJ)")]
    public string playerTag = "Player";

    [Header("Save")]
    [Tooltip("Se marcado, pegar este item dispara um save automático (gatilho 2). Deixe desmarcado pra itens comuns/sem importância na história.")]
    public bool salvarAoInteragir = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (PlayerInteraction.Instance != null)
            PlayerInteraction.Instance.SetNearbyItem(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (PlayerInteraction.Instance != null)
            PlayerInteraction.Instance.ClearNearbyItem(this);
    }

    // Chamado pelo PlayerInteraction quando o jogador aperta E perto deste item.
    // Não deixa pegar se já tiver um diálogo rolando na tela.
    public void Interact()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
            return;

        ItemData data = ItemDatabase.Instance.GetItem(itemId);
        if (data == null) return;

        bool added = InventoryManager.Instance.AddItem(itemId);
        if (!added) return; // inventário cheio, item continua no mundo

        if (PlayerInteraction.Instance != null)
            PlayerInteraction.Instance.ClearNearbyItem(this);

        gameObject.SetActive(false);
        // Se preferir remover de vez em vez de apenas desativar, use:
        // Destroy(gameObject);

        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowSystemMessage($"Você pegou: {data.name}");

        // Interagir com um item é um dos 3 gatilhos de save do jogo — só se marcado neste item.
        if (salvarAoInteragir && GameSaveManager.Instance != null)
            GameSaveManager.Instance.SaveCurrent();
    }
}
