using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Um "degrau" da sequência de diálogos de um NPC: qual bloco tocar nessa
/// interação, e os overrides editáveis daquele bloco especificamente.
/// </summary>
[Serializable]
public class DialogueSequenceEntry
{
    [Tooltip("Chave do bloco de diálogo para esta interação, ex: npc_dym.interacao1")]
    public string dialogueKey;

    [Tooltip("Editável sem precisar abrir o JSON. Use 'Sincronizar todos com JSON' no menu de contexto do componente.")]
    public List<DialogueLineOverride> overrides = new List<DialogueLineOverride>();
}
