using UnityEngine;
using System.IO;

public class DeleteSave : MonoBehaviour
{
    [Header("Slot que essa lixeira deleta (1, 2 ou 3)")]
    public int slotParaDeletar = 1;

    [Header("Referência ao NewGame para atualizar o menu")]
    public NewGame newGameScript;

    private string SavePath() =>
        Application.persistentDataPath + $"/save_slot{slotParaDeletar}.json";

    public void DeletarSave()
    {
        if (!File.Exists(SavePath()))
        {
            Debug.Log($"Slot {slotParaDeletar} já está vazio.");
            return;
        }

        File.Delete(SavePath());
        Debug.Log($"Save do slot {slotParaDeletar} deletado!");

        if (newGameScript != null)
            newGameScript.AtualizarMenu();
    }
}