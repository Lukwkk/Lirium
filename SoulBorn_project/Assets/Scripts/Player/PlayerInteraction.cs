using UnityEngine;
using UnityEngine.InputSystem;

// Coloque este script no GameObject do jogador (PlayerOBJ).
// Ele guarda qual WorldItem está por perto e reage quando aperta a tecla de
// interação configurada (via KeybindManager) ou o botão de interação do controle.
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
        // Sem pegar itens enquanto a personagem está caída/levantando (introdução do capítulo).
        if (ChapterEntryPoint.IsPlayingIntro) return;

        if (nearbyItem == null) return;

        if (InteractPressed())
        {
            nearbyItem.Interact();
        }
    }

    // Verifica se o jogador apertou o botão de interação:
    // teclado (tecla configurável via KeybindManager, padrão F) ou
    // controle (botão West: X no Xbox / Quadrado no PS).
    private bool InteractPressed()
    {
        bool keyboardPressed = KeybindManager.Instance != null
            && KeybindManager.Instance.WasPressedThisFrame("Interact");

        bool gamepadPressed = Gamepad.current != null
            && Gamepad.current.buttonWest.wasPressedThisFrame;

        return keyboardPressed || gamepadPressed;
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