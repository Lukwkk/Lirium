using UnityEngine;

/// <summary>
/// Checkpoint automático e invisível. Quando o player entra na área,
/// atualiza o capítulo/checkpoint/posição do save ativo e grava em disco
/// na hora — sem precisar apertar nada. Mostra o aviso "Salvando..." via
/// SaveIndicatorUI (se existir na cena).
///
/// MONTAGEM NO EDITOR:
/// 1. Crie um GameObject vazio no ponto do mapa onde o checkpoint deve
///    disparar (ex: no chão, numa transição de área, depois de uma cutscene).
/// 2. Adicione um Collider2D (ex: BoxCollider2D) e marque "Is Trigger".
/// 3. Coloque este script no mesmo GameObject.
/// 4. Preencha "checkpointId" com um id único (ex: "prologo_apos_intro").
/// 5. Preencha "chapterId" (ex: "prologo") — só precisa mudar se esse
///    checkpoint também marcar a virada pra um capítulo/subcapítulo novo.
/// 6. Se "salvarApenasUmaVez" estiver marcado, o checkpoint não vai
///    disparar de novo se o player passar por ele outra vez (evita ficar
///    reescrevendo o disco toda hora num ponto de passagem constante).
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class AutoSaveCheckpoint : MonoBehaviour
{
    [Header("Identificação do checkpoint")]
    [Tooltip("Id único deste checkpoint, usado como SaveData.checkpointId")]
    [SerializeField] private string checkpointId;

    [Tooltip("Capítulo ativo a partir deste ponto (deixe igual ao capítulo atual se não mudar aqui)")]
    [SerializeField] private string chapterId;

    [Tooltip("Opcional: subcapítulo, se estiver usando esse campo")]
    [SerializeField] private string subChapterId = "";

    [Tooltip("Opcional: id do personagem jogável a partir deste ponto")]
    [SerializeField] private string characterId = "";

    [Header("Comportamento")]
    [Tooltip("Tag usada pelo GameObject do jogador")]
    [SerializeField] private string playerTag = "Player";

    [Tooltip("Se marcado, só salva na primeira vez que o player passar por aqui")]
    [SerializeField] private bool salvarApenasUmaVez = true;

    private bool jaSalvou;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (salvarApenasUmaVez && jaSalvou) return;

        if (GameSaveManager.Instance == null)
        {
            Debug.LogWarning($"[AutoSaveCheckpoint] Nenhum GameSaveManager na cena, checkpoint '{checkpointId}' não salvou.");
            return;
        }

        jaSalvou = true;

        Vector3 pos = other.transform.position;
        GameSaveManager.Instance.SalvarProgresso(chapterId, subChapterId, characterId, checkpointId, pos.x, pos.y);
    }
}
