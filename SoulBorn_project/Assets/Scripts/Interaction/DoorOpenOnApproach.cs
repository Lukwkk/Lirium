using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PORTA QUE ABRE SOZINHA quando o player chega perto — e FICA ABERTA.
///
/// - Chegou perto (player entrou na área do trigger): toca a animação de abrir UMA vez.
/// - Depois de aberta nunca fecha e nunca repete (mesmo saindo e voltando da área).
/// - Enquanto fechada, o "Colisor Que Bloqueia" impede a passagem; quando a animação
///   termina ele é desligado e a personagem pode atravessar.
/// - O estado "aberta" vai pro save (flag "porta_aberta_<id>") e é restaurado ao
///   carregar: a porta já aparece no último quadro, sem tocar a animação.
///
/// Mesmo padrão dos outros gatilhos por proximidade do projeto (HintZone,
/// DialogueTriggerOnApproach, AutoSaveCheckpoint): este script fica no MESMO
/// GameObject do Collider2D marcado como Trigger e detecta o player por
/// OnTriggerEnter2D + tag "Player". Quem BLOQUEIA a passagem é OUTRO collider
/// (sólido, na porta) — nunca o trigger.
///
/// MONTAGEM (resumo — o passo a passo completo está nas instruções):
///   Porta (raiz)            SpriteRenderer + Animator + Collider2D SÓLIDO (bloqueio) [+ YSort]
///   └─ ProximityTrigger     Collider2D Trigger (maior, em volta) + ESTE script
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class DoorOpenOnApproach : MonoBehaviour
{
    /// <summary>Prefixo da flag gravada no save (GameSaveManager.DefinirFlag): "porta_aberta_" + Id da Porta.</summary>
    public const string FlagPrefix = "porta_aberta_";

    [Header("Identificação")]
    [Tooltip("Id ÚNICO desta porta em TODO o jogo (não só na cena), ex: \"abbys_porta_entrada\". Vira a flag \"porta_aberta_<id>\" no save. Cada porta (cada cópia do prefab) precisa de um id diferente, senão abrem juntas. Se ficar vazio, gero um automático (cena + caminho na Hierarchy) e aviso no Console, igual o WorldItem faz.")]
    [SerializeField] private string idDaPorta = "";

    [Header("Animação")]
    [Tooltip("Animator da porta (normalmente no objeto raiz da porta, o PAI deste trigger).")]
    [SerializeField] private Animator animator;

    [Tooltip("Nome EXATO do estado de abrir no Animator Controller (o estado do clip de abrir, com Loop Time desligado). É chamado direto por nome: sem Trigger e sem transições.")]
    [SerializeField] private string estadoAbrindo = "Abrindo";

    [Header("Bloqueio")]
    [Tooltip("Collider2D SÓLIDO (Is Trigger DESMARCADO) que impede a passagem enquanto a porta está fechada. Tem que ser OUTRO collider, não o trigger deste objeto. É desligado quando a animação de abrir termina. Deixe vazio se a porta não deve bloquear.")]
    [SerializeField] private Collider2D colisorQueBloqueia;

    [Header("Detecção do player")]
    [Tooltip("Tag do GameObject do jogador (igual ao HintZone/DialogueTriggerOnApproach/InteractableZone). Qualquer outro objeto que entrar na área é ignorado.")]
    [SerializeField] private string tagDoPlayer = "Player";

    [Tooltip("MARCADO (recomendado): só os PÉS do Player acionam a porta, ou seja, o collider SÓLIDO dele. O Player tem também um trigger alto no corpo (~4,4 u) que encostaria na área bem antes de a personagem chegar, e a área do Gizmo deixaria de bater com o que acontece no jogo. Desmarcado: qualquer collider do Player aciona (como o HintZone).")]
    [SerializeField] private bool somentePesDoPlayer = true;

    [Header("Save")]
    [Tooltip("Só decide se aparece o aviso \"Salvando...\" quando a porta abre. O save em disco acontece SEMPRE (em silêncio se desmarcado) — senão a porta voltaria a fechar se o jogador recarregasse o save antes do próximo autosave. Deixe desmarcado: abrir uma porta não merece aviso.")]
    [SerializeField] private bool salvarAoInteragir = false;

    // Registro das portas vivas (só pra avisar de id repetido, que faria duas portas abrirem juntas).
    private static readonly Dictionary<string, DoorOpenOnApproach> registro = new Dictionary<string, DoorOpenOnApproach>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimparRegistro()
    {
        registro.Clear();
    }

    // "Já aberta": uma vez true, NUNCA volta a false. É esta guarda que impede a animação
    // de repetir (entrar/sair/voltar da área, ou os 2 colliders do Player disparando 2 vezes).
    private bool aberta;

    // Quantos colliders do Player estão dentro da área (o Player tem 2 BoxCollider2D, então o
    // Enter dispara duas vezes; contar evita achar que ele saiu quando só um dos dois saiu).
    // Com "Somente Pes Do Player" marcado só o collider sólido (pés) conta.
    private int collidersDoPlayerDentro;

    private string idEfetivo;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;

        animator = GetComponentInParent<Animator>();

        // Sugere como "bloqueio" o primeiro collider sólido encontrado na porta (pai/avós).
        foreach (var c in GetComponentsInParent<Collider2D>())
        {
            if (!c.isTrigger)
            {
                colisorQueBloqueia = c;
                break;
            }
        }
    }

    private void Awake()
    {
        idEfetivo = string.IsNullOrEmpty(idDaPorta) ? null : idDaPorta.Trim();

        // Igual ao WorldItem: id vazio = flag que nunca é gravada. Gera um estável sozinho e avisa.
        if (string.IsNullOrEmpty(idEfetivo))
        {
            idEfetivo = GerarIdAutomatico();
            Debug.LogWarning($"[DoorOpenOnApproach] '{name}' está sem \"Id Da Porta\" preenchido. Gerei '{idEfetivo}' automaticamente " +
                             "(muda se o objeto for renomeado/movido na Hierarchy). Preencha um id fixo e único no Inspector.", this);
        }

        if (registro.TryGetValue(idEfetivo, out var outra) && outra != null && outra != this)
        {
            Debug.LogError($"[DoorOpenOnApproach] Id '{idEfetivo}' repetido em '{name}' e '{outra.name}'. As duas portas vão abrir juntas e compartilhar o save. Dê um id diferente para cada porta.", this);
        }
        else
        {
            registro[idEfetivo] = this;
        }
    }

    private void Start()
    {
        // No Start (e não no Awake) pra o Animator já estar inicializado e pra não depender
        // da ordem dos Awake. Restaura ANTES do primeiro quadro desenhado: não pisca "fechada".
        ValidarConfiguracao();

        if (aberta) return;

        if (GameSaveManager.Instance != null && GameSaveManager.Instance.TemFlag(FlagPrefix + idEfetivo))
        {
            aberta = true;
            AplicarEstadoAberto();
        }
    }

    private void OnEnable()
    {
        // Se a porta (ou um pai dela) foi desativada e reativada, o Animator reinicia no estado
        // padrão ("Fechada"). Reaplica o estado aberto pra ela não "fechar" sozinha.
        if (aberta)
            AplicarEstadoAberto();
    }

    private void OnDisable()
    {
        // Com o objeto desativado o Exit não chega; zera pra não ficar contagem fantasma.
        collidersDoPlayerDentro = 0;
    }

    private void OnDestroy()
    {
        if (idEfetivo != null && registro.TryGetValue(idEfetivo, out var atual) && atual == this)
            registro.Remove(idEfetivo);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(tagDoPlayer)) return;
        if (somentePesDoPlayer && other.isTrigger) return; // ignora o trigger do corpo do Player

        collidersDoPlayerDentro++;
        TentarAbrir();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(tagDoPlayer)) return;
        if (somentePesDoPlayer && other.isTrigger) return; // mesmo filtro do Enter

        collidersDoPlayerDentro = Mathf.Max(0, collidersDoPlayerDentro - 1);
        // Sair da área NÃO fecha a porta. Nada a fazer aqui além da contagem.
    }

    private void Update()
    {
        // Só tem trabalho se o player está dentro e a porta ainda está fechada. Cobre o caso
        // "player entrou com o jogo travado (diálogo/menu/introdução)": a porta espera e abre
        // assim que o controle volta, se ele ainda estiver na área.
        if (aberta || collidersDoPlayerDentro <= 0) return;

        TentarAbrir();
    }

    private void TentarAbrir()
    {
        if (aberta) return;
        if (collidersDoPlayerDentro <= 0) return;
        if (GameplayTravado()) return;

        Abrir();
    }

    // Mesmas travas que os outros scripts de gameplay usam (PlayerMovement, InteractableZone...).
    private static bool GameplayTravado()
    {
        if (ChapterEntryPoint.IsPlayingIntro) return true;

        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return true;

        if (MenuFadeController.Instance != null && MenuFadeController.Instance.IsOpen) return true;

        return false;
    }

    private void Abrir()
    {
        // PRIMEIRA linha: a partir daqui nada pode repetir a abertura.
        aberta = true;

        RegistrarNoSave();
        IniciarAnimacaoDeAbrir();
    }

    private void RegistrarNoSave()
    {
        if (GameSaveManager.Instance == null) return;

        // Marca a flag (em memória) e grava em disco AGORA — mesmo padrão do WorldItem e do
        // DialogueTriggerOnApproach. Sem gravar, DefinirFlag só vai pro disco no próximo save,
        // e recarregar o save antes disso fecharia a porta e tocaria a animação de novo.
        // "salvarAoInteragir" só decide se mostra o aviso "Salvando...".
        GameSaveManager.Instance.DefinirFlag(FlagPrefix + idEfetivo);
        GameSaveManager.Instance.SaveCurrent(avisar: salvarAoInteragir);
    }

    private void IniciarAnimacaoDeAbrir()
    {
        if (!AnimatorPronto())
        {
            // Sem Animator utilizável a porta abre "seca": só libera a passagem.
            LiberarPassagem();
            return;
        }

        animator.Play(estadoAbrindo, 0, 0f);
        animator.Update(0f); // aplica o estado já neste frame
        AvisarSeClipEstiverEmLoop();

        StartCoroutine(AguardarFimDaAbertura());
    }

    private IEnumerator AguardarFimDaAbertura()
    {
        var info = animator.GetCurrentAnimatorStateInfo(0);

        if (!info.IsName(estadoAbrindo))
        {
            Debug.LogError($"[DoorOpenOnApproach] '{name}': o Animator não entrou no estado '{estadoAbrindo}'. Confira o nome do estado no Animator Controller. Liberando a passagem mesmo assim.", this);
            LiberarPassagem();
            yield break;
        }

        // Espera a animação chegar ao fim (ou o Animator sair deste estado por outro motivo).
        while (true)
        {
            info = animator.GetCurrentAnimatorStateInfo(0);

            if (!info.IsName(estadoAbrindo) || info.normalizedTime >= 1f)
                break;

            yield return null;
        }

        LiberarPassagem();
    }

    // Restauração: porta já aberta (save carregado, ou objeto reativado) -> vai direto pro
    // ÚLTIMO quadro, sem tocar a animação, e libera a passagem.
    private void AplicarEstadoAberto()
    {
        LiberarPassagem();

        if (AnimatorPronto())
            PularParaUltimoQuadro();
        else if (isActiveAndEnabled)
            StartCoroutine(AplicarEstadoAbertoNoProximoFrame());
    }

    private IEnumerator AplicarEstadoAbertoNoProximoFrame()
    {
        // O Animator ainda não terminou de ativar neste frame (ordem de OnEnable): tenta no seguinte.
        yield return null;

        if (aberta && AnimatorPronto())
            PularParaUltimoQuadro();
    }

    private void PularParaUltimoQuadro()
    {
        animator.Play(estadoAbrindo, 0, 1f); // normalizedTime 1 = último quadro (Loop Time desligado segura nele)
        animator.Update(0f);
    }

    private bool AnimatorPronto()
    {
        return animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null;
    }

    private void LiberarPassagem()
    {
        if (colisorQueBloqueia != null)
            colisorQueBloqueia.enabled = false;
    }

    private void AvisarSeClipEstiverEmLoop()
    {
        var clips = animator.GetCurrentAnimatorClipInfo(0);

        for (int i = 0; i < clips.Length; i++)
        {
            if (clips[i].clip != null && clips[i].clip.isLooping)
            {
                Debug.LogWarning($"[DoorOpenOnApproach] '{name}': o clip '{clips[i].clip.name}' está com Loop Time LIGADO — a porta ia ficar abrindo em loop. Desmarque \"Loop Time\" no clip.", this);
                return;
            }
        }
    }

    private void ValidarConfiguracao()
    {
        bool temTrigger = false;
        bool bloqueioEhEsteCollider = false;

        foreach (var col in GetComponents<Collider2D>())
        {
            if (col.isTrigger) temTrigger = true;
            if (col == colisorQueBloqueia) bloqueioEhEsteCollider = true;
        }

        if (!temTrigger)
            Debug.LogError($"[DoorOpenOnApproach] '{name}' não tem nenhum Collider2D com 'Is Trigger' marcado — a porta nunca vai abrir.", this);

        if (colisorQueBloqueia != null)
        {
            if (bloqueioEhEsteCollider)
                Debug.LogError($"[DoorOpenOnApproach] '{name}': o 'Colisor Que Bloqueia' é o MESMO collider do trigger de proximidade. Use um collider sólido separado na porta.", this);
            else if (colisorQueBloqueia.isTrigger)
                Debug.LogError($"[DoorOpenOnApproach] '{name}': o 'Colisor Que Bloqueia' está com 'Is Trigger' marcado — ele não bloqueia nada. Desmarque.", this);
        }

        if (animator == null)
        {
            Debug.LogError($"[DoorOpenOnApproach] '{name}': 'Animator' não foi ligado — a porta vai abrir sem animação.", this);
        }
        else if (animator.runtimeAnimatorController == null)
        {
            Debug.LogError($"[DoorOpenOnApproach] '{name}': o Animator '{animator.name}' está sem Controller.", this);
        }
        else if (!animator.HasState(0, Animator.StringToHash(estadoAbrindo)))
        {
            Debug.LogError($"[DoorOpenOnApproach] '{name}': não achei o estado '{estadoAbrindo}' no Animator Controller de '{animator.name}'.", this);
        }
    }

    // Mesmo esquema do WorldItem: cena + caminho na Hierarchy.
    private string GerarIdAutomatico()
    {
        string cena = gameObject.scene.IsValid() ? gameObject.scene.name : "cena_desconhecida";

        string caminho = gameObject.name;
        Transform pai = transform.parent;
        while (pai != null)
        {
            caminho = pai.name + "/" + caminho;
            pai = pai.parent;
        }

        return $"{cena}/{caminho}";
    }

#if UNITY_EDITOR
    // GIZMO: mostra a área de proximidade na Scene view pra ajustar o alcance visualmente.
    // Ciano = ainda fecha/vai abrir; cinza = já aberta (só em Play). Edite o Collider2D deste
    // objeto (Size/Offset/Radius) e veja a área mudar.
    private void OnDrawGizmos()
    {
        var col = GetComponent<Collider2D>();
        if (col == null) return;

        bool jaAberta = Application.isPlaying && aberta;
        Color cor = jaAberta ? new Color(0.6f, 0.6f, 0.6f) : new Color(0f, 0.9f, 1f);
        Color preenchimento = new Color(cor.r, cor.g, cor.b, 0.15f);

        Matrix4x4 anterior = Gizmos.matrix;

        var box = col as BoxCollider2D;
        var circulo = col as CircleCollider2D;

        if (box != null)
        {
            Gizmos.matrix = transform.localToWorldMatrix; // respeita posição, rotação e escala
            Gizmos.color = preenchimento;
            Gizmos.DrawCube(box.offset, new Vector3(box.size.x, box.size.y, 0.01f));
            Gizmos.color = cor;
            Gizmos.DrawWireCube(box.offset, new Vector3(box.size.x, box.size.y, 0.01f));
        }
        else if (circulo != null)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = cor;
            Gizmos.DrawWireSphere(circulo.offset, circulo.radius);
        }
        else
        {
            // Outras formas (Capsule/Polygon): mostra a caixa que envolve o collider.
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.color = cor;
            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);
        }

        Gizmos.matrix = anterior;
    }
#endif
}
