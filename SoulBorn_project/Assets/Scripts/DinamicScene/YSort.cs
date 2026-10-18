using UnityEngine;

/// <summary>
/// Y-sort (profundidade por posição Y) para visão top-down / 2.5D.
///
/// Quanto MAIS BAIXO o ponto de âncora está na tela (Y menor), mais À FRENTE o objeto
/// é desenhado. Assim o player passa na frente de uma árvore quando está abaixo da base
/// dela, e passa atrás quando está acima.
///
/// COMO USAR (objeto novo no mapa):
///   1) No SpriteRenderer, ponha a Sorting Layer "World" (a mesma do Player).
///   2) Add Component > YSort. Pronto — árvores/pedras/grama já funcionam com os padrões.
///   Player, NPCs e inimigos: o componente detecta sozinho (Rigidbody2D/Animator) e já
///   liga "Update Every Frame" e usa o collider dos pés como âncora.
///
/// REGRA DE OURO: o Y-sort só compara objetos que estão na MESMA Sorting Layer.
/// Fundo/céu/dunas/areia ficam em outra layer (Background) e NÃO usam este componente.
///
/// Não mexe em Z, em animações nem na câmera: só escreve SpriteRenderer.sortingOrder.
/// Só atua em Play (não altera a cena salva).
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public class YSort : MonoBehaviour
{
    public enum AnchorMode
    {
        /// <summary>Base do sprite (borda de baixo). Padrão para árvores, pedras, grama, itens.</summary>
        SpriteBottom,
        /// <summary>Posição de um Transform: o próprio objeto ou um filho vazio ("SortPoint") que você posiciona.</summary>
        TransformPosition,
        /// <summary>Centro de um Collider2D. Ideal p/ o Player: usa o collider fino dos pés.</summary>
        ColliderCenter
    }

    [Header("Âncora: de onde vem o Y que decide quem fica na frente")]
    [SerializeField] private AnchorMode anchorMode = AnchorMode.SpriteBottom;

    [Tooltip("Modo TransformPosition: usa a posição deste Transform. Vazio = o próprio objeto.")]
    [SerializeField] private Transform anchorTransform;

    [Tooltip("Modo ColliderCenter: collider usado como âncora. Vazio = o collider sólido (não-trigger) mais baixo deste objeto.")]
    [SerializeField] private Collider2D anchorCollider;

    [Tooltip("Ajuste fino, em unidades de mundo.\n" +
             "POSITIVO = o objeto conta como mais ao fundo (fica ATRÁS do player por mais tempo).\n" +
             "NEGATIVO = o objeto conta como mais à frente (fica NA FRENTE do player por mais tempo).\n" +
             "Ex.: copa de árvore que deve cobrir o player => valor negativo.")]
    [SerializeField] private float yOffset = 0f;

    [Header("Ordenação")]
    [Tooltip("Resolução do Y. 100 = distingue 0,01 unidade. O Order in Layer do Unity vai de -32768 a 32767, " +
             "então com 100 o mapa pode ter Y de -327 a +327. Se o seu mapa for maior em Y, diminua (ex.: 10).")]
    [SerializeField] private int multiplier = 100;

    [Tooltip("Soma fixa no Order in Layer final. Raro: empurra o objeto alguns passos à frente/atrás sem mexer no Y.")]
    [SerializeField] private int orderOffset = 0;

    [Tooltip("LIGUE para quem se move (Player, NPC, inimigos). DESLIGADO = calcula uma vez ao ativar (árvores, pedras...).")]
    [SerializeField] private bool updateEveryFrame = false;

    [Header("Segurança")]
    [Tooltip("Se não estiver vazio, avisa no Console quando o SpriteRenderer não estiver nesta Sorting Layer. " +
             "Apague o texto para desligar o aviso.")]
    [SerializeField] private string expectedSortingLayer = "World";

    private SpriteRenderer _sr;
    private Collider2D _autoCollider;
    private bool _autoColliderSearched;
    private bool _warnedNoCollider;

    private SpriteRenderer SR
    {
        get
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            return _sr;
        }
    }

    // Chamado pelo Editor ao adicionar o componente (ou em "Reset"): escolhe padrões sensatos.
    private void Reset()
    {
        bool moves = GetComponent<Rigidbody2D>() != null || GetComponent<Animator>() != null;
        updateEveryFrame = moves;

        if (moves)
        {
            foreach (Collider2D c in GetComponents<Collider2D>())
            {
                if (!c.isTrigger)
                {
                    anchorMode = AnchorMode.ColliderCenter;
                    break;
                }
            }
        }
    }

    private void OnEnable()
    {
        WarnIfWrongLayer();
        Apply();
    }

    private void LateUpdate()
    {
        // LateUpdate roda depois do Animator e depois da física/interpolação do Rigidbody2D,
        // então lê a posição já final do frame. Não interfere no Cinemachine.
        if (updateEveryFrame) Apply();
    }

    /// <summary>Recalcula o sortingOrder agora. Chame se mudar o sprite/posição de um objeto "estático" em runtime.</summary>
    public void Apply()
    {
        float y = GetAnchorY() + yOffset;
        int order = orderOffset - Mathf.RoundToInt(y * multiplier);
        order = Mathf.Clamp(order, short.MinValue, short.MaxValue);

        if (SR.sortingOrder != order)
            SR.sortingOrder = order;
    }

    private float GetAnchorY()
    {
        switch (anchorMode)
        {
            case AnchorMode.TransformPosition:
                return (anchorTransform != null ? anchorTransform : transform).position.y;

            case AnchorMode.ColliderCenter:
                Collider2D c = ResolveCollider();
                if (c != null)
                    return c.transform.TransformPoint(c.offset).y; // usa o Transform (já interpolado), não o estado da física

                if (!_warnedNoCollider)
                {
                    _warnedNoCollider = true;
                    Debug.LogWarning($"[YSort] '{name}' está em ColliderCenter mas não achou um Collider2D sólido; usando a base do sprite.", this);
                }
                break;
        }

        return SR.bounds.min.y; // SpriteBottom (e fallback)
    }

    private Collider2D ResolveCollider()
    {
        if (anchorCollider != null) return anchorCollider;
        if (_autoColliderSearched) return _autoCollider;

        _autoColliderSearched = true;
        float lowest = float.MaxValue;
        foreach (Collider2D c in GetComponents<Collider2D>())
        {
            if (c.isTrigger) continue;
            float y = c.transform.TransformPoint(c.offset).y;
            if (y < lowest)
            {
                lowest = y;
                _autoCollider = c;
            }
        }
        return _autoCollider;
    }

    private void WarnIfWrongLayer()
    {
        if (string.IsNullOrEmpty(expectedSortingLayer)) return;
        if (SR.sortingLayerName != expectedSortingLayer)
        {
            Debug.LogWarning(
                $"[YSort] '{name}' está na Sorting Layer '{SR.sortingLayerName}', mas o esperado é '{expectedSortingLayer}'. " +
                "O Y-sort só compara objetos da MESMA layer.", this);
        }
    }

#if UNITY_EDITOR
    // Ao selecionar o objeto, desenha a "linha de profundidade" (amarela) na Scene view.
    // Tudo cuja linha estiver MAIS ABAIXO fica na frente. Use para ajustar Y Offset / SortPoint.
    private void OnDrawGizmosSelected()
    {
        if (SR == null) return;

        float y = GetAnchorY() + yOffset;
        Bounds b = SR.bounds;
        float halfWidth = Mathf.Max(b.extents.x, 0.5f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(b.center.x - halfWidth, y, transform.position.z),
                        new Vector3(b.center.x + halfWidth, y, transform.position.z));
        Gizmos.DrawWireSphere(new Vector3(b.center.x, y, transform.position.z), 0.12f);
    }
#endif
}
