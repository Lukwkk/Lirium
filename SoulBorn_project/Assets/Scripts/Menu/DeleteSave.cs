using UnityEngine;
using System.IO;

/// <summary>
/// Controla a exclusão de um slot de save, com uma etapa de confirmação
/// ("Tem certeza? Sim / Não") antes de apagar de verdade o arquivo.
///
/// MONTAGEM NO EDITOR:
/// 1. O botão da lixeira (ícone que já existe no menu) deve chamar
///    PedirConfirmacao() no OnClick — e NÃO mais DeletarSave() direto.
/// 2. Crie um painel de confirmação (pode ser simples: um fundo + texto
///    "Tem certeza que deseja apagar este save?" + botão "Sim" + botão "Não").
///    Deixe esse painel DESATIVADO por padrão na cena.
/// 3. Arraste esse painel no campo "Painel Confirmacao" abaixo.
/// 4. No botão "Sim" do painel, chame ConfirmarExclusao().
///    No botão "Não", chame CancelarExclusao().
/// </summary>
public class DeleteSave : MonoBehaviour
{
    [Header("Slot que essa lixeira deleta (1, 2 ou 3)")]
    public int slotParaDeletar = 1;

    [Header("Referência ao NewGame para atualizar o menu")]
    public NewGame newGameScript;

    [Header("Confirmação de exclusão")]
    [Tooltip("Painel com a pergunta 'Tem certeza?' e os botões Sim/Não. Deve começar desativado.")]
    public GameObject painelConfirmacao;

    private string SavePath() =>
        Application.persistentDataPath + $"/save_slot{slotParaDeletar}.json";

    /// <summary>Chame isso a partir do clique na lixeira. Só abre o painel de confirmação.</summary>
    public void PedirConfirmacao()
    {
        if (!File.Exists(SavePath()))
        {
            Debug.Log($"Slot {slotParaDeletar} já está vazio.");
            return;
        }

        if (painelConfirmacao != null)
            painelConfirmacao.SetActive(true);
        else
            DeletarSave(); // fallback: se não montaram o painel ainda, apaga direto
    }

    /// <summary>Chame isso no botão "Sim" do painel de confirmação.</summary>
    public void ConfirmarExclusao()
    {
        if (painelConfirmacao != null)
            painelConfirmacao.SetActive(false);

        DeletarSave();
    }

    /// <summary>Chame isso no botão "Não" do painel de confirmação.</summary>
    public void CancelarExclusao()
    {
        if (painelConfirmacao != null)
            painelConfirmacao.SetActive(false);
    }

    private void DeletarSave()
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
