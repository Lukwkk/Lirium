using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// Efeito de câmera para o início da gameplay:
/// - Começa com a câmera MAIS PERTO (orthographic size menor).
/// - Conforme o jogador anda, a câmera vai afastando suavemente
///   até chegar no tamanho normal (farSize).
/// - A borda de BAIXO da câmera é travada no limite REAL do polígono do
///   Confiner2D (não numa suposição baseada em closeSize), então o zoom
///   nunca revela área abaixo do mapa. Se não houver altura suficiente
///   entre essa borda e o topo do polígono pra caber o farSize inteiro,
///   o zoom para no tamanho máximo que ainda cabe (em vez de vazar).
///
/// COMO USAR: igual antes — este script vai no MESMO GameObject que tem
/// o CinemachineCamera, o CinemachineFollow e (se existir) o Confiner2D.
/// </summary>
[RequireComponent(typeof(CinemachineCamera))]
public class CameraIntroZoom : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("O CinemachineCamera que está sendo usado na cena (objeto 'CM').")]
    public CinemachineCamera cineCamera;

    [Tooltip("Transform do Player (objeto com a tag 'Player'). Usado só pra medir quanto ele andou. Se deixar vazio, o script procura sozinho.")]
    public Transform player;

    [Tooltip("O CinemachineFollow que está no MESMO objeto 'CM'. Usado pra travar a borda de baixo da câmera.")]
    public CinemachineFollow cinemachineFollow;

    [Tooltip("O CinemachineConfiner2D que está no MESMO objeto 'CM' (opcional). Se configurado, o limite de baixo real do mapa vem da forma dele, em vez de uma suposição baseada em closeSize.")]
    public CinemachineConfiner2D confiner;

    [Header("Zoom (Orthographic Size)")]
    [Tooltip("Tamanho da câmera no início — quanto MENOR, mais perto.")]
    public float closeSize = 4f;

    [Tooltip("Tamanho final da câmera desejado — normalmente o valor que já estava configurado no CinemachineCamera. Pode ser reduzido automaticamente em runtime se o mapa não tiver altura suficiente (veja lockBottomEdge).")]
    public float farSize = 10f;

    [Tooltip("Quantas unidades o jogador precisa andar (no total) até a câmera chegar no tamanho final.")]
    public float walkDistanceToZoomOut = 10f;

    [Header("Enquadramento vertical")]
    [Tooltip("Se marcado, a câmera só 'abre' pra cima e pros lados — a borda de BAIXO fica travada e nunca revela área abaixo do mapa.")]
    public bool lockBottomEdge = true;

    [Tooltip("Ajuste fino (em unidades do mundo). Empurra o enquadramento pra cima o tempo todo, além da trava.")]
    public float bottomEdgeMargin = 0f;

    [Header("Proporção da tela")]
    [Tooltip("Se marcado, o zoom máximo também respeita a LARGURA do mapa (Confiner2D) na proporção atual da tela. Evita mostrar área fora do mapa em telas muito largas ou em mapas estreitos. No mapa atual (bem largo) não muda nada.")]
    public bool fitMapWidth = true;

    [Header("Suavização")]
    [Tooltip("Quão rápido a câmera acompanha o zoom alvo. Maior = mais rápido.")]
    public float smoothSpeed = 2f;

    private float _initialFollowOffsetY;

    private Vector3 _lastPosition;
    private float _distanceWalked;
    private bool _initialized;

    // Limite real do mapa, lido do Confiner2D (se disponível).
    private Collider2D _boundingShape;
    private float _lockedBottomY;
    private bool _hasRealBounds;

    void Start()
    {
        if (cineCamera == null)
            cineCamera = GetComponent<CinemachineCamera>();

        if (cinemachineFollow == null)
            cinemachineFollow = GetComponent<CinemachineFollow>();

        if (confiner == null)
            confiner = GetComponent<CinemachineConfiner2D>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        _initialFollowOffsetY = cinemachineFollow != null ? cinemachineFollow.FollowOffset.y : 0f;

        // Lê o limite real do mapa a partir da forma que o Confiner2D já usa,
        // em vez de assumir que "player_Y - closeSize" é a borda certa.
        if (confiner != null && confiner.BoundingShape2D != null)
        {
            _boundingShape = confiner.BoundingShape2D;
            _lockedBottomY = _boundingShape.bounds.min.y;
            _hasRealBounds = true;
        }
        else
        {
            _hasRealBounds = false;
            Debug.LogWarning("[CameraIntroZoom] Confiner2D ou BoundingShape2D não encontrado — usando o cálculo antigo (menos preciso) pra travar a borda de baixo.");
        }

        bool ehPrimeiraEntrada = ChapterEntryPoint.EstaEhAPrimeiraEntradaNoCapitulo;

        if (!ehPrimeiraEntrada)
        {
            float sizeFinal = GetMaxSafeSize(farSize);
            SetOrthoSize(sizeFinal);
            ApplyVerticalAnchor(sizeFinal);
            _distanceWalked = walkDistanceToZoomOut;
            _initialized = true;
            if (player != null) _lastPosition = player.position;
            return;
        }

        SetOrthoSize(closeSize);
        ApplyVerticalAnchor(closeSize);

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

        _distanceWalked += Vector3.Distance(player.position, _lastPosition);
        _lastPosition = player.position;

        float t = Mathf.Clamp01(_distanceWalked / walkDistanceToZoomOut);
        float targetSize = Mathf.Lerp(closeSize, GetMaxSafeSize(farSize), t);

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
    /// Quanto o tamanho da câmera pode crescer, no máximo, sem que o topo
    /// da câmera (borda travada de baixo + 2×size) passe do topo do
    /// polígono do Confiner2D. Se não houver limite real configurado,
    /// devolve o valor pedido sem alterar (comportamento antigo).
    /// </summary>
    private float GetMaxSafeSize(float desiredSize)
    {
        if (!_hasRealBounds) return desiredSize;

        float availableHeight = _boundingShape.bounds.max.y - _lockedBottomY;
        float maxSize = availableHeight / 2f;

        // Largura visível = 2 × size × aspecto. Se o mapa for mais estreito que isso, limita o size.
        if (fitMapWidth)
        {
            float aspect = GetCurrentAspect();
            if (aspect > 0.01f)
            {
                float availableWidth = _boundingShape.bounds.size.x;
                maxSize = Mathf.Min(maxSize, availableWidth / (2f * aspect));
            }
        }

        return Mathf.Min(desiredSize, maxSize);
    }

    /// <summary>
    /// Proporção REAL da área onde o jogo é desenhado (já considera as barras do letterbox,
    /// porque vem da própria câmera). Se não achar câmera, usa a tela.
    /// </summary>
    private float GetCurrentAspect()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.aspect > 0.01f) return cam.aspect;

        return Screen.height > 0 ? (float)Screen.width / Screen.height : 16f / 9f;
    }

    /// <summary>
    /// Empurra o enquadramento pra cima conforme o zoom aumenta, pra que a
    /// borda de BAIXO da câmera fique sempre travada. Se houver um
    /// Confiner2D configurado, trava exatamente na borda de baixo REAL do
    /// mapa (_lockedBottomY); senão, cai de volta pro cálculo antigo
    /// (baseado em quanto já cresceu desde closeSize).
    /// </summary>
    private void ApplyVerticalAnchor(float currentSize)
    {
        if (!lockBottomEdge || cinemachineFollow == null) return;

        Vector3 offset = cinemachineFollow.FollowOffset;

        if (_hasRealBounds)
        {
            Transform trackingTarget = cineCamera.Follow != null ? cineCamera.Follow : player;
            if (trackingTarget == null) return;

            offset.y = (_lockedBottomY - trackingTarget.position.y) + currentSize + bottomEdgeMargin;
        }
        else
        {
            float extra = currentSize - closeSize;
            offset.y = _initialFollowOffsetY + extra + bottomEdgeMargin;
        }

        cinemachineFollow.FollowOffset = offset;
    }

    public void ResetIntro()
    {
        _distanceWalked = 0f;
        _initialized = false;
        if (player != null) _lastPosition = player.position;
        SetOrthoSize(closeSize);
        ApplyVerticalAnchor(closeSize);
    }
}