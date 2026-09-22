using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Descobre o TEXTO que vai dentro de cada "keycap" da caixa de dica.
/// Nunca usa tecla fixa: teclado vem do KeybindManager (remapeável) e o nome
/// da tecla vem do próprio Input System, então respeita o layout do teclado
/// (ex: num AZERTY a tecla "W" do padrão aparece como "Z"). Controle: rótulo
/// se adapta a Xbox / PlayStation / outros.
/// Só usa caracteres que a "fonteSoulBorn SDF" tem (ASCII + acentos latinos).
/// </summary>
public static class HintLabels
{
    // Letras extras (além do ASCII imprimível) que a fonteSoulBorn SDF possui.
    private const string ExtraGlyphs = "¡¿ÀÁÂÃÄÇÉÊËÍÏÑÓÔÕÖÚÜàáâãäçéêëíïñóôõöúü";

    /// <summary>Preenche "output" com um rótulo por keycap. Retorna false se algo estava errado (já logado).</summary>
    public static bool Fill(List<string> output, HintAction action, string customAction,
                            HintPadButton padButton, bool usePad, Object logContext)
    {
        output.Clear();
        Gamepad pad = Gamepad.current;
        bool wantsPad = usePad && pad != null;

        switch (action)
        {
            case HintAction.Move:
                if (wantsPad)
                {
                    output.Add(Loc("hints.pad.left_stick", "Left Stick"));
                    return true;
                }
                return AddKeyboardKeys(output, logContext, "Up", "Left", "Down", "Right");

            case HintAction.Interact:
                if (wantsPad && padButton != HintPadButton.None)
                {
                    output.Add(PadLabel(pad, padButton));
                    return true;
                }
                return AddKeyboardKeys(output, logContext, "Interact");

            case HintAction.OpenMenu:
                if (wantsPad)
                {
                    output.Add(PadLabel(pad, HintPadButton.Start)); // MenuFadeController usa startButton
                    return true;
                }
                // MenuFadeController abre o menu com ESC fixo (não passa pelo KeybindManager).
                output.Add(KeyLabel(Key.Escape));
                return true;

            case HintAction.Custom:
                if (wantsPad && padButton != HintPadButton.None)
                {
                    output.Add(PadLabel(pad, padButton));
                    return true;
                }
                return AddKeyboardKeys(output, logContext, customAction);
        }

        output.Add("?");
        return false;
    }

    /// <summary>Retorna o ButtonControl do controle correspondente (ou null).</summary>
    public static ButtonControl GetPadButton(Gamepad pad, HintPadButton button)
    {
        if (pad == null) return null;

        switch (button)
        {
            case HintPadButton.South: return pad.buttonSouth;
            case HintPadButton.East: return pad.buttonEast;
            case HintPadButton.West: return pad.buttonWest;
            case HintPadButton.North: return pad.buttonNorth;
            case HintPadButton.Start: return pad.startButton;
            case HintPadButton.Select: return pad.selectButton;
            case HintPadButton.LeftShoulder: return pad.leftShoulder;
            case HintPadButton.RightShoulder: return pad.rightShoulder;
            case HintPadButton.LeftStickPress: return pad.leftStickButton;
            case HintPadButton.RightStickPress: return pad.rightStickButton;
        }
        return null;
    }

    private static bool AddKeyboardKeys(List<string> output, Object logContext, params string[] actions)
    {
        KeybindManager km = KeybindManager.Instance;
        if (km == null)
        {
            Debug.LogError("[HintLabels] KeybindManager.Instance não existe — não sei qual tecla mostrar. " +
                           "Comece o jogo pela cena Startup/StartMenu (o KeybindManager vem de lá).", logContext);
            output.Add("?");
            return false;
        }

        bool ok = true;
        for (int i = 0; i < actions.Length; i++)
        {
            Key key = string.IsNullOrEmpty(actions[i]) ? Key.None : km.GetKey(actions[i]);
            if (key == Key.None)
            {
                Debug.LogError($"[HintLabels] A ação '{actions[i]}' não existe no KeybindManager (ou está sem tecla).", logContext);
                ok = false;
            }
            output.Add(KeyLabel(key));
        }
        return ok;
    }

    private static string KeyLabel(Key key)
    {
        if (key == Key.None) return "?";

        // Teclas com nome "de palavra": vêm do hints.json (traduzidas).
        string locKey = null;
        switch (key)
        {
            case Key.Space: locKey = "hints.keys.space"; break;
            case Key.LeftShift:
            case Key.RightShift: locKey = "hints.keys.shift"; break;
            case Key.LeftCtrl:
            case Key.RightCtrl: locKey = "hints.keys.ctrl"; break;
            case Key.LeftAlt:
            case Key.RightAlt: locKey = "hints.keys.alt"; break;
            case Key.Tab: locKey = "hints.keys.tab"; break;
            case Key.Escape: locKey = "hints.keys.esc"; break;
            case Key.Enter:
            case Key.NumpadEnter: locKey = "hints.keys.enter"; break;
            case Key.Backspace: locKey = "hints.keys.backspace"; break;
            case Key.UpArrow: locKey = "hints.keys.arrow_up"; break;
            case Key.DownArrow: locKey = "hints.keys.arrow_down"; break;
            case Key.LeftArrow: locKey = "hints.keys.arrow_left"; break;
            case Key.RightArrow: locKey = "hints.keys.arrow_right"; break;
        }

        if (locKey != null && LocalizationManager.Instance != null)
            return LocalizationManager.Instance.GetText(locKey);

        // Demais teclas: nome que o Input System dá pra tecla no layout atual do teclado.
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            string display = kb[key].displayName;
            if (!string.IsNullOrEmpty(display) && IsFontSafe(display))
                return display.Length == 1 ? display.ToUpperInvariant() : display;
        }

        return key.ToString(); // nome do enum (ASCII), sempre seguro pra fonte
    }

    private static string PadLabel(Gamepad pad, HintPadButton button)
    {
        // Botões de face no PlayStation são símbolos (✕ ○ □ △) que a fonte não tem: usa o nome por extenso, traduzido.
        if (IsPlayStationPad(pad))
        {
            switch (button)
            {
                case HintPadButton.South: return Loc("hints.pad.cross", "Cross");
                case HintPadButton.East: return Loc("hints.pad.circle", "Circle");
                case HintPadButton.West: return Loc("hints.pad.square", "Square");
                case HintPadButton.North: return Loc("hints.pad.triangle", "Triangle");
            }
        }

        ButtonControl control = GetPadButton(pad, button);
        if (control == null) return "?";

        string label = control.shortDisplayName;
        if (string.IsNullOrEmpty(label) || !IsFontSafe(label)) label = control.displayName;
        if (string.IsNullOrEmpty(label) || !IsFontSafe(label)) label = button.ToString();
        return label;
    }

    private static bool IsPlayStationPad(Gamepad pad)
    {
        string layout = pad.layout;
        return !string.IsNullOrEmpty(layout) && (layout.StartsWith("DualShock") || layout.StartsWith("DualSense"));
    }

    private static string Loc(string key, string fallback)
    {
        return LocalizationManager.Instance != null ? LocalizationManager.Instance.GetText(key) : fallback;
    }

    /// <summary>True se todos os caracteres existem na fonteSoulBorn SDF (evita quadradinho/glifo faltando).</summary>
    private static bool IsFontSafe(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            bool ascii = c >= 32 && c <= 126;
            if (!ascii && ExtraGlyphs.IndexOf(c) < 0) return false;
        }
        return true;
    }
}
