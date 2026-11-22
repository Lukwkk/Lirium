using UnityEngine;

/// <summary>
/// Coloque num Canvas (no mesmo objeto do Canvas Scaler) pra o DisplayRuntime NÃO mexer no
/// Canvas Scaler dele. Só use se um Canvas precisar mesmo de uma escala diferente.
/// Add Component > "Canvas Scaler Opt Out".
/// </summary>
[DisallowMultipleComponent]
[AddComponentMenu("SoulBorn/Canvas Scaler Opt Out")]
public class CanvasScalerOptOut : MonoBehaviour
{
}
