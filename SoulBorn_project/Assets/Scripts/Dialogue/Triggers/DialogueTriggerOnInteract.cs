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

    [Header("Save")]
    [Tooltip("Se marcado, terminar este diálogo dispara um save automático (gatilho 2). Deixe desmarcado pra falas rápidas/sem importância na história.")]
    [SerializeField] private bool salvarAoInteragir = false;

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

        // Interagir com um NPC/objeto (diálogo) é um dos 3 gatilhos de save do jogo — só se marcado neste diálogo.
        if (salvarAoInteragir && GameSaveManager.Instance != null)
            GameSaveManager.Instance.SaveCurrent();
    }
}
