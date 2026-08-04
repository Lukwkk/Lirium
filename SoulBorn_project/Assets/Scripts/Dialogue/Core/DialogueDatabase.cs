using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

/// <summary>
/// Lê TODOS os arquivos .json dentro de Resources/{resourcesFolder} de forma
/// ESTRUTURAL (diferente do LocalizationManager, que só enxerga a chave
/// final de tradução). Qualquer arquivo que tenha uma chave raiz "dialogue"
/// é lido e mesclado no mesmo banco de blocos — arquivos sem essa chave
/// (como language.json, names.json) são simplesmente ignorados.
///
/// Isso permite separar os diálogos em quantos arquivos você quiser, por
/// organização (ex: dialogue.json para a história principal,
/// dialogue_npcs.json para conversas de NPCs, dialogue_sidequests.json
/// para side quests, etc), desde que todos fiquem na mesma pasta
/// configurada abaixo.
///
/// Coloque este script num GameObject persistente, de preferência no mesmo
/// objeto do LocalizationManager (ex: "GameManager").
/// </summary>
public class DialogueDatabase : MonoBehaviour
{
    public static DialogueDatabase Instance { get; private set; }

    [Tooltip("Pasta dentro de Assets/Resources onde estão os arquivos .json de diálogo")]
    [SerializeField] private string resourcesFolder = "Localization/dialogos";

    private Dictionary<string, List<DialogueLineData>> blocks = new Dictionary<string, List<DialogueLineData>>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAllDialogueFiles();
    }

    private void LoadAllDialogueFiles()
    {
        blocks = new Dictionary<string, List<DialogueLineData>>();

        TextAsset[] jsonFiles = Resources.LoadAll<TextAsset>(resourcesFolder);

        foreach (TextAsset jsonFile in jsonFiles)
        {
            var parsed = ParseDialogueFile(jsonFile.text);
            MergeInto(blocks, parsed, jsonFile.name);
        }
    }

    /// <summary>Retorna a lista ordenada de falas de um bloco, ex: "prologo.blocodefala1".</summary>
    public List<DialogueLineData> GetBlock(string blockKey)
    {
        if (blocks.TryGetValue(blockKey, out var falas))
            return falas;

        Debug.LogError($"[DialogueDatabase] Bloco de diálogo não encontrado: '{blockKey}'.");
        return null;
    }

    /// <summary>
    /// Lê um único bloco direto do disco, sem depender da instância em runtime.
    /// Usado pelo botão de contexto "Sincronizar com JSON" nos triggers,
    /// funciona também fora do Play Mode (dentro do Editor). Procura em
    /// TODOS os arquivos .json da pasta, não só num arquivo fixo.
    /// </summary>
    public static List<DialogueLineData> LoadBlockFromDisk(string blockKey, string resourcesFolder = "Localization/dialogos")
    {
        TextAsset[] jsonFiles = Resources.LoadAll<TextAsset>(resourcesFolder);

        foreach (TextAsset jsonFile in jsonFiles)
        {
            var parsed = ParseDialogueFile(jsonFile.text);

            if (parsed.TryGetValue(blockKey, out var falas))
                return falas;
        }

        return null;
    }

    private static void MergeInto(Dictionary<string, List<DialogueLineData>> target, Dictionary<string, List<DialogueLineData>> source, string fileName)
    {
        foreach (var pair in source)
        {
            if (target.ContainsKey(pair.Key))
                Debug.LogWarning($"[DialogueDatabase] Bloco de diálogo duplicado: '{pair.Key}' (encontrado de novo em '{fileName}.json').");

            target[pair.Key] = pair.Value;
        }
    }

    private static Dictionary<string, List<DialogueLineData>> ParseDialogueFile(string jsonText)
    {
        var result = new Dictionary<string, List<DialogueLineData>>();

        JObject root;
        try
        {
            root = JObject.Parse(jsonText);
        }
        catch
        {
            // Não é um JSON válido para nós (ou nem é JSON) — ignora silenciosamente.
            return result;
        }

        JObject dialogueRoot = root["dialogue"] as JObject;

        // Arquivos sem a chave raiz "dialogue" (language.json, names.json, etc)
        // simplesmente não são arquivos de diálogo — ignora sem erro.
        if (dialogueRoot == null)
            return result;

        // dialogue -> capitulo -> blocodefala -> falaNN -> { speaker, portrait, prtnumber, voice, text }
        foreach (var capituloProp in dialogueRoot.Properties())
        {
            JObject capituloObj = capituloProp.Value as JObject;
            if (capituloObj == null) continue;

            foreach (var blocoProp in capituloObj.Properties())
            {
                JObject blocoObj = blocoProp.Value as JObject;
                if (blocoObj == null) continue;

                string blockKey = $"{capituloProp.Name}.{blocoProp.Name}";
                var falas = new List<DialogueLineData>();

                foreach (var falaProp in blocoObj.Properties())
                {
                    JObject falaObj = falaProp.Value as JObject;
                    if (falaObj == null) continue;

                    falas.Add(new DialogueLineData
                    {
                        falaKey = falaProp.Name,
                        speaker = falaObj["speaker"]?.ToString(),
                        portrait = falaObj["portrait"]?.ToString(),
                        prtnumber = falaObj["prtnumber"]?.ToString(),
                        voice = falaObj["voice"]?.ToString(),
                        localizationKey = $"dialogue.{capituloProp.Name}.{blocoProp.Name}.{falaProp.Name}.text"
                    });
                }

                if (result.ContainsKey(blockKey))
                    Debug.LogWarning($"Bloco de diálogo duplicado dentro do mesmo arquivo: '{blockKey}'.");

                result[blockKey] = falas;
            }
        }

        return result;
    }
}