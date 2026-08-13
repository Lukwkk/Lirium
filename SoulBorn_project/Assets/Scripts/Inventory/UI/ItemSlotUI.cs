using TMPro;
using UnityEngine;

// Coloque este script em cada um dos GameObjects item1, item2, ..., item13
// (os que têm o componente TextMeshPro - Text).
[RequireComponent(typeof(TMP_Text))]
public class ItemSlotUI : MonoBehaviour
{
    private TMP_Text label;

    // Busca o TMP_Text sob demanda (em vez de só no Awake) porque este slot
    // pode estar dentro de uma página desativada por padrão, e um GameObject
    // desativado nunca roda Awake().
    private TMP_Text Label
    {
        get
        {
            if (label == null) label = GetComponent<TMP_Text>();
            return label;
        }
    }

    // Id do item guardado neste slot. Vazio = slot livre.
    public string ItemId { get; private set; } = "";
    public bool IsEmpty => string.IsNullOrEmpty(ItemId);

    private const string EMPTY_TEXT = "...";

    // Chamado quando um item é adicionado a este slot (ao pegar no mundo).
    // O slot sempre mostra o nome do item; a descrição fica no txtDescription.
    public void SetItem(ItemData data)
    {
        ItemId = data.id;
        if (Label != null) Label.text = data.name;
    }

    // Esvazia o slot (usado no "jogar fora")
    public void Clear()
    {
        ItemId = "";
        if (Label != null) Label.text = EMPTY_TEXT;
    }
}