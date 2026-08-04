using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Resolve o Sprite de um retrato por convenção de pastas, sem precisar de
/// nenhum asset/dicionário configurado manualmente no Inspector.
///
/// Caminho esperado (dentro de uma pasta Resources):
///   Resources/Sprites/portrait/{speaker}/{portrait}/{prtnumber}
///
/// Exemplo, para "speaker": "dym", "portrait": "happy", "prtnumber": "1":
///   Assets/Resources/Sprites/portrait/dym/happy/1.png
/// </summary>
public static class PortraitLoader
{
    private const string BasePath = "Sprites/portrait";

    private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite GetSprite(string speaker, string portrait, string prtnumber)
    {
        string path = $"{BasePath}/{speaker}/{portrait}/{prtnumber}";

        if (cache.TryGetValue(path, out var cachedSprite))
            return cachedSprite;

        Sprite sprite = Resources.Load<Sprite>(path);

        if (sprite == null)
            Debug.LogWarning($"[PortraitLoader] Sprite não encontrado em 'Resources/{path}'. Verifique speaker/portrait/prtnumber e se a pasta está dentro de uma pasta chamada 'Resources'.");

        cache[path] = sprite;
        return sprite;
    }
}
