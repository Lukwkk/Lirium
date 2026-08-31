using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

/// <summary>
/// Mantém este objeto ("InvisiblePlayer") seguindo o X do Player, mas com
/// Y travado — é este objeto que a câmera (Cinemachine) usa como alvo, não
/// o Player diretamente.
///
/// IMPORTANTE: como este objeto não é filho do Player, ele NÃO se move
/// sozinho quando o Player é teleportado (ex: ao entrar na gameplay, ou ao
/// carregar um checkpoint). Por isso o ChapterEntryPoint chama Resync()
/// manualmente logo depois de reposicionar o Player — sem isso, a câmera
/// fica presa na posição antiga mesmo com o Player já no lugar certo.
/// </summary>
public class movInv : MonoBehaviour
{
    public static movInv Instance { get; private set; }

    private Transform player;
    private float fixedY;

    private void Awake()
    {
        Instance = this;
        Debug.Log("[movInv] Awake — Instance registrado.");
    }

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
        fixedY = transform.position.y;
        Debug.Log($"[movInv] Start — player encontrado={(player != null)} | fixedY inicial={fixedY} | posição atual={transform.position}");
    }

    void LateUpdate()
    {
        if (player == null) return;

        transform.position = new Vector3(
            player.position.x,
            fixedY,
            transform.position.z
        );
    }

    /// <summary>Chame isso logo após teleportar o Player (ex: no ChapterEntryPoint)
    /// pra realinhar a câmera com a nova posição, em vez de esperar o próximo
    /// LateUpdate (que só corrigiria o X, mantendo o Y antigo).</summary>
    public void Resync(Vector2 novaPosicao)
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        Vector3 posicaoAntiga = transform.position;
        fixedY = novaPosicao.y;
        transform.position = new Vector3(novaPosicao.x, novaPosicao.y, transform.position.z);

        // Avisa o Cinemachine que este alvo TELEPORTOU (não andou suavemente).
        // Sem isso, a câmera pode tentar interpolar/damping da posição antiga
        // até a nova aos poucos, ou ficar olhando pro lugar errado — é isso
        // que causa o personagem aparecer "fora da câmera" quando a gameplay abre.
        Vector3 delta = transform.position - posicaoAntiga;
        CinemachineCore.OnTargetObjectWarped(transform, delta);

        Debug.Log($"[movInv] Resync chamado com {novaPosicao} — posição final do InvisiblePlayer: {transform.position}");
    }
}
