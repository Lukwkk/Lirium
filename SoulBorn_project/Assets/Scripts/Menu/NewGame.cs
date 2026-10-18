using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public string playerName;

    // Id de texto do capítulo atual, precisa bater com um "id" do
    // chapters.json (ex: "prologo", "cap1_sub2"). Usado pelo ChapterDatabase
    // pra achar nome, ícone do personagem e fundo do menu de saves.
    public string chapterId = "prologo";

    // Opcional: id do subcapítulo, se vocês quiserem controlar separado do
    // chapterId (ex: chapterId = "cap1", subChapterId = "sub2"). Pode deixar
    // vazio se cada subcapítulo já virar um chapterId próprio no JSON.
    public string subChapterId = "";

    // Id do personagem jogável atual (informativo; o ícone exibido no menu
    // vem do ChapterDatabase a partir do chapterId, não direto daqui).
    public string characterId = "";

    // Id do último checkpoint/ponto de save (automático ou manual). Usado
    // pra reposicionar o player ao continuar o save.
    public string checkpointId = "";

    public float posX = 0f;
    public float posY = 0f;

    // Tempo total jogado nesse save, em segundos.
    public float playTimeSeconds = 0f;

    // Timestamp (ISO 8601) do último salvamento, útil pra exibir/ordenar.
    public string lastSavedAt = "";

    // Ids dos itens que o player está carregando agora, na ordem dos slots
    // do inventário (InventoryManager). Restaurado ao entrar na cena.
    public List<string> inventoryItemIds = new List<string>();

    // Ids únicos (WorldItem.uniqueId) dos itens já coletados do mundo —
    // usado pra esses objetos não reaparecerem depois de recarregar o save.
    public List<string> itensColetadosMundo = new List<string>();

    // Flags genéricas de história: eventos/diálogos únicos já vistos,
    // e (no futuro) qual opção foi escolhida em cada decisão do jogo.
    public List<string> flagsHistoria = new List<string>();

    public List<DialogueProgressEntry> dialogueProgress = new List<DialogueProgressEntry>();
}

public class NewGame : MonoBehaviour
{
    [Header("Grupos do Menu")]
    public GameObject savesImages;
    public GameObject newGameButtons;

    [Header("Botões de Criar Save")]
    public Button botaoNewGame1;
    public Button botaoNewGame2;
    public Button botaoNewGame3;

    [Header("Objetos de cada Save")]
    public GameObject save1Object;
    public GameObject save2Object;
    public GameObject save3Object;

    [Header("UI de cada Save (nome do capítulo, tempo, ícone, fundo)")]
    public SaveSlotUI save1UI;
    public SaveSlotUI save2UI;
    public SaveSlotUI save3UI;

    [Header("Cena de gameplay carregada ao continuar/criar um save")]
    public string nomeCenaGameplay = "GameplayGeneral";

    [Header("Cutscene inicial (só na primeira entrada de um save novo)")]
    [Tooltip("Cena em vídeo que toca ENTRE o menu e a gameplay, só quando o save é novo " +
        "(GameSaveManager.SaveAtualEhNovo). Precisa estar no Build Settings. " +
        "Deixe vazio pra desligar a cutscene e ir direto pra gameplay.")]
    public string nomeCenaCutscene = "Cutscene_Inicial";

    private string SavePath(int slot) =>
        Application.persistentDataPath + $"/save_slot{slot}.json";

    void Start()
    {
        if (botaoNewGame1 != null) botaoNewGame1.onClick.AddListener(() => CriarSaveNoSlot(1));
        if (botaoNewGame2 != null) botaoNewGame2.onClick.AddListener(() => CriarSaveNoSlot(2));
        if (botaoNewGame3 != null) botaoNewGame3.onClick.AddListener(() => CriarSaveNoSlot(3));

        AtualizarMenu();
    }

    public void AtualizarMenu()
    {
        bool temSave = VerificarSavesExistentes();

        if (savesImages != null) savesImages.SetActive(temSave);

        if (save1Object != null) save1Object.SetActive(SlotOcupado(1));
        if (save2Object != null) save2Object.SetActive(SlotOcupado(2));
        if (save3Object != null) save3Object.SetActive(SlotOcupado(3));

        if (newGameButtons != null) newGameButtons.SetActive(true);
        if (botaoNewGame1 != null) botaoNewGame1.gameObject.SetActive(!SlotOcupado(1));
        if (botaoNewGame2 != null) botaoNewGame2.gameObject.SetActive(!SlotOcupado(2));
        if (botaoNewGame3 != null) botaoNewGame3.gameObject.SetActive(!SlotOcupado(3));

        AtualizarSlotUI(save1UI, 1);
        AtualizarSlotUI(save2UI, 2);
        AtualizarSlotUI(save3UI, 3);
    }

    private void AtualizarSlotUI(SaveSlotUI slotUI, int slot)
    {
        if (slotUI == null) return;

        if (SlotOcupado(slot))
            slotUI.Preencher(CarregarSave(slot));
        else
            slotUI.Limpar();
    }

    bool VerificarSavesExistentes()
    {
        for (int i = 1; i <= 3; i++)
            if (File.Exists(SavePath(i))) return true;
        return false;
    }

    void CriarSaveNoSlot(int slot)
    {
        if (SlotOcupado(slot))
        {
            Debug.Log($"Slot {slot} já ocupado!");
            return;
        }

        SaveData novoSave = new SaveData();
        novoSave.playerName = "Save " + slot;
        novoSave.lastSavedAt = System.DateTime.UtcNow.ToString("o");
        string json = JsonUtility.ToJson(novoSave, prettyPrint: true);
        File.WriteAllText(SavePath(slot), json);
        Debug.Log($"Save criado no slot {slot}");

        // A partir daqui esse é o save "ativo" durante o gameplay
        if (GameSaveManager.Instance != null)
            GameSaveManager.Instance.SetCurrentSave(slot, novoSave);

        // Save novo: EntrarNaGameplay() passa pela cutscene antes da gameplay. Já na
        // gameplay, o ChapterEntryPoint detecta que checkpointId está vazio e leva pro
        // spawn inicial.
        EntrarNaGameplay();
    }

    public SaveData CarregarSave(int slot)
    {
        if (!File.Exists(SavePath(slot)))
        {
            Debug.Log($"Slot {slot} vazio.");
            return null;
        }
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath(slot)));
    }

    public bool SlotOcupado(int slot) => File.Exists(SavePath(slot));

    /// <summary>
    /// Chame isso a partir do botão de "Continuar" de um slot já existente.
    /// Carrega o save no GameSaveManager e vai para a cena de gameplay.
    /// </summary>
    public void ContinuarSave(int slot)
    {
        if (!SlotOcupado(slot))
        {
            Debug.LogWarning($"Slot {slot} está vazio, não é possível continuar.");
            return;
        }

        if (GameSaveManager.Instance != null)
            GameSaveManager.Instance.LoadSlot(slot);
        else
            Debug.LogWarning("GameSaveManager não encontrado na cena — o progresso não será restaurado.");

        // Save existente entra na gameplay — o ChapterEntryPoint detecta que já
        // tem checkpointId salvo e reposiciona no último ponto salvo (manual ou automático).
        EntrarNaGameplay();
    }

    private void EntrarNaGameplay()
    {
        string destino = nomeCenaGameplay;

        // PRIMEIRA entrada de um save NOVO -> passa pela cutscene antes da gameplay:
        //   [carregamento] -> cutscene -> [carregamento] -> gameplay.
        // A regra de "save novo" é a MESMA do ChapterEntryPoint (GameSaveManager.SaveAtualEhNovo),
        // não uma checagem paralela. Save existente (ou 2ª entrada do mesmo save, que já tem
        // checkpoint) vai direto pro carregamento normal da gameplay.
        bool primeiraEntrada = GameSaveManager.Instance != null && GameSaveManager.Instance.SaveAtualEhNovo;

        if (primeiraEntrada && !string.IsNullOrEmpty(nomeCenaCutscene))
        {
            if (Application.CanStreamedLevelBeLoaded(nomeCenaCutscene))
                destino = nomeCenaCutscene;
            else
                Debug.LogWarning($"[NewGame] Save novo, mas a cena de cutscene '{nomeCenaCutscene}' não está no Build Settings — indo direto pra gameplay. (File > Build Profiles > Scene List > adicione a cena.)");
        }

        // "true" = usa a tela de carregamento completa (barra/spinner/texto),
        // porque aqui é entrando num save novo ou continuando um existente.
        if (FadeScene.Instance != null)
            FadeScene.Instance.CarregarCena(destino, true);
        else
            SceneManager.LoadScene(destino);
    }
}
