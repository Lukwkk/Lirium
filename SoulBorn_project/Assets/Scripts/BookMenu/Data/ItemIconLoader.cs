using System.Collections.Generic;
using UnityEngine;

// Acha o ícone de um item por convenção de pasta, sem configurar nada no Inspector.
// Caminho esperado (dentro de uma pasta Resources):
//   Assets/Resources/Sprites/items/{itemId}.png     (Texture Type: Sprite)
public static class ItemIconLoader
{
    private const string BasePath = "Sprites/items";

    private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite GetSprite(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return null;

        string path = $"{BasePath}/{itemId}";

        if (cache.TryGetValue(path, out Sprite cached))
            return cached;

        Sprite sprite = Resources.Load<Sprite>(path);

        if (sprite == null)
            Debug.LogWarning($"[ItemIconLoader] Ícone não encontrado em 'Resources/{path}'. Coloque a imagem em Assets/Resources/{path}.png (Texture Type: Sprite).");

        cache[path] = sprite;
        return sprite;
    }
}
