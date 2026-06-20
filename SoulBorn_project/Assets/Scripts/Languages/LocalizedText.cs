using UnityEngine;
using TMPro;

// Adicionado automaticamente pelo LocalizationScanner em cada texto da cena.
// Quando o idioma muda, esse texto se atualiza sozinho.
[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizedText : MonoBehaviour
{
    [Tooltip("Chave gerada automaticamente pelo scanner. Não precisa editar na mão.")]
    public string key;

    private TextMeshProUGUI label;

    private void Awake()
    {
        label = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        LanguageManager.OnLanguageChanged += Refresh;

        // Se o LanguageManager já existe (veio de outra cena), atualiza na hora
        if (LanguageManager.Instance != null)
        {
            Refresh();
        }
    }

    private void OnDisable()
    {
        LanguageManager.OnLanguageChanged -= Refresh;
    }

    private void Refresh()
    {
        if (LanguageManager.Instance == null || label == null) return;
        label.text = LanguageManager.Instance.GetTranslation(key);
    }
}
