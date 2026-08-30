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

    [Tooltip("Id único pra lembrar que este diálogo já tocou, mesmo depois de recarregar o save (só usado se \"Tocar Apenas Uma Vez\" estiver marcado). Ex: \"prologo_bloco1_visto\". Deixe vazio se não precisar sobreviver a um reload.")]
    [SerializeField] private string flagId;

    [Header("Save")]
    [Tooltip("Se marcado, terminar este diálogo dispara um save automático (gatilho 2). Deixe desmarcado pra falas rápidas/sem importância na história.")]
    [SerializeField] private bool salvarAoInteragir = false;

    private bool jaTocou;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void Start()
    {
        // Se já tem uma flag salva de uma sessão anterior, respeita ela
        // (senão "Tocar Apenas Uma Vez" só funcionaria dentro da mesma sessão).
        if (tocarApenasUmaVez && !string.IsNullOrEmpty(flagId) && GameSaveManager.Instance != null)
            jaTocou = GameSaveManager.Instance.TemFlag(flagId);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (tocarApenasUmaVez && jaTocou) return;
        if (!other.CompareTag("Player")) return;

        jaTocou = true;
        PlayDialogue(HandleDialogueFinished);
    }

    private void HandleDialogueFinished()
    {
        // Marca a flag de "já tocou" (em memória) antes do save, pra ela já ir junto.
        if (tocarApenasUmaVez && !string.IsNullOrEmpty(flagId) && GameSaveManager.Instance != null)
            GameSaveManager.Instance.DefinirFlag(flagId);

        // Interagir com um NPC/objeto (diálogo) é um dos 3 gatilhos de save do jogo.
        // IMPORTANTE: grava em disco AGORA, sempre — mesmo com "Salvar Ao
        // Interagir" desmarcado, senão a flag de "já tocou" se perde se o
        // jogador recarregar o save antes do próximo autosave, e o diálogo
        // (que devia ser único) toca de novo. "salvarAoInteragir" só decide
        // se mostra o aviso "Salvando..." na tela.
        if (GameSaveManager.Instance != null)
            GameSaveManager.Instance.SaveCurrent(avisar: salvarAoInteragir);
    }
}
