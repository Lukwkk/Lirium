using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

/// <summary>
/// Gerenciador central de localização/tradução.
/// Lê todos os arquivos .json dentro de Resources/Localization,
/// monta um dicionário "chave -> (idioma -> texto)" e permite
/// trocar o idioma atual em tempo real.
///
/// Coloque este script em um GameObject vazio (ex: "GameManager")
/// numa cena que carregue primeiro (ex: tela inicial / bootstrap).
/// </summary>
public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance { get; private set; }

    [Tooltip("Pasta dentro de Assets/Resources onde estão os arquivos .json de tradução")]
    [SerializeField] private string resourcesFolder = "Localization";

    /// <summary>Disparado toda vez que o idioma muda. Textos devem se inscrever nisso.</summary>
    public event Action OnLanguageChanged;

    public string CurrentLanguage { get; private set; }
    public List<string> AvailableLanguages { get; private set; } = new List<string>();

    private string defaultLanguage = "en";
    private const string PLAYER_PREFS_KEY = "SelectedLanguage";

    // caminho da chave (ex: "start_menu.startgame") -> (idioma -> texto)
    private Dictionary<string, Dictionary<string, string>> translations =
        new Dictionary<string, Dictionary<string, string>>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAllJsonFiles();
        LoadSavedLanguageOrDefault();
    }

    /// <summary>
    /// Carrega TODOS os TextAssets (.json) dentro de Resources/{resourcesFolder}
    /// e junta tudo no mesmo dicionário de traduções.
    /// </summary>
    private void LoadAllJsonFiles()
    {
        translations.Clear();
        AvailableLanguages.Clear();

        TextAsset[] jsonFiles = Resources.LoadAll<TextAsset>(resourcesFolder);

        if (jsonFiles.Length == 0)
        {
            Debug.LogError($"Nenhum arquivo JSON encontrado em Resources/{resourcesFolder}. " +
                            "Verifique se os .json estão dentro de Assets/Resources/" + resourcesFolder);
            return;
        }

        foreach (TextAsset jsonFile in jsonFiles)
        {
            try
            {
                JObject root = JObject.Parse(jsonFile.text);
                ProcessJsonObject(root);
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao ler o arquivo '{jsonFile.name}.json': {e.Message}");
            }
        }
    }

    private void ProcessJsonObject(JObject root)
    {
        foreach (var property in root.Properties())
        {
            if (property.Name == "config")
            {
                ReadConfig((JObject)property.Value);
                continue;
            }

            FlattenAndStore(property.Name, property.Value);
        }
    }

    private void ReadConfig(JObject configObj)
    {
        if (configObj["idiomaPadrao"] != null)
            defaultLanguage = configObj["idiomaPadrao"].ToString();

        if (configObj["idiomas"] != null)
        {
            foreach (var lang in configObj["idiomas"])
            {
                string langStr = lang.ToString();
                if (!AvailableLanguages.Contains(langStr))
                    AvailableLanguages.Add(langStr);
            }
        }
    }

    /// <summary>
    /// Percorre o JSON recursivamente. Quando encontra um objeto cujas
    /// propriedades são todas strings (ex: {"en": "...", "es": "...", "pt": "..."}),
    /// considera esse objeto uma "folha" de tradução e a registra com o caminho
    /// completo (ex: "start_menu.startgame").
    /// </summary>
    private void FlattenAndStore(string path, JToken token)
    {
        if (token.Type != JTokenType.Object)
            return;

        JObject obj = (JObject)token;

        if (IsLeafTranslation(obj))
        {
            var dict = new Dictionary<string, string>();
            foreach (var prop in obj.Properties())
                dict[prop.Name] = prop.Value.ToString();

            if (translations.ContainsKey(path))
                Debug.LogWarning($"Chave de tradução duplicada: '{path}' (sobrescrevendo valor anterior).");

            translations[path] = dict;
        }
        else
        {
            foreach (var prop in obj.Properties())
            {
                string newPath = $"{path}.{prop.Name}";
                FlattenAndStore(newPath, prop.Value);
            }
        }
    }

    private bool IsLeafTranslation(JObject obj)
    {
        foreach (var prop in obj.Properties())
        {
            if (prop.Value.Type != JTokenType.String)
                return false;
        }
        return obj.Properties().GetEnumerator().MoveNext() ? true : false;
    }

    private void LoadSavedLanguageOrDefault()
    {
        string saved = PlayerPrefs.GetString(PLAYER_PREFS_KEY, "");

        if (!string.IsNullOrEmpty(saved) && AvailableLanguages.Contains(saved))
        {
            CurrentLanguage = saved;
        }
        else
        {
            CurrentLanguage = AvailableLanguages.Contains(defaultLanguage)
                ? defaultLanguage
                : (AvailableLanguages.Count > 0 ? AvailableLanguages[0] : "en");
        }
    }

    /// <summary>Chame isso a partir dos botões de idioma.</summary>
    public void SetLanguage(string languageCode)
    {
        if (!AvailableLanguages.Contains(languageCode))
        {
            Debug.LogWarning($"Idioma '{languageCode}' não está na lista 'idiomas' do config do JSON.");
            return;
        }

        CurrentLanguage = languageCode;
        PlayerPrefs.SetString(PLAYER_PREFS_KEY, languageCode);
        PlayerPrefs.Save();

        OnLanguageChanged?.Invoke();
    }

    /// <summary>
    /// Retorna o texto traduzido para a chave e o idioma atual.
    /// A chave usa notação de ponto seguindo a estrutura do JSON,
    /// ex: "return" ou "start_menu.startgame".
    /// </summary>
    public string GetText(string key)
    {
        if (translations.TryGetValue(key, out var dict))
        {
            if (dict.TryGetValue(CurrentLanguage, out var text))
                return text;

            Debug.LogWarning($"A chave '{key}' não possui tradução para o idioma '{CurrentLanguage}'.");
            return $"[{key}]";
        }

        Debug.LogWarning($"Chave de tradução não encontrada: '{key}'.");
        return $"[{key}]";
    }
}
