using System;

/// <summary>
/// Progresso de diálogo de UM NPC, salvo dentro do SaveData.
/// "npcId" é um identificador único definido por você em cada
/// DialogueTriggerOnInteractSequence (ex: "npc_dym_prologo").
/// </summary>
[Serializable]
public class DialogueProgressEntry
{
    public string npcId;
    public int nextIndex;
    public bool sequenceExhausted;
}
