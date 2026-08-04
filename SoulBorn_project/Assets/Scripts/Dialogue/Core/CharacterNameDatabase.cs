using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

/// <summary>
/// Lê todos os arquivos .json dentro de Resources/{resourcesFolder} que
/// tenham uma chave raiz "characters", com esta estrutura:
///
/// {
///   "characters": {
///     "persPrinc": {
///       "prologo": {
///         "dym": { "en": "Dym", "es": "Dym", "pt": "Dym" }
///       }
///     },
///     "npc": {
///       "prologo": {
///         "alma": { "en": "Alma", "es": "Alma", "pt": "Alma" }
///       }
///     }
///   }
/// }
///
/// A partir disso, dado um capítulo + speaker, descobre automaticamente se
/// é o personagem principal (persPrinc) ou um NPC, e devolve o nome já
/// traduzido no idioma atual. Isso permite ter protagonistas diferentes em
/// capítulos diferentes, sem precisar de nenhum id fixo no código.
///
/// Coloque este script no mesmo GameManager persistente dos outros.
/// </summary>
public class CharacterNameDatabase : MonoBehaviour
{
    public static CharacterNameDatabase Instance { get; private set; }

    [Tooltip("Pasta dentro de Assets/Resources onde estão os arquivos .json de nomes de personagens")]
    [SerializeField] private string resourcesFolder = "Localization/nomes";

    // chave = "{capitulo}.{speaker}"
    private Dictionary<string, CharacterNameEntry> persPrinc = new Dictionary<string, CharacterNameEntry>();
    private Dictionary<string, CharacterNameEntry> npc = new Dictionary<string, CharacterNameEntry>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAll();
    }

    private void LoadAll()
    {
        persPrinc = new Dictionary<string, CharacterNameEntry>();
        npc = new Dictionary<string, CharacterNameEntry>();

        TextAsset[] files = Resources.LoadAll<TextAsset>(resourcesFolder);

        foreach (TextAsset file in files)
        {
            JObject root;
            try
            {
                root = JObject.Parse(file.text);
            }
            catch
            {
                continue; // não é um JSON válido pra gente, ignora
            }

            JObject charactersObj = root["characters"] as JObject;
            if (charactersObj == null) continue; // arquivo sem essa chave raiz, ignora

            ParseRoleSection(charactersObj["persPrinc"] as JObject, persPrinc);
            ParseRoleSection(charactersObj["npc"] as JObject, npc);
        }
    }

    private void ParseRoleSection(JObject roleObj, Dictionary<string, CharacterNameEntry> target)
    {
        if (roleObj == null) return;

        // {capitulo} -> {speaker} -> {en, es, pt}
        foreach (var capituloProp in roleObj.Properties())
        {
            JObject capituloObj = capituloProp.Value as JObject;
            if (capituloObj == null) continue;

            foreach (var speakerProp in capituloObj.Properties())
            {
                JObject speakerObj = speakerProp.Value as JObject;
                if (speakerObj == null) continue;

                string key = $"{capituloProp.Name}.{speakerProp.Name}";

                target[key] = new CharacterNameEntry
                {
                    En = speakerObj["en"]?.ToString(),
                    Es = speakerObj["es"]?.ToString(),
                    Pt = speakerObj["pt"]?.ToString()
                };
            }
        }
    }

    /// <summary>
    /// Descobre o papel (persPrinc/npc) de um speaker dentro de um capítulo,
    /// e já devolve o nome traduzido no idioma atual do LocalizationManager.
    /// Se não encontrar em nenhuma seção, assume NPC por padrão e usa o
    /// próprio speaker id como nome (com aviso no Console).
    /// </summary>
    public bool TryGetCharacter(string capitulo, string speaker, out CharacterRole role, out string displayName)
    {
        string key = $"{capitulo}.{speaker}";
        string language = LocalizationManager.Instance != null ? LocalizationManager.Instance.CurrentLanguage : "en";

        if (persPrinc.TryGetValue(key, out var persEntry))
        {
            role = CharacterRole.PersPrinc;
            displayName = persEntry.GetLocalized(language);
            return true;
        }

        if (npc.TryGetValue(key, out var npcEntry))
        {
            role = CharacterRole.Npc;
            displayName = npcEntry.GetLocalized(language);
            return true;
        }

        Debug.LogWarning($"[CharacterNameDatabase] Speaker '{speaker}' não encontrado em 'persPrinc' nem 'npc' para o capítulo '{capitulo}'. Tratando como NPC por padrão.");
        role = CharacterRole.Npc;
        displayName = speaker;
        return false;
    }
}
