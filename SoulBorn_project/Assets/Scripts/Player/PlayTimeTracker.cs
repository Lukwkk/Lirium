using UnityEngine;

/// <summary>
/// Soma o tempo de jogo no save ativo (GameSaveManager.CurrentSave.playTimeSeconds)
/// enquanto estiver em uma cena de gameplay. Não grava em disco sozinho — o
/// tempo só é persistido quando um dos 3 gatilhos de save (checkpoint,
/// interação, ponto manual) chamar SaveCurrent().
///
/// Coloque este script no mesmo GameManager persistente que tem o
/// GameSaveManager (ex: o objeto "GameManager"/"Entity" que já existe).
/// </summary>
public class PlayTimeTracker : MonoBehaviour
{
    public static PlayTimeTracker Instance { get; private set; }

    [Tooltip("Se marcado, para de contar tempo enquanto Time.timeScale == 0 (jogo pausado)")]
    [SerializeField] private bool pausarComTimeScaleZero = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (GameSaveManager.Instance == null || GameSaveManager.Instance.CurrentSave == null)
            return;

        if (pausarComTimeScaleZero && Time.timeScale <= 0f)
            return;

        GameSaveManager.Instance.AddPlayTime(Time.unscaledDeltaTime);
    }

    /// <summary>Formata segundos como "hh:mm:ss" (ou "mm:ss" se tiver menos de 1 hora),
    /// pra usar no SaveSlotUI e em qualquer HUD de tempo de jogo.</summary>
    public static string FormatTime(float totalSeconds)
    {
        int seconds = Mathf.FloorToInt(totalSeconds);
        int hours = seconds / 3600;
        int minutes = (seconds % 3600) / 60;
        int secs = seconds % 60;

        return hours > 0
            ? $"{hours:00}:{minutes:00}:{secs:00}"
            : $"{minutes:00}:{secs:00}";
    }
}
