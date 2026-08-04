/// <summary>
/// Papel de um personagem numa fala: personagem principal (painel esquerdo)
/// ou NPC (painel direito). Descoberto automaticamente pelo
/// CharacterNameDatabase, olhando em qual seção do names.json o speaker
/// aparece dentro do capítulo atual.
/// </summary>
public enum CharacterRole
{
    PersPrinc,
    Npc
}
