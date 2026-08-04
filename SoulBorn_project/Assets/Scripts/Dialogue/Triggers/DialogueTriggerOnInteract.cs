using UnityEngine;

/// <summary>
/// Modo "Interação": o diálogo só dispara quando o InteractableZone chama
/// Interact() (jogador próximo + botão de interação pressionado).
/// Coloque este script no mesmo GameObject que o InteractableZone.
/// </summary>
public class DialogueTriggerOnInteract : DialogueTriggerBase, IInteractable
{
    [Tooltip("Arraste aqui o InteractableZone deste mesmo objeto")]
    [SerializeField] private InteractableZone interactableZone;

    public bool CanInteract => DialogueManager.Instance != null && !DialogueManager.Instance.IsDialogueActive;

    public void Interact()
    {
        if (!CanInteract) return;
        PlayDialogue(HandleDialogueFinished);
    }

    private void HandleDialogueFinished()
    {
        if (interactableZone != null)
            interactableZone.NotifyInteractionFinished();
    }
}
