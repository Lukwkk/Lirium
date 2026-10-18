using UnityEngine;

// Coloque este script no GameObject do item no mundo
// (o mesmo que tem o Sprite Renderer e o Box Collider 2D "Is Trigger" marcado).
public class WorldItem : MonoBehaviour
{
    [Tooltip("Precisa bater com um dos ids de \"items\" no items.json")]
    public string itemId;

    [Tooltip("Id ÚNICO deste item no mundo (diferente por instância, mesmo que dois itens tenham o mesmo itemId). Ex: \"prologo_diario_mesa\". Usado pra este objeto não reaparecer depois de coletado.")]
    public string uniqueId;

    [Tooltip("Tag usada pelo GameObject do jogador (PlayerOBJ)")]
    public string playerTag = "Player";

    [Header("Save")]
    [Tooltip("Se marcado, pegar este item dispara um save automático (gatilho 2). Deixe desmarcado pra itens comuns/sem importância na história.")]
    public bool salvarAoInteragir = false;

    private void Awake()
    {
        // BUGFIX (duplicação de itens): se "Unique Id" ficar vazio no Inspector
        // (ex: prefab salvo antes desse campo existir, ou item esquecido sem
        // preencher), GameSaveManager.MarcarItemColetado/ItemJaColetado
        // ignoram silenciosamente qualquer uniqueId vazio — o item nunca é
        // marcado como coletado e volta a aparecer (e pode ser pego de novo,
        // duplicando: um no inventário, outro no chão).
        //
        // Pra nunca mais quebrar por esse motivo, se o campo estiver vazio a
        // gente gera um id estável sozinho (cena + caminho na Hierarchy) e
        // avisa no Console. Esse id só muda se o objeto for renomeado ou
        // movido de pai na Hierarchy — então o ideal continua sendo
        // preencher "Unique Id" manualmente no Inspector pros itens
        // importantes da história, pra não depender disso.
        if (string.IsNullOrEmpty(uniqueId))
        {
            uniqueId = GerarUniqueIdAutomatico();
            Debug.LogWarning($"[WorldItem] '{gameObject.name}' (itemId='{itemId}') está sem \"Unique Id\" preenchido no Inspector. " +
                              $"Gerei um automaticamente ('{uniqueId}') pra ele não duplicar, mas preencha um id fixo manualmente assim que possível.");
        }
    }

    private string GerarUniqueIdAutomatico()
    {
        string cena = gameObject.scene.IsValid() ? gameObject.scene.name : "cena_desconhecida";

        string caminho = gameObject.name;
        Transform pai = transform.parent;
        while (pai != null)
        {
            caminho = pai.name + "/" + caminho;
            pai = pai.parent;
        }

        return $"{cena}/{caminho}";
    }

    private void Start()
    {
        // Se este item já foi coletado num save anterior, some com ele antes
        // do jogador conseguir vê-lo.
        if (GameSaveManager.Instance != null && GameSaveManager.Instance.ItemJaColetado(uniqueId))
            gameObject.SetActive(false);
    }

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
        {
            // Mesmo ícone que o inventário usa: Resources/Sprites/items/{itemId}.png
            Sprite icon = ItemIconLoader.GetSprite(itemId);
            DialogueManager.Instance.ShowSystemMessage($"Você pegou: {data.name}", icon: icon);
        }

        // Marca como coletado (em memória) pra este item nunca mais reaparecer no mundo.
        if (GameSaveManager.Instance != null)
        {
            GameSaveManager.Instance.MarcarItemColetado(uniqueId);

            // IMPORTANTE: grava em disco AGORA, sempre — mesmo que "Salvar Ao
            // Interagir" esteja desmarcado. Antes, só marcava em memória nesse
            // caso, e se o jogador recarregasse o save antes do próximo
            // autosave, o item "descoletado" voltava a aparecer no mundo e
            // podia ser pego de novo (duplicando ele). "salvarAoInteragir"
            // agora só decide se mostra o aviso "Salvando..." na tela.
            GameSaveManager.Instance.SaveCurrent(avisar: salvarAoInteragir);
        }
    }
}
