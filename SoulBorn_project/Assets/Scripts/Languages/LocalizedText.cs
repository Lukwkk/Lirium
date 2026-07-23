using UnityEngine;
using TMPro;

/// <summary>
/// Coloque este script em qualquer GameObject que tenha um componente de texto
/// (TextMeshProUGUI ou o Text legado da UI). Preencha "localizationKey" com o
/// caminho da chave no JSON, ex: "return" ou "start_menu.startgame".
/// O texto se atualiza sozinho sempre que o idioma mudar.
/// </summary>
[DisallowMultipleComponent]
public class LocalizedText : MonoBehaviour
{
    [Tooltip("Caminho da chave no JSON. Ex: 'return' ou 'start_menu.startgame'")]
    [SerializeField] private string localizationKey;

    private TMP_Text tmpText;
    private UnityEngine.UI.Text uiText;

    private void Awake()
    {
        tmpText = GetComponent<TMP_Text>();
        uiText = GetComponent<UnityEngine.UI.Text>();
    }

    private void OnEnable()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += UpdateText;
            UpdateText();
        }
        else
        {
            // Caso este objeto seja ativado antes do LocalizationManager existir,
            // tenta de novo depois que tudo estiver inicializado.
            Invoke(nameof(TryLateSubscribe), 0.05f);
        }
    }

    private void TryLateSubscribe()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += UpdateText;
            UpdateText();
        }
    }

    private void OnDisable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= UpdateText;
    }

    private void UpdateText()
    {
        if (string.IsNullOrEmpty(localizationKey)) return;

        string translated = LocalizationManager.Instance.GetText(localizationKey);

        if (tmpText != null) tmpText.text = translated;
        else if (uiText != null) uiText.text = translated;
        else Debug.LogWarning($"'{gameObject.name}' tem LocalizedText mas nenhum componente de texto (TMP_Text ou Text).");
    }
}
