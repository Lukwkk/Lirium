using UnityEngine;
using UnityEngine.UI;
using System.IO;

[System.Serializable]
public class SaveData
{
    public string playerName;
    public int capitulo = 1;
    public float posX = 0f;
    public float posY = 0f;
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
}