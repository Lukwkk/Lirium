using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Uma categoria da aba Configurações: o texto do botão e o painel da direita.</summary>
[Serializable]
public class SettingsCategory
{
    [Tooltip("Chave de localização do nome. Ex: options.language, options.video, options.audio")]
    public string labelKey;

    [Tooltip("O painel (com CanvasGroup) que aparece na página direita ao escolher esta categoria.")]
    public CanvasGroup panel;
}

/// <summary>Painel de configurações que precisa carregar valores ao aparecer e gravar ao sair.</summary>
public interface ISettingsPanel
{
    /// <summary>O painel acabou de aparecer: releia os valores salvos.</summary>
    void Refresh();

    /// <summary>A página está saindo de vista: grave em disco o que mudou.</summary>
    void Commit();
}

// ============================================================================
// ABA CONFIGURAÇÕES  (só Idioma, Vídeo e Áudio)
//   Esquerda: os botões das categorias.
//   Direita : as opções da categoria escolhida (um painel por categoria).
// ============================================================================
public class SettingsPage : BookPage
{
    [SerializeField] private BookListView categoryList;

    [Tooltip("Uma entrada por categoria, na ordem em que aparecem na lista.")]
    [SerializeField] private SettingsCategory[] categories;

    protected override void Awake()
    {
        base.Awake();

        if (categoryList != null) categoryList.SelectionChanged += OnCategorySelected;
        HideAllPanels();
    }

    private void OnDestroy()
    {
        if (categoryList != null) categoryList.SelectionChanged -= OnCategorySelected;
        UnsubscribeLanguage();
        CommitAll();
    }

    protected override void OnShown()
    {
        SubscribeLanguage();
        RebuildCategories(0);
    }

    protected override void OnHidden()
    {
        UnsubscribeLanguage();
        CommitAll();
        HideAllPanels();
    }

    public override void FocusDefault()
    {
        if (categoryList != null) categoryList.FocusSelected();
    }

    private void SubscribeLanguage()
    {
        if (LocalizationManager.Instance == null) return;
        LocalizationManager.Instance.OnLanguageChanged -= OnLanguageChanged;
        LocalizationManager.Instance.OnLanguageChanged += OnLanguageChanged;
    }

    private void UnsubscribeLanguage()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= OnLanguageChanged;
    }

    private void OnLanguageChanged()
    {
        RebuildCategories(categoryList != null ? categoryList.SelectedIndex : 0);
    }

    private void RebuildCategories(int preferredIndex)
    {
        if (categoryList == null) return;

        List<BookListEntry> entries = new List<BookListEntry>();
        if (categories != null)
        {
            foreach (SettingsCategory category in categories)
            {
                if (category != null) entries.Add(new BookListEntry(BookUi.Loc(category.labelKey)));
            }
        }

        categoryList.Populate(entries, preferredIndex);
    }

    private void OnCategorySelected(int index)
    {
        if (categories == null) return;

        for (int i = 0; i < categories.Length; i++)
        {
            if (categories[i] == null || categories[i].panel == null) continue;

            bool visible = i == index;
            BookUi.SetVisible(categories[i].panel, visible);

            if (visible)
            {
                ISettingsPanel settingsPanel = categories[i].panel.GetComponent<ISettingsPanel>();
                if (settingsPanel != null) settingsPanel.Refresh();
            }
        }
    }

    private void HideAllPanels()
    {
        if (categories == null) return;

        foreach (SettingsCategory category in categories)
        {
            if (category != null) BookUi.SetVisible(category.panel, false);
        }
    }

    private void CommitAll()
    {
        if (categories == null) return;

        foreach (SettingsCategory category in categories)
        {
            if (category == null || category.panel == null) continue;

            ISettingsPanel settingsPanel = category.panel.GetComponent<ISettingsPanel>();
            if (settingsPanel != null) settingsPanel.Commit();
        }
    }
}
