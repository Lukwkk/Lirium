using UnityEngine;

/// <summary>
/// ZONA DE DICA: coloque num GameObject com um Collider2D marcado como Trigger,
/// posicionado no mapa. Quando o jogador (tag "Player") entra, a caixa de dica
/// mostra qual botão apertar. Usa a mesma forma de detectar o jogador que o
/// InteractableZone e o DialogueTriggerOnApproach (OnTriggerEnter2D + tag).
///
/// Esta classe só DESCREVE a dica (o que mostrar, por quanto tempo, quando
/// repetir). Quem desenha, conta o tempo e detecta a ação é o HintBoxController.
///
/// NÃO bloqueia nada: não pausa, não captura input, não mexe no Player.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class HintZone : MonoBehaviour
{
    /// <summary>Tag do GameObject do jogador (igual ao InteractableZone/DialogueTriggerOnApproach).</summary>
    public const string PlayerTag = "Player";

    /// <summary>Prefixo da flag gravada no save (GameSaveManager.DefinirFlag): "hint_" + Hint Id.</summary>
    public const string FlagPrefix = "hint_";

    [Header("Dica")]
    [Tooltip("Id ÚNICO desta dica (ex: \"move_basico\"). Zonas com o MESMO id compartilham o \"já cumpri\". Também é o nome da flag no save (\"hint_<id>\"). Se ficar vazio, a zona só lembra dentro da sessão e só dela mesma.")]
    [SerializeField] private string hintId = "";

    [Tooltip("Ação que o jogador precisa fazer pra dica sumir: Mover, Interagir, Abrir menu (ESC) ou Custom (qualquer ação do KeybindManager pelo nome).")]
    [SerializeField] private HintAction action = HintAction.Interact;

    [Tooltip("SÓ para Custom: nome exato da ação no KeybindManager (ex: \"Run\", \"Inventory\", \"SkipCutscene\"). Diferencia maiúsculas de minúsculas.")]
    [SerializeField] private string customActionName = "";

    [Tooltip("Botão do CONTROLE usado em Interagir e Custom. Padrão West = o mesmo do PlayerInteraction (X no Xbox / Quadrado no PS). Se esta zona explica uma interação com NPC (InteractableZone), use South. Em Custom sem botão de controle, deixe None. Ignorado em Mover (analógico) e Abrir menu (Start).")]
    [SerializeField] private HintPadButton gamepadButton = HintPadButton.West;

    [Tooltip("Opcional: chave do hints.json com o texto desta dica, no formato \"Aperte {key} para...\" ({key} vira o(s) keycap(s)). Vazio = usa o texto padrão da ação (hints.interact, hints.move, hints.open_menu; Custom usa hints.generic).")]
    [SerializeField] private string textKeyOverride = "";

    [Header("Tempo")]
    [Tooltip("Segundos que a dica fica na tela antes de sumir sozinha (recomendado 5 a 7). O relógio para com o menu aberto ou durante diálogo.")]
    [SerializeField, Min(1f)] private float visibleSeconds = 6f;

    [Tooltip("Espera antes de a caixa começar a aparecer depois que o jogador entra na zona (dá tempo de um diálogo de aproximação assumir primeiro).")]
    [SerializeField, Min(0f)] private float delayBeforeShow = 0.25f;

    [Tooltip("Tempo mínimo na tela antes de aceitar que a ação foi cumprida. Se o jogador já estava apertando o botão, a dica fica ao menos este tempo (evita piscar). A ação feita antes disso NÃO se perde: só espera esse tempo.")]
    [SerializeField, Min(0f)] private float minVisibleSeconds = 1f;

    [Header("Comportamento")]
    [Tooltip("Se marcado, a dica some (fade) quando o jogador sai da zona. Desmarque pra ela ficar até o tempo acabar ou a ação ser cumprida.")]
    [SerializeField] private bool hideOnExit = true;

    [Tooltip("Quando a dica pode voltar. UntilActionDone (padrão): volta a cada entrada até o jogador cumprir a ação uma vez. OnlyOnce: uma vez só. Always: sempre.")]
    [SerializeField] private HintRepeatMode repeatMode = HintRepeatMode.UntilActionDone;

    [Header("Save")]
    [Tooltip("Se marcado (e a zona tiver Hint Id), lembra que a dica já foi cumprida usando GameSaveManager.DefinirFlag(\"hint_<id>\"). A flag só vai pro disco no próximo save do jogo. Desmarcado = só lembra durante a sessão.")]
    [SerializeField] private bool rememberInSave = true;

    [Tooltip("Se marcado, grava o save em disco (em silêncio, sem aviso 'Salvando...') assim que a dica for cumprida. Padrão desligado: uma dica não vale escrever em disco no meio do jogo.")]
    [SerializeField] private bool saveToDiskOnComplete = false;

    // Contagem de colliders do jogador dentro da zona (o Player tem 2 BoxCollider2D,
    // então OnTriggerEnter2D dispara duas vezes; só notificamos na 1ª entrada / última saída).
    private int playerColliderCount;

    // Cache da validação do nome da ação Custom: 0 = ainda não checou, 1 = ok, 2 = inválida.
    private int customActionState;

    public string HintId => hintId;
    public HintAction Action => action;
    public string CustomActionName => customActionName;
    public HintPadButton GamepadButton => gamepadButton;
    public string TextKeyOverride => textKeyOverride;
    public float VisibleSeconds => visibleSeconds;
    public float DelayBeforeShow => delayBeforeShow;
    public float MinVisibleSeconds => Mathf.Min(minVisibleSeconds, visibleSeconds);
    public bool HideOnExit => hideOnExit;
    public HintRepeatMode RepeatMode => repeatMode;
    public bool RememberInSave => rememberInSave;
    public bool SaveToDiskOnComplete => saveToDiskOnComplete;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void Awake()
    {
        bool hasTrigger = false;
        foreach (var col in GetComponents<Collider2D>())
            if (col.isTrigger) hasTrigger = true;

        if (!hasTrigger)
            Debug.LogError($"[HintZone] '{name}' não tem nenhum Collider2D com 'Is Trigger' marcado — a dica nunca vai aparecer.", this);

        if (action == HintAction.Custom && string.IsNullOrEmpty(customActionName))
            Debug.LogError($"[HintZone] '{name}': Action = Custom, mas 'Custom Action Name' está vazio.", this);

    }

    private void Start()
    {
        // No Start (e não no Awake) pra não depender da ordem em que os Awake rodam.
        if (HintBoxController.Instance == null)
            Debug.LogError($"[HintZone] '{name}': não achei o HintBoxController na cena (o HintCanvas). Sem ele a dica não aparece.", this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(PlayerTag)) return;

        playerColliderCount++;
        if (playerColliderCount != 1) return;

        if (HintBoxController.Instance != null)
            HintBoxController.Instance.ZoneEntered(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(PlayerTag)) return;

        playerColliderCount = Mathf.Max(0, playerColliderCount - 1);
        if (playerColliderCount != 0) return;

        if (HintBoxController.Instance != null)
            HintBoxController.Instance.ZoneExited(this);
    }

    private void OnDisable()
    {
        // Zona desativada/destruída com o jogador dentro: o Exit nunca vai chegar.
        if (playerColliderCount > 0)
        {
            playerColliderCount = 0;
            if (HintBoxController.Instance != null)
                HintBoxController.Instance.ZoneExited(this);
        }
    }

    /// <summary>Para Custom: confere UMA vez se o nome existe no KeybindManager (evita spam de aviso a cada frame).</summary>
    public bool CustomActionIsValid()
    {
        if (action != HintAction.Custom) return true;
        if (customActionState != 0) return customActionState == 1;

        if (string.IsNullOrEmpty(customActionName))
        {
            customActionState = 2;
            return false;
        }

        if (KeybindManager.Instance == null) return true; // ainda não dá pra checar; tenta de novo depois

        bool valid = KeybindManager.Instance.GetKey(customActionName) != UnityEngine.InputSystem.Key.None;
        customActionState = valid ? 1 : 2;
        if (!valid)
            Debug.LogError($"[HintZone] '{name}': a ação Custom '{customActionName}' não existe no KeybindManager " +
                           "(ações válidas: Up, Down, Left, Right, Run, Interact, Inventory, SkipCutscene).", this);
        return valid;
    }

#if UNITY_EDITOR
    // Contorno amarelo no Scene view pra achar/dimensionar as zonas de dica.
    private void OnDrawGizmos()
    {
        var col = GetComponent<Collider2D>();
        if (col == null) return;

        Gizmos.color = new Color(0.95f, 0.78f, 0.2f, 0.9f);
        Bounds b = col.bounds;
        Gizmos.DrawWireCube(b.center, b.size);
    }
#endif
}
