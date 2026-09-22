using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Um personagem que já apareceu na história e pode ser mostrado na Home.</summary>
[Serializable]
public class BookCharacterEntry
{
    [Tooltip("Id do personagem, igual ao usado nos diálogos e no names.json (ex: alma, dym). Serve pra descobrir quem é o personagem atual.")]
    public string speakerId;

    [Tooltip("Retrato grande da página direita (ex: alma-image).")]
    public Sprite portrait;

    [Tooltip("Chaves do ingame_menu.json. Ex: ingame_menu.home.alma.name")]
    public string nameKey;
    public string fromKey;
    public string ageKey;
    public string bioKey;
}

// ============================================================================
// ABA HOME
//   Esquerda: tempo de jogo, capítulo, personagem atual e a lista de personagens.
//   Direita : ao selecionar um personagem, retrato grande, nome, idade e bio.
//
// Tempo, capítulo e personagem vêm dos sistemas que já existem (GameSaveManager,
// ChapterDatabase, CharacterNameDatabase) — este script só lê, não guarda nada.
// ============================================================================
public class HomePage : BookPage
{
    private const string KeyPlayTime = "ingame_menu.home.play_time";
    private const string KeyChapter = "ingame_menu.home.chapter";
    private const string KeyCurrentCharacter = "ingame_menu.home.current_character";
    private const string KeyAgeLabel = "ingame_menu.home.age_label";
    private const string KeyFromLabel = "ingame_menu.home.from_label";

    [Header("Página esquerda")]
    [SerializeField] private TMP_Text playTimeText;
    [SerializeField] private TMP_Text chapterText;
    [SerializeField] private TMP_Text currentCharacterText;
    [SerializeField] private BookListView characterList;

    [Header("Página direita")]
    [SerializeField] private BookDetailPanel detail;

    [Header("Personagens já vistos na história")]
    [Tooltip("Só coloque aqui quem o jogador já conheceu. Por enquanto: só a Alma.")]
    [SerializeField] private BookCharacterEntry[] characters;

    [Tooltip("Mostra também a linha 'Origem' abaixo da idade.")]
    [SerializeField] private bool showOriginInDetail = false;

    protected override void Awake()
    {
        base.Awake();
        if (characterList != null) characterList.SelectionChanged += OnCharacterSelected;
    }

    private void OnDestroy()
    {
        if (characterList != null) characterList.SelectionChanged -= OnCharacterSelected;
        UnsubscribeLanguage();
    }

    protected override void OnShown()
    {
        SubscribeLanguage();
        RefreshInfo();
        RebuildRoster(0);
    }

    protected override void OnHidden()
    {
        UnsubscribeLanguage();
    }

    public override void FocusDefault()
    {
        if (characterList != null) characterList.FocusSelected();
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
        RefreshInfo();
        RebuildRoster(characterList != null ? characterList.SelectedIndex : 0);
    }

    // --- Tempo / capítulo / personagem atual ---

    private void RefreshInfo()
    {
        SaveData save = GameSaveManager.Instance != null ? GameSaveManager.Instance.CurrentSave : null;

        float seconds = save != null ? save.playTimeSeconds : 0f;
        SetText(playTimeText, $"{BookUi.Loc(KeyPlayTime)}: {PlayTimeTracker.FormatTime(seconds)}");

        string chapterName = "-";
        if (save != null && ChapterDatabase.Instance != null)
        {
            ChapterInfo info = ChapterDatabase.Instance.GetChapter(save.chapterId);
            if (info != null) chapterName = BookUi.Loc(info.nameKey);
        }
        SetText(chapterText, $"{BookUi.Loc(KeyChapter)}: {chapterName}");

        SetText(currentCharacterText, $"{BookUi.Loc(KeyCurrentCharacter)}: {ResolveCurrentCharacterName(save)}");
    }

    // Mesma lógica do painel de diálogo: o personagem principal ("persPrinc") do capítulo
    // atual, segundo o names.json, é o que o jogador controla agora.
    private string ResolveCurrentCharacterName(SaveData save)
    {
        if (save == null || characters == null) return "-";

        if (CharacterNameDatabase.Instance != null && !string.IsNullOrEmpty(save.chapterId))
        {
            foreach (BookCharacterEntry entry in characters)
            {
                if (entry == null || string.IsNullOrEmpty(entry.speakerId)) continue;

                if (CharacterNameDatabase.Instance.TryGetCharacter(save.chapterId, entry.speakerId, out CharacterRole role, out string displayName)
                    && role == CharacterRole.PersPrinc)
                {
                    return displayName;
                }
            }
        }

        // Plano B: o characterId gravado no save (se algum checkpoint preencheu).
        if (!string.IsNullOrEmpty(save.characterId))
        {
            foreach (BookCharacterEntry entry in characters)
            {
                if (entry != null && entry.speakerId == save.characterId)
                    return BookUi.Loc(entry.nameKey);
            }
        }

        return "-";
    }

    // --- Lista de personagens + detalhe ---

    private void RebuildRoster(int preferredIndex)
    {
        if (characterList == null) return;

        List<BookListEntry> entries = new List<BookListEntry>();
        if (characters != null)
        {
            foreach (BookCharacterEntry entry in characters)
            {
                if (entry != null) entries.Add(new BookListEntry(BookUi.Loc(entry.nameKey)));
            }
        }

        characterList.Populate(entries, preferredIndex);
    }

    private void OnCharacterSelected(int index)
    {
        if (detail == null) return;

        if (characters == null || index < 0 || index >= characters.Length || characters[index] == null)
        {
            detail.ShowEmpty();
            return;
        }

        BookCharacterEntry entry = characters[index];

        string subtitle = $"{BookUi.Loc(KeyAgeLabel)}: {BookUi.Loc(entry.ageKey)}";
        if (showOriginInDetail && !string.IsNullOrEmpty(entry.fromKey))
            subtitle += $"\n{BookUi.Loc(KeyFromLabel)}: {BookUi.Loc(entry.fromKey)}";

        detail.Show(entry.portrait, BookUi.Loc(entry.nameKey), subtitle, BookUi.Loc(entry.bioKey));
    }

    private static void SetText(TMP_Text field, string value)
    {
        if (field != null) field.text = value;
    }
}
