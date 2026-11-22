using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Sistema genérico de interação: detecta o player entrando/saindo de uma
/// área, mostra/esconde o indicador, e chama Interact() no comportamento
/// associado (que pode ser um diálogo, um baú, uma alavanca, etc).
/// Não sabe nada sobre diálogo — é totalmente independente.
/// Coloque no mesmo GameObject que o Collider2D (Trigger) do NPC/objeto.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class InteractableZone : MonoBehaviour
{
    [Tooltip("Componente que implementa IInteractable (ex: DialogueTriggerOnInteract)")]
    [SerializeField] private MonoBehaviour interactableBehaviour;

    [SerializeField] private InteractionIndicator indicator;

    [Tooltip("Tecla (teclado) usada para interagir")]
    [SerializeField] private Key interactKey = Key.E;

    private IInteractable interactable;
    private bool playerInside;

    private void Awake()
    {
        interactable = interactableBehaviour as IInteractable;

        if (interactable == null)
            Debug.LogError($"[{name}] O campo 'interactableBehaviour' precisa implementar IInteractable.");
    }

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        ShowIndicatorIfPossible();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;
        indicator?.Hide();
    }

    private void Update()
    {
        // Sem interagir com nada enquanto a personagem está caída/levantando (introdução do capítulo).
        if (ChapterEntryPoint.IsPlayingIntro) return;

        if (!playerInside || interactable == null) return;
        if (!interactable.CanInteract) return;

        bool interactPressed = Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame;

        if (!interactPressed && Gamepad.current != null)
            interactPressed = Gamepad.current.buttonSouth.wasPressedThisFrame;

        if (interactPressed)
        {
            indicator?.Hide();
            interactable.Interact();
        }
    }

    private void ShowIndicatorIfPossible()
    {
        if (interactable != null && interactable.CanInteract)
            indicator?.Show();
    }

    /// <summary>Chamado pelo comportamento interagível (ex: diálogo) quando a ação/diálogo termina.</summary>
    public void NotifyInteractionFinished()
    {
        if (playerInside)
            ShowIndicatorIfPossible();
    }
}
