using UnityEngine;
using UnityEngine.InputSystem;

// Coloque este script no "Point" da página de Documentos (pode ser uma cópia
// separada da seta, já que é uma lista diferente da do inventário).
public class DocumentSelector : MonoBehaviour
{
    public DocumentManager documents;
    public RectTransform pointTransform;

    [Tooltip("Ajuste manual (em pixels) da posição da seta em relação ao texto de cada linha. Como a lista é dinâmica (documentos vão sendo criados), não dá pra calcular isso automaticamente feito no inventário.")]
    public Vector2 offset = new Vector2(-30f, 0f);

    private int currentIndex = 0;

    // Chamado toda vez que a página de documentos é aberta (o GameObject é ativado)
    private void OnEnable()
    {
        currentIndex = Mathf.Clamp(currentIndex, 0, Mathf.Max(0, documents.Count - 1));
        SnapToEntry(currentIndex);
        documents.UpdateDescription(currentIndex);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
            Move(1);
        else if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
            Move(-1);
    }

    private void Move(int direction)
    {
        if (documents.Count == 0) return;

        currentIndex = Mathf.Clamp(currentIndex + direction, 0, documents.Count - 1);
        documents.UpdateDescription(currentIndex);
        SnapToEntry(currentIndex);
    }

    private void SnapToEntry(int index)
    {
        if (pointTransform == null) return;

        DocumentEntryUI entry = documents.GetEntry(index);
        if (entry == null) return;

        RectTransform entryRect = entry.GetComponent<RectTransform>();
        if (entryRect == null) return;

        Vector3 pos = entryRect.position;
        pos.x += offset.x;
        pos.y += offset.y;
        pointTransform.position = pos;
    }
}
