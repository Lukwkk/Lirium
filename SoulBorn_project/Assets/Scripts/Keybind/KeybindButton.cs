using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro; // Se seu projeto usa Text normal (não TextMeshPro), troque TMP_Text por Text abaixo.

// Coloque este script em cada botão da tela "Keyboard" (btnUp, btnDown, btnLeft,
// btnRight, btnRun, btnInt, btnInv, btnSC).
// No Inspector, preencha "Action Name" com o nome correspondente:
//   btnUp        -> "Up"
//   btnDown      -> "Down"
//   btnLeft      -> "Left"
//   btnRight     -> "Right"
//   btnRun       -> "Run"
//   btnInt       -> "Interact"
//   btnInv       -> "Inventory"
//   btnSC        -> "SkipCutscene"
// E arraste o texto que mostra a tecla atual (ex: "E", "Tab") em "Key Label".
[RequireComponent(typeof(Button))]
public class KeybindButton : MonoBehaviour
{
    [Tooltip("Precisa bater com uma chave do KeybindManager: Up, Down, Left, Right, Run, Interact, Inventory, SkipCutscene")]
    public string actionName;

    [Tooltip("Texto (TMP) que mostra a tecla atual, ex: 'W', 'E', 'Tab'")]
    public TMP_Text keyLabel;

    private Button button;
    private bool waitingForKey;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(StartRebind);

        if (KeybindManager.Instance != null)
            KeybindManager.Instance.OnKeybindChanged += HandleKeybindChanged;

        RefreshLabel();
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(StartRebind);

        if (KeybindManager.Instance != null)
            KeybindManager.Instance.OnKeybindChanged -= HandleKeybindChanged;

        waitingForKey = false;
    }

    private void StartRebind()
    {
        if (waitingForKey) return;

        waitingForKey = true;
        if (keyLabel != null)
            keyLabel.text = "...";
    }

    private void Update()
    {
        if (!waitingForKey) return;
        if (Keyboard.current == null) return;

        // ESC cancela sem trocar nada
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            waitingForKey = false;
            RefreshLabel();
            return;
        }

        foreach (var key in Keyboard.current.allKeys)
        {
            if (key.wasPressedThisFrame)
            {
                bool ok = KeybindManager.Instance.SetKey(actionName, key.keyCode);
                waitingForKey = false;
                if (!ok) RefreshLabel(); // tecla já usada em outra ação: mantém a antiga
                break;
            }
        }
    }

    private void HandleKeybindChanged(string action, Key newKey)
    {
        if (action == actionName)
            RefreshLabel();
    }

    private void RefreshLabel()
    {
        if (keyLabel == null || KeybindManager.Instance == null) return;
        keyLabel.text = KeyToDisplayString(KeybindManager.Instance.GetKey(actionName));
    }

    private string KeyToDisplayString(Key key)
    {
        switch (key)
        {
            case Key.LeftShift: return "Shift";
            case Key.RightShift: return "Shift";
            case Key.Space: return "Space";
            case Key.Tab: return "Tab";
            case Key.Escape: return "Esc";
            default: return key.ToString();
        }
    }
}