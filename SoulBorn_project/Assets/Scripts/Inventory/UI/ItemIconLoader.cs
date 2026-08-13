using System.Collections.Generic;
using UnityEngine;

// Resolve o Sprite de um item por convenção de pastas, sem precisar de
// nenhum dicionário configurado manualmente no Inspector.
//
// Caminho esperado (dentro de uma pasta Resources):
//   Resources/Sprites/items/{itemId}
//
// Exemplo, para o item "key_rusty":
//   Assets/Resources/Sprites/items/key_rusty.png
// (marque a imagem como "Texture Type: Sprite (2D and UI)" no Inspector)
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
            Debug.LogWarning($"[ItemIconLoader] Ícone não encontrado em 'Resources/{path}'. Confirme que a imagem está em Assets/Resources/{path}.png com 'Texture Type: Sprite (2D and UI)'.");

        cache[path] = sprite;
        return sprite;
    }
}
