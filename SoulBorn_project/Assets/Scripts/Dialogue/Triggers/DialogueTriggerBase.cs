using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base comum para os dois modos de ativação de diálogo (aproximação e
/// interação). Guarda a chave do bloco e a lista de overrides editáveis
/// no Inspector, sem precisar tocar no dialogue.json.
/// </summary>
public abstract class DialogueTriggerBase : MonoBehaviour
{
    [Tooltip("Chave do bloco de diálogo, ex: prologo.blocodefala1")]
    [SerializeField] protected string dialogueKey;

    [Tooltip("Editável sem precisar abrir o JSON. Use o menu de contexto (⋮) do componente -> 'Sincronizar com JSON' para gerar/atualizar esta lista.")]
    [SerializeField] protected List<DialogueLineOverride> overrides = new List<DialogueLineOverride>();

    protected virtual void PlayDialogue(Action onFinished = null)
    {
        if (string.IsNullOrEmpty(dialogueKey))
        {
            Debug.LogError($"[{name}] dialogueKey não foi definido.");
            return;
        }

        if (DialogueManager.Instance == null)
        {
            Debug.LogError($"[{name}] Nenhum DialogueManager encontrado na cena.");
            return;
        }

        DialogueManager.Instance.PlayDialogue(dialogueKey, overrides, onFinished);
    }

#if UNITY_EDITOR
    [ContextMenu("Sincronizar com JSON")]
    private void SincronizarComJson()
    {
        if (string.IsNullOrEmpty(dialogueKey))
        {
            Debug.LogWarning($"[{name}] Defina o campo 'dialogueKey' antes de sincronizar.");
            return;
        }

        var rawLines = DialogueDatabase.LoadBlockFromDisk(dialogueKey);

        if (rawLines == null)
        {
            Debug.LogWarning($"[{name}] Bloco '{dialogueKey}' não encontrado no dialogue.json.");
            return;
        }

        overrides = new List<DialogueLineOverride>();

        foreach (var raw in rawLines)
        {
            overrides.Add(new DialogueLineOverride
            {
                speaker = raw.speaker,
                portrait = raw.portrait,
                prtnumber = raw.prtnumber,
                voice = raw.voice,
                velocidadeDeEscrita = 30f
            });
        }

        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"[{name}] {overrides.Count} falas sincronizadas a partir do bloco '{dialogueKey}'.");
    }
#endif
}
