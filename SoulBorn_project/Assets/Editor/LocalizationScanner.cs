#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.IO;
using System.Text;

// Ferramenta de Editor: Window -> Localization -> Scan Scene Texts
// Escaneia a cena ABERTA atualmente, acha todos os TextMeshProUGUI,
// gera as chaves automaticamente e salva em pt.json
// Também adiciona o componente LocalizedText em cada texto encontrado.
public class LocalizationScanner : EditorWindow
{
    [MenuItem("Tools/Localization/Scan Current Scene")]
    public static void ScanCurrentScene()
    {
        TextMeshProUGUI[] allTexts = GameObject.FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);

        if (allTexts.Length == 0)
        {
            Debug.LogWarning("Nenhum TextMeshProUGUI encontrado na cena atual.");
            return;
        }

        string jsonPath = Path.Combine(Application.streamingAssetsPath, "Localization/pt.json");
        Dictionary<string, string> dict = LoadExistingJson(jsonPath);

        int added = 0;
        int skipped = 0;

        foreach (var text in allTexts)
        {
            // Ignora textos vazios ou que são só números (ex: "100" do volume)
            if (string.IsNullOrWhiteSpace(text.text)) continue;
            if (int.TryParse(text.text, out _)) continue;

            // Gera uma chave única baseada no caminho do objeto na hierarquia
            string key = GenerateKey(text.gameObject);

            // Evita sobrescrever traduções que você já editou manualmente
            if (!dict.ContainsKey(key))
            {
                dict[key] = text.text;
                added++;
            }
            else
            {
                skipped++;
            }

            // Adiciona o componente LocalizedText automaticamente, se ainda não tiver
            LocalizedText localized = text.GetComponent<LocalizedText>();
            if (localized == null)
            {
                localized = Undo.AddComponent<LocalizedText>(text.gameObject);
            }
            localized.key = key;
            EditorUtility.SetDirty(text.gameObject);
        }

        SaveJson(jsonPath, dict);

        // Cria/atualiza es.json e en.json também (mantém o que já existir, adiciona o resto em branco pra traduzir)
        string esPath = Path.Combine(Application.streamingAssetsPath, "Localization/es.json");
        Dictionary<string, string> esDict = LoadExistingJson(esPath);
        foreach (var kvp in dict)
        {
            if (!esDict.ContainsKey(kvp.Key))
            {
                esDict[kvp.Key] = "[TRADUZIR] " + kvp.Value;
            }
        }
        SaveJson(esPath, esDict);

        string enPath = Path.Combine(Application.streamingAssetsPath, "Localization/en.json");
        Dictionary<string, string> enDict = LoadExistingJson(enPath);
        foreach (var kvp in dict)
        {
            if (!enDict.ContainsKey(kvp.Key))
            {
                enDict[kvp.Key] = "[TRANSLATE] " + kvp.Value;
            }
        }
        SaveJson(enPath, enDict);

        AssetDatabase.Refresh();
        Debug.Log($"Scan concluído! {added} textos novos adicionados, {skipped} já existiam. " +
                  $"Arquivos salvos em Assets/Localization/pt.json e es.json");
    }

    private static string GenerateKey(GameObject obj)
    {
        // Usa o caminho completo do objeto na hierarquia como base da chave
        // Ex: "Canvas/Settings/GeneralAudioLabel" vira "settings_generalaudiolabel"
        string path = obj.name;
        Transform current = obj.transform.parent;
        while (current != null)
        {
            path = current.name + "_" + path;
            current = current.parent;
        }
        return SanitizeKey(path);
    }

    private static string SanitizeKey(string raw)
    {
        StringBuilder sb = new StringBuilder();
        foreach (char c in raw.ToLower())
        {
            if (char.IsLetterOrDigit(c)) sb.Append(c);
            else if (c == '_' || c == ' ') sb.Append('_');
        }
        return sb.ToString();
    }

    private static Dictionary<string, string> LoadExistingJson(string path)
    {
        if (!File.Exists(path))
            return new Dictionary<string, string>();

        string json = File.ReadAllText(path);
        return SimpleJson.Deserialize(json);
    }

    private static void SaveJson(string path, Dictionary<string, string> dict)
    {
        string dir = Path.GetDirectoryName(path);
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        string json = SimpleJson.Serialize(dict);
        File.WriteAllText(path, json);
    }
}
#endif