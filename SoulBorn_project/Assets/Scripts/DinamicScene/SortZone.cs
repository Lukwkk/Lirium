using UnityEngine;
using System.Collections.Generic;

// Coloque este script no MESMO objeto que tem o Box Collider2D (Is Trigger)
// posicionado na área de baixo da árvore (a região onde o player deve ficar atrás).

public class SortZoneTrigger : MonoBehaviour
{
    private SpriteRenderer treeRenderer;

    // guarda o sortingOrder original de cada personagem que entrar,
    // pra poder devolver exatamente o mesmo valor quando ele sair
    private Dictionary<SpriteRenderer, int> originalOrders = new Dictionary<SpriteRenderer, int>();

    void Awake()
    {
        // pega o SpriteRenderer da árvore (no mesmo objeto ou no pai)
        treeRenderer = GetComponent<SpriteRenderer>();
        if (treeRenderer == null)
            treeRenderer = GetComponentInParent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        SpriteRenderer charRenderer = other.GetComponent<SpriteRenderer>();
        if (charRenderer == null || treeRenderer == null) return;

        // guarda o valor original só na primeira vez
        if (!originalOrders.ContainsKey(charRenderer))
            originalOrders[charRenderer] = charRenderer.sortingOrder;

        // joga o personagem pra trás da árvore
        charRenderer.sortingOrder = treeRenderer.sortingOrder - 1;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        SpriteRenderer charRenderer = other.GetComponent<SpriteRenderer>();
        if (charRenderer == null) return;

        // restaura o valor original (o padrão, na frente)
        if (originalOrders.ContainsKey(charRenderer))
        {
            charRenderer.sortingOrder = originalOrders[charRenderer];
            originalOrders.Remove(charRenderer);
        }
    }
}