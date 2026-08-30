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

    [Tooltip("Se marcado, este diálogo só toca UMA vez por save (ex: evento de história, documento lido). Nas próximas interações, não faz mais nada.")]
    [SerializeField] private bool eventoUnico = false;

    [Tooltip("Id único desta flag de história (só usado se \"Evento Unico\" estiver marcado). Ex: \"prologo_leu_carta\"")]
    [SerializeField] private string flagId;

    public bool CanInteract
    {
        get
        {
            if (DialogueManager.Instance == null || DialogueManager.Instance.IsDialogueActive)
                return false;

            if (eventoUnico && GameSaveManager.Instance != null && GameSaveManager.Instance.TemFlag(flagId))
                return false;

            return true;
        }
    }

    public void Interact()
    {
        if (!CanInteract) return;
        PlayDialogue(HandleDialogueFinished);
    }

    private void HandleDialogueFinished()
    {
        if (interactableZone != null)
            interactableZone.NotifyInteractionFinished();

        // Marca a flag de evento único (em memória) antes do save, pra ela já ir junto.
        if (eventoUnico && GameSaveManager.Instance != null)
            GameSaveManager.Instance.DefinirFlag(flagId);

        // Interagir com um NPC/objeto (diálogo) é um dos 3 gatilhos de save do jogo.
        // IMPORTANTE: grava em disco AGORA, sempre — mesmo que "Salvar Ao
        // Interagir" esteja desmarcado. Sem isso, um "Evento Unico" marcado
        // aqui só ficava em memória, e recarregar o save antes do próximo
        // autosave fazia a flag sumir — o diálogo único voltava a poder
        // tocar de novo. "salvarAoInteragir" agora só decide se mostra o
        // aviso "Salvando..." na tela.
        if (GameSaveManager.Instance != null)
            GameSaveManager.Instance.SaveCurrent(avisar: salvarAoInteragir);
    }
}
