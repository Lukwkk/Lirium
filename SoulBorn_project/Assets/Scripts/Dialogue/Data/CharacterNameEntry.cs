/// <summary>
/// Nome de exibição de um personagem, nos 3 idiomas do jogo.
/// </summary>
public class CharacterNameEntry
{
    public string En;
    public string Es;
    public string Pt;

    public string GetLocalized(string language)
    {
        switch (language)
        {
            case "en": return En;
            case "es": return Es;
            case "pt": return Pt;
            default: return En;
        }
    }
}
