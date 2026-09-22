using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Dados de uma linha da lista.</summary>
public class BookListEntry
{
    public string label;
    public Sprite icon;

    public BookListEntry(string label, Sprite icon = null)
    {
        this.label = label;
        this.icon = icon;
    }
}

// ============================================================================
// A lista rolável da página esquerda. Vai no objeto "ScrollView" da lista.
// Cria as linhas a partir do prefab, guarda qual está selecionada e avisa a
// página (SelectionChanged) — a página é quem decide o que mostrar na direita.
// ============================================================================
public class BookListView : MonoBehaviour
{
    [Tooltip("PREFAB da linha (arraste do Project, não da Hierarchy).")]
    [SerializeField] private BookListRow rowPrefab;

    [Tooltip("O 'Content' do ScrollView — onde as linhas são criadas.")]
    [SerializeField] private RectTransform content;

    [Tooltip("O ScrollRect (usado pra rolar até a linha selecionada por teclado).")]
    [SerializeField] private ScrollRect scrollRect;

    private readonly List<BookListRow> rows = new List<BookListRow>();

    /// <summary>Índice selecionado, ou -1 se a lista está vazia.</summary>
    public int SelectedIndex { get; private set; } = -1;
    public int Count => rows.Count;

    /// <summary>Disparado quando a seleção muda (e depois de cada Populate). -1 = lista vazia.</summary>
    public event Action<int> SelectionChanged;

    /// <summary>Recria todas as linhas e seleciona "preferredIndex" (ou a mais próxima).</summary>
    public void Populate(IList<BookListEntry> entries, int preferredIndex = 0)
    {
        Clear();

        if (rowPrefab == null || content == null)
        {
            Debug.LogError($"[BookListView] '{name}': 'Row Prefab' ou 'Content' não configurados no Inspector.");
            return;
        }

        if (entries != null)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                BookListRow row = Instantiate(rowPrefab, content);
                row.Setup(this, i, entries[i].label, entries[i].icon);
                rows.Add(row);
            }
        }

        if (rows.Count == 0)
        {
            SelectedIndex = -1;
            if (SelectionChanged != null) SelectionChanged(-1);
            return;
        }

        int index = Mathf.Clamp(preferredIndex, 0, rows.Count - 1);
        SelectedIndex = -1;
        ApplySelection(index);

        if (isActiveAndEnabled) StartCoroutine(ScrollToSelectedNextFrame());
    }

    /// <summary>Seleciona uma linha por código (sem mexer no foco do teclado).</summary>
    public void Select(int index)
    {
        HandleRowSelected(index);
    }

    /// <summary>Põe o foco do teclado/controle na linha selecionada (pra Cima/Baixo funcionarem).</summary>
    public void FocusSelected()
    {
        if (SelectedIndex >= 0 && SelectedIndex < rows.Count)
            BookUi.Focus(rows[SelectedIndex].gameObject);
    }

    // Chamado pelas linhas (clique ou foco por teclado).
    internal void HandleRowSelected(int index)
    {
        if (index < 0 || index >= rows.Count) return;
        if (index == SelectedIndex) return;

        ApplySelection(index);
        EnsureVisible(rows[index]);
    }

    private void ApplySelection(int index)
    {
        if (SelectedIndex >= 0 && SelectedIndex < rows.Count)
            rows[SelectedIndex].SetSelected(false);

        SelectedIndex = index;
        rows[index].SetSelected(true);

        if (SelectionChanged != null) SelectionChanged(index);
    }

    private void Clear()
    {
        foreach (BookListRow row in rows)
        {
            if (row == null) continue;
            row.gameObject.SetActive(false); // sai do layout já, Destroy só acontece no fim do frame
            Destroy(row.gameObject);
        }

        rows.Clear();
        SelectedIndex = -1;
    }

    // O layout só fica pronto no frame seguinte ao Populate.
    private IEnumerator ScrollToSelectedNextFrame()
    {
        yield return null;

        if (SelectedIndex < 0 || SelectedIndex >= rows.Count || rows[SelectedIndex] == null) yield break;

        if (SelectedIndex == 0 && content != null)
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, 0f);
        else
            EnsureVisible(rows[SelectedIndex]);
    }

    // Rola o conteúdo o mínimo necessário pra a linha caber na área visível.
    private void EnsureVisible(BookListRow row)
    {
        if (scrollRect == null || content == null || row == null) return;

        RectTransform viewport = scrollRect.viewport != null
            ? scrollRect.viewport
            : (RectTransform)scrollRect.transform;

        Vector3[] rowCorners = new Vector3[4];
        ((RectTransform)row.transform).GetWorldCorners(rowCorners); // 0 = baixo-esq, 1 = cima-esq

        Rect view = viewport.rect;
        float rowTop = viewport.InverseTransformPoint(rowCorners[1]).y;
        float rowBottom = viewport.InverseTransformPoint(rowCorners[0]).y;

        if (rowTop > view.yMax)
            content.anchoredPosition += new Vector2(0f, view.yMax - rowTop);
        else if (rowBottom < view.yMin)
            content.anchoredPosition += new Vector2(0f, view.yMin - rowBottom);
    }
}
