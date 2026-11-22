using System;
using System.IO;
using UnityEngine;

// ============================================================
// SettingsData - todos os valores que vão pro config.rpgsave
// ============================================================
[Serializable]
public class SettingsData
{
    // resIndex é LEGADO (índice da lista fixa antiga 1280x720/1920x1080/2560x1440/3840x2160).
    // Só é lido em configs antigas; a resolução de verdade agora é resWidth x resHeight.
    public int resIndex = 1;
    public int screenIndex = 2;
    public int brightIndex = 4;

    // Vídeo v1: tamanho real escolhido/validado pelo DisplaySettingsManager (0 = ainda não definido).
    public int resWidth = 0;
    public int resHeight = 0;
    public int displayVersion = 0;

    public float generalVolume = 1f;
    public float musicVolume = 1f;
    public float effectsVolume = 1f;
}

// ============================================================
// ConfigFileManager
// Salva/Carrega TODAS as configs em um único arquivo:
// Application.persistentDataPath/config.rpgsave
// ============================================================
public static class ConfigFileManager
{
    private const string FileName = "config.rpgsave";
    private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    private static SettingsData _cache;

    /// <summary>True se existia um config.rpgsave quando o jogo carregou. False = primeira execução (ou arquivo ilegível).</summary>
    public static bool LoadedFromExistingFile { get; private set; }

    /// <summary>Config atual em memória (carrega do arquivo se ainda não carregou).</summary>
    public static SettingsData Current
    {
        get
        {
            if (_cache == null) _cache = Load();
            return _cache;
        }
    }

    /// <summary>Salva o estado atual (Current) no arquivo config.rpgsave.</summary>
    public static void Save()
    {
        string json = JsonUtility.ToJson(Current, true);
        File.WriteAllText(FilePath, json);
        Debug.Log($"[ConfigFileManager] Config salva em: {FilePath}");
    }

    /// <summary>Carrega do arquivo config.rpgsave. Se não existir, cria um padrão.</summary>
    public static SettingsData Load()
    {
        if (!File.Exists(FilePath))
        {
            Debug.Log("[ConfigFileManager] Nenhum config.rpgsave encontrado, usando padrão.");
            LoadedFromExistingFile = false;
            _cache = new SettingsData();
            return _cache;
        }

        string json = File.ReadAllText(FilePath);
        _cache = JsonUtility.FromJson<SettingsData>(json);

        if (_cache == null)
        {
            // Arquivo vazio/corrompido: trata como primeira execução em vez de dar NullReference.
            LoadedFromExistingFile = false;
            _cache = new SettingsData();
            return _cache;
        }

        LoadedFromExistingFile = true;
        return _cache;
    }

    /// <summary>Apaga o arquivo de config (volta ao padrão).</summary>
    public static void DeleteSave()
    {
        if (File.Exists(FilePath))
            File.Delete(FilePath);
        _cache = new SettingsData();
    }
}
