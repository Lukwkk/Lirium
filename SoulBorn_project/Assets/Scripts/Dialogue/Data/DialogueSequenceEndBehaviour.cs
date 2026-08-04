/// <summary>
/// O que fazer depois que o jogador já interagiu com o NPC mais vezes do
/// que blocos existem na sequência (ex: sequência tem 3 blocos e essa é a
/// 4ª interação em diante).
/// </summary>
public enum DialogueSequenceEndBehaviour
{
    /// <summary>Repete pra sempre o último bloco da lista (ex: "Vá até lá e volte depois...").</summary>
    RepeatLastBlock,

    /// <summary>Para de responder a interações: o indicador nunca mais aparece.</summary>
    StopInteraction
}
