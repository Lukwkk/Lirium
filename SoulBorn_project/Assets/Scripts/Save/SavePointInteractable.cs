using UnityEngine;

/// <summary>
/// Ponto de save manual: o jogador precisa se aproximar e apertar o botão de
/// interação (igual um NPC de diálogo). Funciona com o InteractableZone que
/// já existe no projeto. Ao interagir, salva o progresso na hora.
///
/// MONTAGEM NO EDITOR (igual um NPC de diálogo por interação):
/// 1. Crie um GameObject no mundo (com sprite de "totem"/"fogueira"/objeto
///    de save, se quiser um visual).
/// 2. Adicione um Collider2D (Is Trigger) e o componente InteractableZone.
/// 3. Coloque este script no MESMO GameObject.
/// 4. No InteractableZone, arraste este próprio GameObject no campo
///    "Interactable Behaviour" (ele implementa IInteractable).
/// 5. Preencha "checkpointId" e "chapterId" desse ponto de save.
/// </summary>
public class SavePointInteractable : MonoBehaviour, IInteractable
{
    [Header("Identificação do ponto de save")]
    [SerializeField] private string checkpointId;
    [SerializeField] private string chapterId;
    [SerializeField] private string subChapterId = "";
    [SerializeField] private string characterId = "";

    [Header("Referências (opcional)")]
    [Tooltip("Arraste aqui o InteractableZone deste mesmo objeto, se quiser reesconder o indicador depois de salvar")]
    [SerializeField] private InteractableZone interactableZone;

    // Pode salvar de novo quantas vezes quiser (diferente do checkpoint automático).
    public bool CanInteract =>
        DialogueManager.Instance == null || !DialogueManager.Instance.IsDialogueActive;

    public void Interact()
    {
        if (!CanInteract) return;

        if (GameSaveManager.Instance == null)
        {
            Debug.LogWarning($"[SavePointInteractable] Nenhum GameSaveManager na cena, ponto de save '{checkpointId}' não salvou.");
            return;
        }

        GameSaveManager.Instance.SalvarProgresso(chapterId, subChapterId, characterId, checkpointId, transform.position.x, transform.position.y);

        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowSystemMessage("Progresso salvo!");

        if (interactableZone != null)
            interactableZone.NotifyInteractionFinished();
    }
}
