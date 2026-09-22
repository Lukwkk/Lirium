using UnityEngine;
using UnityEngine.EventSystems;

// Utilitários pequenos usados por todo o menu em livro.
public static class BookUi
{
    /// <summary>Mostra/esconde um objeto de UI SEM usar SetActive (só CanvasGroup),
    /// assim tudo dentro dele continua inicializado e o layout continua calculado.</summary>
    public static void SetVisible(CanvasGroup group, bool visible)
    {
        if (group == null) return;
        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
    }

    /// <summary>Texto traduzido de uma chave do LocalizationManager (mesma notação de
    /// ponto do LocalizedText). Chave vazia devolve texto vazio.</summary>
    public static string Loc(string key)
    {
        if (string.IsNullOrEmpty(key)) return string.Empty;
        return LocalizationManager.Instance != null
            ? LocalizationManager.Instance.GetText(key)
            : key;
    }

    /// <summary>Põe o foco do EventSystem (teclado/controle) em um objeto. null limpa o foco.</summary>
    public static void Focus(GameObject target)
    {
        if (EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(target);
    }
}
