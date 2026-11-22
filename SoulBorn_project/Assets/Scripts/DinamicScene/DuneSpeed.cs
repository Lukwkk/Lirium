using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Parallax HORIZONTAL das camadas de fundo (dunas).
///
/// ANTES: esta classe empurrava as peças para a esquerda a cada Update
/// (velocidade × Time.deltaTime), sem olhar para câmera nem player. Por isso o
/// fundo deslizava mesmo com tudo parado, e o erro de emenda se acumulava a
/// cada reciclagem de peça.
///
/// AGORA:
/// - A posição de cada peça é RECALCULADA a cada frame a partir de valores-base
///   (grade fixa de peças + deslocamento da câmera × fator). Nada é acumulado:
///   câmera parada = fundo 100% parado, e voltar ao mesmo ponto devolve o mesmo
///   enquadramento.
/// - A referência é a posição X da CÂMERA, não a do player. O Cinemachine tem
///   damping e o Confiner2D trava a câmera nas bordas do mapa; seguindo a câmera,
///   o fundo sempre desacelera e para JUNTO com o chão. (Seguindo o player, o fundo
///   deslizaria enquanto a câmera está travada ou ainda assentando.)
/// - Roda em LateUpdate com ordem alta, depois do CinemachineBrain (ordem 0), então
///   lê a posição FINAL da câmera naquele frame (sem tremedeira de ordem de execução).
/// - Só mexe em X. Y e Z das peças não mudam: o zoom inicial do CameraIntroZoom altera
///   o tamanho e o Y da câmera e não desalinha o fundo.
/// - Loop infinito: as N peças são reposicionadas em múltiplos de (N × largura) para
///   ficarem sempre ao redor da câmera, qualquer que seja o fator.
/// - Na primeira execução iguala a escala X das peças e as encaixa em passo exato
///   (sem frestas nem sobreposição). Acontece só em Play: a cena salva não é alterada.
///
/// COMO USAR: este script fica no objeto da camada (ex.: Dune1) e as peças são FILHOS
/// dele, cada uma com SpriteRenderer em Draw Mode = Simple. Qualquer pivot funciona.
/// Defina o "Parallax Factor" de cada camada no Inspector: camadas mais LONGE = valor maior.
///
/// OBS.: o nome da classe (DuneLayerDrift) e do arquivo (DuneSpeed.cs) foram mantidos
/// de propósito. A cena referencia este script pelo GUID do arquivo; renomear exigiria
/// religar as camadas no Editor.
/// </summary>
[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public class DuneLayerDrift : MonoBehaviour
{
    [Header("Parallax")]
    [Tooltip("Quanto esta camada ACOMPANHA a câmera.\n" +
             "0 = fixa no mundo (anda na tela na mesma velocidade do chão).\n" +
             "1 = colada na câmera (parada na tela, como um céu infinito).\n" +
             "Camadas mais LONGE devem ter valor MAIOR.")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactor = 0.5f;

    [Header("Câmera")]
    [Tooltip("Câmera usada como referência. Vazio = Camera.main.")]
    [SerializeField] private Camera targetCamera;

    [Tooltip("Se a câmera andar mais que isto (em unidades) num ÚNICO frame, é tratado como " +
             "teleporte (entrada do capítulo, checkpoint): o fundo mantém o enquadramento " +
             "atual em vez de dar um salto.")]
    [SerializeField] private float cameraWarpThreshold = 8f;

    private Camera _cam;
    private Transform[] _pieces;      // peças, da esquerda para a direita
    private float[] _baseX;           // X mundial do CENTRO de cada peça na grade (sem parallax)
    private float[] _pivotToCenter;   // distância (mundo) do pivot da peça até o centro dela
    private float _period;            // largura de uma peça × número de peças
    private float _refCamX;           // X da câmera em que a camada aparece exatamente na grade
    private float _lastCamX;
    private float _appliedFactor;
    private bool _ready;

    private void LateUpdate()
    {
        Camera cam = targetCamera != null ? targetCamera : _cam;
        if (cam == null)
        {
            cam = Camera.main;
            _cam = cam;
        }
        if (cam == null) return;

        float camX = cam.transform.position.x;

        if (!_ready)
        {
            if (!BuildGrid())
            {
                enabled = false;
                return;
            }
            _ready = true;
            _refCamX = camX;   // o enquadramento inicial é o mesmo que foi montado na cena
        }
        else
        {
            // Câmera parada (e fator inalterado): nada a fazer, nenhuma peça é tocada.
            if (camX == _lastCamX && parallaxFactor == _appliedFactor) return;

            // Teleporte da câmera (ex.: ChapterEntryPoint reposiciona o player): em vez de
            // deslocar o fundo pelo salto inteiro, mantém o enquadramento em que ele estava.
            float delta = camX - _lastCamX;
            if (Mathf.Abs(delta) > cameraWarpThreshold)
                _refCamX += delta;
        }

        _lastCamX = camX;
        _appliedFactor = parallaxFactor;
        Apply(camX);
    }

    /// <summary>Calcula a posição de cada peça a partir dos valores-base (sem acumular nada).</summary>
    private void Apply(float camX)
    {
        float shift = parallaxFactor * (camX - _refCamX);

        for (int i = 0; i < _pieces.Length; i++)
        {
            float center = _baseX[i] + shift;

            // Traz a peça para a janela [camX - período/2, camX + período/2): as N peças
            // ficam sempre ao redor da câmera, formando uma faixa contínua e infinita.
            center -= _period * Mathf.Floor((center - camX) / _period + 0.5f);

            Vector3 p = _pieces[i].position;
            p.x = center - _pivotToCenter[i];
            _pieces[i].position = p;
        }
    }

    /// <summary>
    /// Lê as peças (filhos com SpriteRenderer), ordena da esquerda para a direita, iguala
    /// a largura de todas ao passo médio e monta uma grade regular centrada onde a camada
    /// estava na cena.
    /// </summary>
    private bool BuildGrid()
    {
        var renderers = new List<SpriteRenderer>();
        foreach (Transform child in transform)
        {
            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
                renderers.Add(sr);
        }

        int n = renderers.Count;
        if (n == 0)
        {
            Debug.LogWarning($"[DuneLayerDrift] '{name}' não tem peças filhas com SpriteRenderer/Sprite. Parallax desligado.", this);
            return false;
        }

        // Ordena pela posição ORIGINAL (centro visual), independente da ordem na hierarquia.
        SpriteRenderer[] sorted = renderers.ToArray();
        float[] centers = new float[n];
        for (int i = 0; i < n; i++)
            centers[i] = VisualCenterX(sorted[i]);
        System.Array.Sort(centers, sorted);

        // Passo = largura média das peças em unidades de mundo. É a largura real da arte,
        // então peças encostadas nesse passo emendam sem fresta.
        float pitch = 0f;
        for (int i = 0; i < n; i++)
            pitch += WorldWidth(sorted[i]);
        pitch /= n;

        if (pitch < 0.001f)
        {
            Debug.LogWarning($"[DuneLayerDrift] '{name}': largura das peças inválida ({pitch}). Parallax desligado.", this);
            return false;
        }

        // Iguala a escala X de todas as peças ao passo (as peças da cena variam ~0,5%).
        for (int i = 0; i < n; i++)
        {
            float w = WorldWidth(sorted[i]);
            if (w < 0.001f || Mathf.Abs(w - pitch) < 0.00001f) continue;

            Transform t = sorted[i].transform;
            Vector3 s = t.localScale;
            s.x *= pitch / w;
            t.localScale = s;
        }

        // Grade regular centrada no centro original da camada.
        float gridCenter = 0f;
        for (int i = 0; i < n; i++)
            gridCenter += centers[i];
        gridCenter /= n;

        _pieces = new Transform[n];
        _baseX = new float[n];
        _pivotToCenter = new float[n];
        _period = pitch * n;

        for (int i = 0; i < n; i++)
        {
            _pieces[i] = sorted[i].transform;
            _baseX[i] = gridCenter + (i - (n - 1) * 0.5f) * pitch;
            _pivotToCenter[i] = VisualCenterX(sorted[i]) - _pieces[i].position.x;
        }

        Debug.Log($"[DuneLayerDrift] '{name}': {n} peças, passo {pitch:F3} u, fator {parallaxFactor:F2}.", this);
        return true;
    }

    /// <summary>Largura da peça em unidades de mundo (retângulo inteiro do sprite × escala).</summary>
    private static float WorldWidth(SpriteRenderer sr)
    {
        Sprite s = sr.sprite;
        return Mathf.Abs(sr.transform.lossyScale.x) * s.rect.width / s.pixelsPerUnit;
    }

    /// <summary>X mundial do CENTRO do sprite. Não depende de onde está o pivot do PNG.</summary>
    private static float VisualCenterX(SpriteRenderer sr)
    {
        Sprite s = sr.sprite;
        float local = (s.rect.width * 0.5f - s.pivot.x) / s.pixelsPerUnit;   // pivot -> centro, em unidades locais
        if (sr.flipX) local = -local;
        return sr.transform.position.x + local * sr.transform.lossyScale.x;
    }
}
