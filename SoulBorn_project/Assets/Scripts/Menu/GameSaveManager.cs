using System.IO;
using UnityEngine;

/// <summary>
/// Mantém em memória o save do slot ATUALMENTE em uso durante o gameplay,
/// e permite ler/escrever progresso nele (posição, capítulo, progresso de
/// diálogo dos NPCs, etc). É a peça que faltava entre "criar/deletar save"
/// (NewGame.cs / DeleteSave.cs, feitos só pro menu) e o jogo em si.
///
/// Coloque este script no mesmo GameManager persistente (o que já tem
/// LocalizationManager, DialogueDatabase, DialogueManager).
/// </summary>
public class GameSaveManager : MonoBehaviour
{
    public static GameSaveManager Instance { get; private set; }

    public int CurrentSlot { get; private set; } = -1;
    public SaveData CurrentSave { get; private set; }

    /// <summary>Disparado toda vez que o jogo salva de fato em disco (os 3 gatilhos passam por aqui).
    /// Ex: SaveIndicatorUI se inscreve nisso pra mostrar "Salvando..." na tela.</summary>
    public event System.Action OnGameSaved;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private string SavePath(int slot) => Application.persistentDataPath + $"/save_slot{slot}.json";

    /// <summary>Carrega o save de um slot do disco e passa a considerá-lo o "save ativo".</summary>
    public void LoadSlot(int slot)
    {
        if (!File.Exists(SavePath(slot)))
        {
            Debug.LogError($"[GameSaveManager] Slot {slot} não existe em disco.");
            return;
        }

        CurrentSlot = slot;
        CurrentSave = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath(slot)));
    }

    /// <summary>Define diretamente o save ativo (ex: logo após criar um save novo no menu).</summary>
    public void SetCurrentSave(int slot, SaveData data)
    {
        CurrentSlot = slot;
        CurrentSave = data;
    }

    /// <summary>Grava o save ativo de volta no disco, no slot atual.</summary>
    public void SaveCurrent()
    {
        if (CurrentSave == null || CurrentSlot <= 0)
        {
            Debug.LogWarning("[GameSaveManager] Nenhum save ativo, nada foi salvo.");
            return;
        }

        CurrentSave.lastSavedAt = System.DateTime.UtcNow.ToString("o");

        string json = JsonUtility.ToJson(CurrentSave, prettyPrint: true);
        File.WriteAllText(SavePath(CurrentSlot), json);

        OnGameSaved?.Invoke();
    }

    // --- Capítulo / checkpoint / personagem / tempo de jogo ---

    /// <summary>Atualiza o capítulo (e opcionalmente subcapítulo/personagem) ativo e já persiste no disco.
    /// Chame isso nos checkpoints automáticos e nos pontos de save manual.</summary>
    public void SetChapter(string chapterId, string subChapterId = null, string characterId = null)
    {
        if (CurrentSave == null)
        {
            Debug.LogWarning("[GameSaveManager] Nenhum save ativo, capítulo não foi salvo.");
            return;
        }

        if (!string.IsNullOrEmpty(chapterId)) CurrentSave.chapterId = chapterId;
        if (subChapterId != null) CurrentSave.subChapterId = subChapterId;
        if (characterId != null) CurrentSave.characterId = characterId;
    }

    /// <summary>Atualiza o checkpoint/posição ativos. Não salva sozinho — combine com SaveCurrent()
    /// ou use os métodos "...ESalvar" abaixo.</summary>
    public void SetCheckpoint(string checkpointId, float posX, float posY)
    {
        if (CurrentSave == null)
        {
            Debug.LogWarning("[GameSaveManager] Nenhum save ativo, checkpoint não foi salvo.");
            return;
        }

        CurrentSave.checkpointId = checkpointId;
        CurrentSave.posX = posX;
        CurrentSave.posY = posY;
    }

    /// <summary>Atalho usado pelo AutoSaveCheckpoint e pelo SavePointInteractable:
    /// atualiza capítulo + checkpoint + posição e já grava tudo em disco de uma vez.</summary>
    public void SalvarProgresso(string chapterId, string subChapterId, string characterId, string checkpointId, float posX, float posY)
    {
        SetChapter(chapterId, subChapterId, characterId);
        SetCheckpoint(checkpointId, posX, posY);
        SaveCurrent();
    }

    /// <summary>Soma tempo de jogo ao save ativo (chamado pelo PlayTimeTracker). Não grava em disco
    /// sozinho, pra não escrever no HD toda hora — o próximo SaveCurrent() já leva o tempo atualizado.</summary>
    public void AddPlayTime(float seconds)
    {
        if (CurrentSave == null) return;
        CurrentSave.playTimeSeconds += seconds;
    }

    // --- Progresso de diálogo ---

    public DialogueProgressEntry GetDialogueProgress(string npcId)
    {
        if (CurrentSave == null || CurrentSave.dialogueProgress == null)
            return null;

        return CurrentSave.dialogueProgress.Find(e => e.npcId == npcId);
    }

    /// <summary>Atualiza (ou cria) o progresso de um NPC e já salva no disco.</summary>
    public void SetDialogueProgress(string npcId, int nextIndex, bool sequenceExhausted)
    {
        if (CurrentSave == null)
        {
            Debug.LogWarning($"[GameSaveManager] Nenhum save ativo, progresso de '{npcId}' não foi salvo.");
            return;
        }

        if (CurrentSave.dialogueProgress == null)
            CurrentSave.dialogueProgress = new System.Collections.Generic.List<DialogueProgressEntry>();

        var entry = CurrentSave.dialogueProgress.Find(e => e.npcId == npcId);

        if (entry == null)
        {
            entry = new DialogueProgressEntry { npcId = npcId };
            CurrentSave.dialogueProgress.Add(entry);
        }

        entry.nextIndex = nextIndex;
        entry.sequenceExhausted = sequenceExhausted;

        SaveCurrent();
    }
}
