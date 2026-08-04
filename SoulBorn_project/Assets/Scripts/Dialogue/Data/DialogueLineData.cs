using System;

/// <summary>
/// Representa uma fala exatamente como ela existe no dialogue.json,
/// antes de qualquer override do Inspector ser aplicado.
/// Não é um MonoBehaviour, é apenas um container de dados.
/// </summary>
[Serializable]
public class DialogueLineData
{
    /// <summary>Nome da fala dentro do bloco, ex: "fala01".</summary>
    public string falaKey;

    public string speaker;
    public string portrait;
    public string prtnumber;
    public string voice;

    /// <summary>
    /// Caminho completo já pronto para ser usado em LocalizationManager.GetText(...),
    /// ex: "dialogue.prologo.blocodefala1.fala01.text".
    /// </summary>
    public string localizationKey;
}
