using UnityEngine;
using UnityEngine.InputSystem;

// Coloque este script no GameObject do jogador (PlayerOBJ).
// Ele guarda qual WorldItem está por perto e reage quando aperta E.
public class PlayerInteraction : MonoBehaviour
{
    public static PlayerInteraction Instance { get; private set; }

    private WorldItem nearbyItem;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (nearbyItem == null) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            nearbyItem.Interact();
        }
    }

    // Chamado pelo WorldItem quando o player entra na área de trigger dele
    public void SetNearbyItem(WorldItem item)
    {
        nearbyItem = item;
    }

    // Chamado pelo WorldItem quando o player sai da área, ou depois de pegar o item
    public void ClearNearbyItem(WorldItem item)
    {
        if (nearbyItem == item) nearbyItem = null;
    }
}
