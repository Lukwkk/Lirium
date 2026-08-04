using System;
using UnityEngine;

/// <summary>
/// Uma entrada editável no Inspector, correspondente a UMA fala de um bloco
/// de diálogo. Deixe speaker/portrait/prtnumber/voice em branco para usar
/// o valor definido no dialogue.json. A velocidade de escrita é sempre
/// definida aqui, pois não existe no JSON.
/// </summary>
[Serializable]
public class DialogueLineOverride
{
    [Tooltip("Deixe em branco para usar o valor do JSON")]
    public string speaker;

    [Tooltip("Deixe em branco para usar o valor do JSON")]
    public string portrait;

    [Tooltip("Deixe em branco para usar o valor do JSON")]
    public string prtnumber;

    [Tooltip("Deixe em branco para usar o valor do JSON")]
    public string voice;

    [Tooltip("Caracteres por segundo do efeito de escrita para esta fala")]
    public float velocidadeDeEscrita = 30f;
}
