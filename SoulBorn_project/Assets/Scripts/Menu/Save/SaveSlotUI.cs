using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Preenche a UI de UM slot de save no menu "Iniciar Jogo": nome do
/// capítulo, tempo de jogo, ícone do personagem e fundo do frame. É
/// chamado pelo NewGame.AtualizarMenu() toda vez que o menu atualiza.
///
/// MONTAGEM NO EDITOR (por frame de save, ex: dentro de cada um dos 3
/// retângulos que aparecem nas suas imagens):
/// 1. Coloque este script no GameObject raiz daquele frame de save
///    (o mesmo nível de "save1Object" etc, ou um filho dele).
/// 2. Arraste os componentes de texto/imagem do frame nos campos abaixo.
/// 3. No NewGame.cs (Inspector), arraste este SaveSlotUI no campo
///    "save1UI" / "save2UI" / "save3UI" correspondente.
/// </summary>
public class SaveSlotUI : MonoBehaviour
{
    [Header("Textos")]
    [Tooltip("Texto do nome do capítulo/subcapítulo (ex: TMP dentro do frame)")]
    [SerializeField] private TMP_Text textoCapitulo;

    [Tooltip("Texto do tempo de jogo formatado (ex: 01:23:45)")]
    [SerializeField] private TMP_Text textoTempoDeJogo;

    [Header("Imagens")]
    [Tooltip("Ícone do personagem jogável daquele capítulo")]
    [SerializeField] private Image iconePersonagem;

    [Tooltip("Imagem de fundo do frame, trocada conforme o ambiente do capítulo")]
    [SerializeField] private Image fundoDoFrame;

    [Tooltip("Fundo usado quando o slot está vazio ('Novo Jogo'), opcional")]
    [SerializeField] private Sprite fundoPadraoVazio;

    /// <summary>Preenche a UI com os dados de um save existente.</summary>
    public void Preencher(SaveData data)
    {
        if (data == null)
        {
            Limpar();
            return;
        }

        ChapterInfo info = ChapterDatabase.Instance != null
            ? ChapterDatabase.Instance.GetChapter(data.chapterId)
            : null;

        if (textoCapitulo != null)
        {
            string nomeCapitulo = (info != null && LocalizationManager.Instance != null)
                ? LocalizationManager.Instance.GetText(info.nameKey)
                : data.chapterId;

            textoCapitulo.text = nomeCapitulo;
        }

        if (textoTempoDeJogo != null)
            textoTempoDeJogo.text = PlayTimeTracker.FormatTime(data.playTimeSeconds);

        if (iconePersonagem != null)
        {
            Sprite icone = ChapterDatabase.Instance != null
                ? ChapterDatabase.Instance.GetCharacterIcon(data.chapterId)
                : null;

            iconePersonagem.enabled = icone != null;
            if (icone != null) iconePersonagem.sprite = icone;
        }

        if (fundoDoFrame != null)
        {
            Sprite fundo = ChapterDatabase.Instance != null
                ? ChapterDatabase.Instance.GetBackground(data.chapterId)
                : null;

            if (fundo != null) fundoDoFrame.sprite = fundo;
        }
    }

    /// <summary>Chamado quando o slot está vazio ("Novo Jogo") — some com os metadados.</summary>
    public void Limpar()
    {
        if (textoCapitulo != null) textoCapitulo.text = "";
        if (textoTempoDeJogo != null) textoTempoDeJogo.text = "";
        if (iconePersonagem != null) iconePersonagem.enabled = false;

        if (fundoDoFrame != null && fundoPadraoVazio != null)
            fundoDoFrame.sprite = fundoPadraoVazio;
    }
}
