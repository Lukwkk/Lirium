using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Um asset por personagem, mapeando (portrait, prtnumber) -> Sprite.
/// Crie via botão direito -> Create -> Dialogue -> Character Portrait Set.
/// "speakerId" deve bater exatamente com o campo "speaker" usado no
/// dialogue.json (ex: "dym", "alma").
/// </summary>
[CreateAssetMenu(fileName = "NewCharacterPortraitSet", menuName = "Dialogue/Character Portrait Set")]
public class CharacterPortraitSet : ScriptableObject
{
    [Serializable]
    public class PortraitEntry
    {
        [Tooltip("Deve bater com o campo 'portrait' do JSON, ex: default, happy, confused")]
        public string portrait;

        [Tooltip("Deve bater com o campo 'prtnumber' do JSON, ex: 1, 2")]
        public string prtnumber;

        public Sprite sprite;
    }

    [Tooltip("Deve bater com o campo 'speaker' do dialogue.json, ex: dym, alma")]
    public string speakerId;

    public List<PortraitEntry> portraits = new List<PortraitEntry>();

    public Sprite GetSprite(string portrait, string prtnumber)
    {
        for (int i = 0; i < portraits.Count; i++)
        {
            var entry = portraits[i];
            if (entry.portrait == portrait && entry.prtnumber == prtnumber)
                return entry.sprite;
        }

        Debug.LogWarning($"[CharacterPortraitSet:{speakerId}] Retrato não encontrado (portrait='{portrait}', prtnumber='{prtnumber}').");
        return null;
    }
}
