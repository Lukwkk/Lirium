using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public string playerName;
    public int capitulo = 1;
    public float posX = 0f;
    public float posY = 0f;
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
