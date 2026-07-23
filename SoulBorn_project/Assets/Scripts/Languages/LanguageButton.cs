using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Coloque este script em cada um dos 3 botões de idioma na tela de opções.
/// Preencha "languageCode" com "en", "es" ou "pt" (deve bater com os códigos
/// usados dentro do JSON e na lista "idiomas" do config).
/// </summary>
[RequireComponent(typeof(Button))]
public class LanguageButton : MonoBehaviour
{
    [Tooltip("Código do idioma que este botão representa: en, es ou pt")]
    [SerializeField] private string languageCode;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.SetLanguage(languageCode);
    }
}
