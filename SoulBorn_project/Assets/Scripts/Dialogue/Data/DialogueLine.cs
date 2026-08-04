/// <summary>
/// Fala já resolvida (dados do JSON combinados com os overrides do Inspector),
/// pronta para ser exibida pelo DialogueManager/DialoguePanelUI.
/// O texto em si NÃO é armazenado aqui: ele é buscado sob demanda no
/// LocalizationManager, para respeitar o idioma atual mesmo se o jogador
/// trocar de idioma no meio do diálogo.
/// </summary>
public class DialogueLine
{
    public string Speaker;
    public string Portrait;
    public string PrtNumber;
    public string Voice;
    public float VelocidadeDeEscrita;
    public string LocalizationKey;

    public string GetText()
    {
        return LocalizationManager.Instance.GetText(LocalizationKey);
    }
}
