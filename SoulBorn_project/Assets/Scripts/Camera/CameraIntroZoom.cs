using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Efeito de câmera para o início da gameplay:
/// - Começa com a câmera MAIS PERTO (orthographic size menor).
/// - Conforme o jogador anda, a câmera vai afastando suavemente
///   até chegar no tamanho normal (farSize).
///
/// COMO USAR:
/// 1) Adicione este script no MESMO GameObject que tem o CinemachineCamera
///    (no seu projeto, esse objeto se chama "CM").
/// 2) Arraste o CinemachineCamera e o Transform do Player nos campos
///    "Cine Camera" e "Player" no Inspector (ou deixe em branco que o
///    script tenta achar sozinho).
/// 3) Ajuste closeSize / farSize / walkDistanceToZoomOut do seu jeito.
/// </summary>
[RequireComponent(typeof(CinemachineCamera))]
public class CameraIntroZoom : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("O CinemachineCamera que está sendo usado na cena (objeto 'CM').")]
    public CinemachineCamera cineCamera;

    [Tooltip("Transform do Player (objeto com a tag 'Player'). Se deixar vazio, o script procura sozinho.")]
    public Transform player;

    [Tooltip("O CinemachineFollow que está no MESMO objeto 'CM'. Usado pra travar a borda de baixo da câmera.")]
    public CinemachineFollow cinemachineFollow;

    [Header("Zoom (Orthographic Size)")]
    [Tooltip("Tamanho da câmera no início — quanto MENOR, mais perto.")]
    public float closeSize = 4f;

    [Tooltip("Tamanho final da câmera — normalmente o valor que já está configurado no CinemachineCamera hoje.")]
    public float farSize = 10f;

    [Tooltip("Quantas unidades o jogador precisa andar (no total) até a câmera chegar no tamanho final.")]
    public float walkDistanceToZoomOut = 10f;

    [Header("Enquadramento vertical")]
    [Tooltip("Se marcado, a câmera só 'abre' pra cima e pros lados — a borda de BAIXO fica travada no mesmo lugar de quando estava com closeSize, pra nunca revelar área abaixo do limite do mapa.")]
    public bool lockBottomEdge = true;

    [Tooltip("Ajuste fino (em unidades do mundo). Se ainda aparecer uma tirinha de fundo vazio embaixo mesmo com a borda travada, aumente aos poucos (ex: 0.2, 0.5, 1...) até sumir. Empurra o enquadramento pra cima o tempo todo, inclusive no closeSize.")]
    public float bottomEdgeMargin = 0f;

    [Header("Suavização")]
    [Tooltip("Quão rápido a câmera acompanha o zoom alvo. Maior = mais rápido.")]
    public float smoothSpeed = 2f;

    private float _initialFollowOffsetY;

    private Vector3 _lastPosition;
    private float _distanceWalked;
    private bool _initialized;

    void Start()
    {
        if (cineCamera == null)
            cineCamera = GetComponent<CinemachineCamera>();

        if (cinemachineFollow == null)
            cinemachineFollow = GetComponent<CinemachineFollow>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        _initialFollowOffsetY = cinemachineFollow != null ? cinemachineFollow.FollowOffset.y : 0f;

        // Só faz o efeito de "câmera perto -> afastando" na PRIMEIRA entrada no capítulo.
        // IMPORTANTE: usamos a flag congelada do ChapterEntryPoint (e não o SaveData
        // direto), porque o placeholder de introdução marca o checkpoint no mesmo
        // frame — reler o save aqui já mostraria "não é mais novo" mesmo sendo a
        // primeira entrada de verdade.
        bool ehPrimeiraEntrada = ChapterEntryPoint.EstaEhAPrimeiraEntradaNoCapitulo;

        if (!ehPrimeiraEntrada)
        {
            SetOrthoSize(farSize);
            ApplyVerticalAnchor(farSize);
            _distanceWalked = walkDistanceToZoomOut; // já "conta" como zoom concluído
            _initialized = true;
            if (player != null) _lastPosition = player.position;
            return;
        }

        // Começa com a câmera mais perto
        SetOrthoSize(closeSize);
        ApplyVerticalAnchor(closeSize);

        // IMPORTANTE: não capturamos a posição inicial aqui. Scripts como o
        // ChapterEntryPoint teleportam o Player no próprio Start(), e a ordem
        // de execução entre scripts não é garantida — se a gente pegasse a
        // posição aqui, podia pegar o lugar ERRADO (de antes do teleporte).
        // Por isso a captura acontece no primeiro Update() (linha abaixo),
        // que sempre roda depois de todos os Start() do frame.
        _initialized = false;
        _distanceWalked = 0f;
    }

    void Update()
    {
        if (player == null || cineCamera == null) return;

        if (!_initialized)
        {
            _lastPosition = player.position;
            _initialized = true;
            return;
        }

        // Soma a distância percorrida desde o início
        _distanceWalked += Vector3.Distance(player.position, _lastPosition);
        _lastPosition = player.position;

        // 0 = acabou de começar, 1 = já andou o suficiente pra ficar no zoom final
        float t = Mathf.Clamp01(_distanceWalked / walkDistanceToZoomOut);
        float targetSize = Mathf.Lerp(closeSize, farSize, t);

        // Suaviza a transição do tamanho atual até o alvo
        float currentSize = cineCamera.Lens.OrthographicSize;
        float newSize = Mathf.Lerp(currentSize, targetSize, Time.deltaTime * smoothSpeed);
        SetOrthoSize(newSize);
        ApplyVerticalAnchor(newSize);
    }

    private void SetOrthoSize(float size)
    {
        LensSettings lens = cineCamera.Lens;
        lens.OrthographicSize = size;
        cineCamera.Lens = lens;
    }

    /// <summary>
    /// Empurra o enquadramento pra cima conforme o zoom aumenta (via
    /// FollowOffset.y do Cinemachine), pra que a borda de BAIXO da câmera
    /// fique sempre no mesmo lugar que já era mostrado com closeSize.
    /// Resultado: a câmera só "abre" pra cima e pros lados, nunca pra baixo.
    /// </summary>
    private void ApplyVerticalAnchor(float currentSize)
    {
        if (!lockBottomEdge || cinemachineFollow == null) return;

        float extra = currentSize - closeSize; // quanto já cresceu além do tamanho inicial
        Vector3 offset = cinemachineFollow.FollowOffset;
        offset.y = _initialFollowOffsetY + extra + bottomEdgeMargin;
        cinemachineFollow.FollowOffset = offset;
    }

    /// <summary>
    /// Chame isso se quiser repetir o efeito (ex: no início de um novo
    /// capítulo), do mesmo jeito que o ChapterEntryPoint já chama
    /// movInv.Instance.Resync(...) para realinhar a câmera.
    /// </summary>
    public void ResetIntro()
    {
        _distanceWalked = 0f;
        _initialized = false;
        if (player != null) _lastPosition = player.position;
        SetOrthoSize(closeSize);
        ApplyVerticalAnchor(closeSize);
    }
}
