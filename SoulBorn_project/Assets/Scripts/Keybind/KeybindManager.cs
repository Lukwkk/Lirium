using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Coloque este script em um GameObject persistente na cena inicial (ex: "Managers").
// Guarda qual tecla cada ação do jogo usa e salva/carrega isso em PlayerPrefs,
// assim o jogador não perde as configurações ao fechar o jogo.
public class KeybindManager : MonoBehaviour
{
    public static KeybindManager Instance { get; private set; }

    private const string PrefsPrefix = "keybind_";

    // Teclas padrão (usadas na primeira vez que o jogo roda, ou no "Restaurar padrão").
    private readonly Dictionary<string, Key> defaultBindings = new Dictionary<string, Key>
    {
        { "Up", Key.W },
        { "Down", Key.S },
        { "Left", Key.A },
        { "Right", Key.D },
        { "Run", Key.LeftShift },
        { "Interact", Key.F },
        { "Inventory", Key.Tab },
        { "SkipCutscene", Key.Space },
    };

    private Dictionary<string, Key> currentBindings = new Dictionary<string, Key>();

    // Disparado toda vez que uma tecla muda, pra UI (KeybindButton) se atualizar sozinha.
    public event Action<string, Key> OnKeybindChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAllBindings();
    }

    private void LoadAllBindings()
    {
        foreach (var pair in defaultBindings)
        {
            string saved = PlayerPrefs.GetString(PrefsPrefix + pair.Key, pair.Value.ToString());
            currentBindings[pair.Key] = Enum.TryParse(saved, out Key parsedKey) ? parsedKey : pair.Value;
        }
    }

    // --- Consultas usadas pelos scripts de gameplay (PlayerMovement, PlayerInteraction, etc.) ---

    public Key GetKey(string action)
    {
        if (currentBindings.TryGetValue(action, out Key key))
            return key;

        Debug.LogWarning($"[KeybindManager] Ação '{action}' não existe nos bindings.");
        return Key.None;
    }

    public bool IsPressed(string action)
    {
        Key key = GetKey(action);
        return key != Key.None && Keyboard.current != null && Keyboard.current[key].isPressed;
    }

    public bool WasPressedThisFrame(string action)
    {
        Key key = GetKey(action);
        return key != Key.None && Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;
    }

    // --- Escrita, usada pela tela de configurações (KeybindButton) ---

    // Retorna false (e não aplica) se a tecla já estiver em uso por outra ação.
    public bool SetKey(string action, Key newKey, bool allowDuplicate = false)
    {
        if (!currentBindings.ContainsKey(action))
        {
            Debug.LogWarning($"[KeybindManager] Tentou trocar uma ação inexistente: {action}");
            return false;
        }

        if (!allowDuplicate)
        {
            foreach (var pair in currentBindings)
            {
                if (pair.Key != action && pair.Value == newKey)
                {
                    Debug.LogWarning($"[KeybindManager] A tecla '{newKey}' já está em uso em '{pair.Key}'.");
                    return false;
                }
            }
        }

        currentBindings[action] = newKey;
        PlayerPrefs.SetString(PrefsPrefix + action, newKey.ToString());
        PlayerPrefs.Save();

        OnKeybindChanged?.Invoke(action, newKey);
        return true;
    }

    public void ResetToDefault(string action)
    {
        if (defaultBindings.TryGetValue(action, out Key defaultKey))
            SetKey(action, defaultKey, allowDuplicate: true);
    }

    public void ResetAllToDefault()
    {
        foreach (var pair in defaultBindings)
            SetKey(pair.Key, pair.Value, allowDuplicate: true);
    }
}
