using UnityEngine;

/// <summary>
/// Modo "Aproximação": o diálogo dispara automaticamente quando o player
/// entra na área (Collider2D marcado como Trigger).
/// Coloque este script num GameObject com um Collider2D (isTrigger = true),
/// representando a "HotBox".
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DialogueTriggerOnApproach : DialogueTriggerBase
{
    [Tooltip("Se marcado, este diálogo só dispara uma vez")]
    [SerializeField] private bool tocarApenasUmaVez = true;

    private bool jaTocou;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (tocarApenasUmaVez && jaTocou) return;
        if (!other.CompareTag("Player")) return;

        jaTocou = true;
        PlayDialogue();
    }
}
