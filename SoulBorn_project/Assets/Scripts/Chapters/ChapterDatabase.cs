using System.Collections.Generic;
using UnityEngine;

// Carrega Assets/Resources/Chapters/chapters.json e permite buscar
// informações de capítulo (nome, ícone do personagem, fundo) por id.
// Coloque este script num GameObject persistente, igual o ItemDatabase
// (pode ser o mesmo objeto "Entity" / "GameManager").
public class ChapterDatabase : MonoBehaviour
{
    public static ChapterDatabase Instance { get; private set; }

    [Tooltip("Caminho relativo dentro de uma pasta \"Resources\" (sem extensão .json)")]
    [SerializeField] private string jsonResourcePath = "Chapters/chapters";

    private Dictionary<string, ChapterInfo> chaptersById = new Dictionary<string, ChapterInfo>();

    // Cache de sprites já carregados, pra não ficar chamando Resources.Load
    // toda vez que o menu de saves é atualizado.
    private Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadDatabase();
    }

    private void LoadDatabase()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(jsonResourcePath);
        if (jsonFile == null)
        {
            Debug.LogError($"[ChapterDatabase] Não encontrei o arquivo em Resources/{jsonResourcePath}.json");
            return;
        }

        ChapterDatabaseWrapper wrapper = JsonUtility.FromJson<ChapterDatabaseWrapper>(jsonFile.text);

        chaptersById.Clear();
        if (wrapper.chapters == null) return;

        foreach (ChapterInfo info in wrapper.chapters)
        {
            if (!chaptersById.ContainsKey(info.id))
                chaptersById.Add(info.id, info);
            else
                Debug.LogWarning($"[ChapterDatabase] Id de capítulo duplicado: {info.id}");
        }
    }

    // Retorna os dados do capítulo pelo id, ou null se não existir
    // (ex: save antigo com um chapterId que não existe mais no JSON).
    public ChapterInfo GetChapter(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        if (chaptersById.TryGetValue(id, out ChapterInfo info))
            return info;

        Debug.LogWarning($"[ChapterDatabase] Capítulo com id '{id}' não encontrado em chapters.json.");
        return null;
    }

    // Carrega (com cache) o ícone do personagem de um capítulo.
    public Sprite GetCharacterIcon(string chapterId)
    {
        ChapterInfo info = GetChapter(chapterId);
        if (info == null || string.IsNullOrEmpty(info.characterIconPath)) return null;
        return LoadSpriteCached(info.characterIconPath);
    }

    // Carrega (com cache) a imagem de fundo de um capítulo.
    public Sprite GetBackground(string chapterId)
    {
        ChapterInfo info = GetChapter(chapterId);
        if (info == null || string.IsNullOrEmpty(info.backgroundPath)) return null;
        return LoadSpriteCached(info.backgroundPath);
    }

    private Sprite LoadSpriteCached(string resourcePath)
    {
        if (spriteCache.TryGetValue(resourcePath, out Sprite cached))
            return cached;

        Sprite sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite == null)
        {
            Debug.LogWarning($"[ChapterDatabase] Sprite não encontrado em Resources/{resourcePath}");
            return null;
        }

        spriteCache[resourcePath] = sprite;
        return sprite;
    }
}
