using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Trigger de interação com uma SEQUÊNCIA de diálogos: a cada interação
/// nova, avança para o próximo bloco da lista (1ª interação -> primeiro
/// bloco, 2ª -> segundo, 3ª -> terceiro, etc). Ao chegar no último bloco,
/// o campo "On Sequence End" decide o que fazer:
///   - RepeatLastBlock: continua tocando o último bloco pra sempre
///     (ex: uma fala de preenchimento tipo "Vá até lá e volte depois...").
///   - StopInteraction: para de responder a interações; o indicador de
///     interação nunca mais aparece pra esse NPC.
///
/// Coloque no mesmo GameObject que o InteractableZone, no lugar do
/// DialogueTriggerOnInteract (que é pra diálogo único, sem sequência).
/// </summary>
public class DialogueTriggerOnInteractSequence : MonoBehaviour, IInteractable
{
    [Tooltip("Identificador único deste NPC, usado para salvar/carregar o progresso da conversa. Ex: 'npc_dym_prologo'")]
    [SerializeField] private string npcId;

    [Tooltip("Um bloco de diálogo por interação, na ordem: 1ª, 2ª, 3ª interação, etc.")]
    [SerializeField] private List<DialogueSequenceEntry> sequence = new List<DialogueSequenceEntry>();

    [Tooltip("O que fazer depois que o jogador já viu todos os blocos da lista")]
    [SerializeField] private DialogueSequenceEndBehaviour onSequenceEnd = DialogueSequenceEndBehaviour.RepeatLastBlock;

    [Tooltip("Arraste aqui o InteractableZone deste mesmo objeto")]
    [SerializeField] private InteractableZone interactableZone;

    private int nextIndex;
    private bool sequenceExhausted;

    private void Start()
    {
        if (string.IsNullOrEmpty(npcId))
        {
            Debug.LogWarning($"[{name}] 'Npc Id' está vazio — o progresso desta conversa não será salvo entre sessões.");
            return;
        }

        if (GameSaveManager.Instance == null) return;

        DialogueProgressEntry saved = GameSaveManager.Instance.GetDialogueProgress(npcId);
        if (saved == null) return;

        nextIndex = Mathf.Clamp(saved.nextIndex, 0, Mathf.Max(0, sequence.Count - 1));
        sequenceExhausted = saved.sequenceExhausted;
    }

    public bool CanInteract
    {
        get
        {
            if (DialogueManager.Instance == null || DialogueManager.Instance.IsDialogueActive)
                return false;

            if (sequenceExhausted && onSequenceEnd == DialogueSequenceEndBehaviour.StopInteraction)
                return false;

            return sequence != null && sequence.Count > 0;
        }
    }

    public void Interact()
    {
        if (!CanInteract) return;

        int index = Mathf.Min(nextIndex, sequence.Count - 1);
        DialogueSequenceEntry entry = sequence[index];

        if (nextIndex < sequence.Count - 1)
            nextIndex++;
        else
            sequenceExhausted = true;

        if (!string.IsNullOrEmpty(npcId) && GameSaveManager.Instance != null)
            GameSaveManager.Instance.SetDialogueProgress(npcId, nextIndex, sequenceExhausted);

        DialogueManager.Instance.PlayDialogue(entry.dialogueKey, entry.overrides, HandleDialogueFinished);
    }

    private void HandleDialogueFinished()
    {
        if (interactableZone != null)
            interactableZone.NotifyInteractionFinished();
    }

#if UNITY_EDITOR
    [ContextMenu("Sincronizar todos com JSON")]
    private void SincronizarTodosComJson()
    {
        if (sequence == null || sequence.Count == 0)
        {
            Debug.LogWarning($"[{name}] Nenhuma entrada na sequência para sincronizar.");
            return;
        }

        foreach (var entry in sequence)
        {
            if (string.IsNullOrEmpty(entry.dialogueKey))
            {
                Debug.LogWarning($"[{name}] Uma entrada da sequência está sem 'Dialogue Key', pulando.");
                continue;
            }

            var rawLines = DialogueDatabase.LoadBlockFromDisk(entry.dialogueKey);

            if (rawLines == null)
            {
                Debug.LogWarning($"[{name}] Bloco '{entry.dialogueKey}' não encontrado no dialogue.json.");
                continue;
            }

            entry.overrides = new List<DialogueLineOverride>();

            foreach (var raw in rawLines)
            {
                entry.overrides.Add(new DialogueLineOverride
                {
                    speaker = raw.speaker,
                    portrait = raw.portrait,
                    prtnumber = raw.prtnumber,
                    voice = raw.voice,
                    velocidadeDeEscrita = 30f
                });
            }
        }

        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"[{name}] Sequência sincronizada com o JSON ({sequence.Count} blocos).");
    }
#endif
}
