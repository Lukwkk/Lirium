using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Resolve o AudioClip do blipe de voz de um personagem por convenção de
/// pastas, sem precisar de nenhum asset/dicionário configurado manualmente.
///
/// Caminho esperado (dentro de uma pasta Resources):
///   Resources/Audio/Voices/{voice}
///
/// Exemplo, para "voice": "dym":
///   Assets/Resources/Audio/Voices/dym.wav
///
/// Um único clipe curto por personagem é suficiente — o DialogueVoicePlayer
/// varia o pitch a cada blipe para não soar repetitivo.
/// </summary>
public static class VoiceClipLoader
{
    private const string BasePath = "Audio/Voices";

    private static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    public static AudioClip GetClip(string voiceId)
    {
        if (string.IsNullOrEmpty(voiceId))
            return null;

        string path = $"{BasePath}/{voiceId}";

        if (cache.TryGetValue(path, out var cachedClip))
            return cachedClip;

        AudioClip clip = Resources.Load<AudioClip>(path);

        if (clip == null)
            Debug.LogWarning($"[VoiceClipLoader] Áudio de blipe não encontrado em 'Resources/{path}'.");

        cache[path] = clip;
        return clip;
    }
}
