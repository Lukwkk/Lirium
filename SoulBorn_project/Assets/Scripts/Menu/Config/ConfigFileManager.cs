using System;
using System.IO;
using UnityEngine;

// ============================================================
// SettingsData - todos os valores que vão pro config.rpgsave
// ============================================================
[Serializable]
public class SettingsData
{
    public int resIndex = 1;
    public int screenIndex = 2;
    public int brightIndex = 4;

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
            _cache = new SettingsData();
            return _cache;
        }

        string json = File.ReadAllText(FilePath);
        _cache = JsonUtility.FromJson<SettingsData>(json);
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
