using TMPro;
using UnityEngine;

// Este é o PREFAB de uma linha da lista de documentos.
// Crie um prefab com um TextMeshPro dentro e coloque este script nele.
[RequireComponent(typeof(TMP_Text))]
public class DocumentEntryUI : MonoBehaviour
{
    private TMP_Text label;

    public string DocumentId { get; private set; }

    public void Setup(ItemData data)
    {
        if (label == null) label = GetComponent<TMP_Text>();
        DocumentId = data.id;
        label.text = data.name;
    }
}
