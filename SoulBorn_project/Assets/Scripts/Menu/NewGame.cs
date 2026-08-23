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

        AtualizarMenu();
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

        if (FadeScene.Instance != null)
            FadeScene.Instance.CarregarCena(nomeCenaGameplay);
        else
            SceneManager.LoadScene(nomeCenaGameplay);
    }
}
