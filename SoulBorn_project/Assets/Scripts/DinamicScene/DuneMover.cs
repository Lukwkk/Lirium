using UnityEngine;

// Efeito de parallax: a camada se move conforme o personagem/câmera anda,
// com velocidade proporcional ao "parallaxFactor".
//
// parallaxFactor = 0     -> não se move nunca (fica fixo, tipo o fundo do céu)
// parallaxFactor = 1     -> se move junto com o personagem/câmera na mesma velocidade
// parallaxFactor = 0.2   -> se move bem devagar (bom pra dunas de trás, mais distantes)
// parallaxFactor = 0.8   -> se move quase junto (bom pra dunas da frente, mais próximas)
//
// Coloque este script em cada camada de duna (Dune1, Dune2, Dune3...) e ajuste
// o parallaxFactor de cada uma: quanto mais longe (mais no fundo), menor o valor.

public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("Arraste o Transform do personagem ou da câmera aqui")]
    public Transform target;

    [Range(0f, 1f)]
    [Tooltip("Quão rápido essa camada se move em relação ao alvo. 0 = fixo, 1 = mesma velocidade do alvo.")]
    public float parallaxFactor = 0.5f;

    [Tooltip("Se marcado, só aplica parallax no eixo X (comum pra cenários horizontais tipo deserto)")]
    public bool onlyHorizontal = true;

    private Vector3 lastTargetPosition;

    void Start()
    {
        if (target == null)
        {
            // tenta pegar a câmera principal automaticamente se nada for arrastado
            if (Camera.main != null) target = Camera.main.transform;
        }

        if (target != null)
            lastTargetPosition = target.position;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 delta = target.position - lastTargetPosition;

        if (onlyHorizontal) delta.y = 0f;
        delta.z = 0f;

        transform.position += delta * parallaxFactor;

        lastTargetPosition = target.position;
    }
}