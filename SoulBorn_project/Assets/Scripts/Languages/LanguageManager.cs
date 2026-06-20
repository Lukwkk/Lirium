using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System;

// Fica numa cena inicial (junto com o AudioManager), persiste entre cenas.
// Botões de idioma chamam: LanguageManager.Instance.SetLanguage("pt") ou "es"
public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    private const string LANGUAGE_PREF = "SelectedLanguage";
    private const string DEFAULT_LANGUAGE = "pt";

    private Dictionary<string, string> currentTranslations = new Dictionary<string, string>();
    private string currentLanguage;

    // Disparado toda vez que o idioma muda — os LocalizedText escutam isso
    public static event Action OnLanguageChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        string savedLanguage = PlayerPrefs.GetString(LANGUAGE_PREF, DEFAULT_LANGUAGE);
        SetLanguage(savedLanguage);
    }

    // Chame isso direto no OnClick dos botões "Português" / "Español"
    public void SetLanguage(string languageCode)
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Localization", languageCode + ".json");

        if (!File.Exists(path))
        {
            Debug.LogError($"Arquivo de idioma não encontrado: {path}");
            return;
        }

        string json = File.ReadAllText(path);
        currentTranslations = SimpleJson.Deserialize(json);
        currentLanguage = languageCode;

        PlayerPrefs.SetString(LANGUAGE_PREF, languageCode);
        PlayerPrefs.Save();

        // Avisa todos os textos da cena atual pra se atualizarem
        OnLanguageChanged?.Invoke();
    }

    public string GetTranslation(string key)
    {
        if (currentTranslations.TryGetValue(key, out string value))
        {
            return value;
        }
        return key; // se não achar tradução, mostra a chave (ajuda a debugar)
    }

    public string GetCurrentLanguage() => currentLanguage;
}
