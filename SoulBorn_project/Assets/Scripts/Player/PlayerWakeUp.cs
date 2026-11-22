using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Introdução DENTRO da gameplay, logo depois da cutscene em vídeo.
///
/// Na primeira entrada de um save novo a personagem aparece CAÍDA no chão (pose
/// parada) e só levanta quando o jogador aperta uma tecla de movimento. Enquanto ela
/// está caída ou levantando o controle fica travado; quando a animação de levantar
/// termina o controle é liberado e o jogo segue normal (se a tecla ainda estiver
/// apertada nesse momento, ela já sai andando).
///
/// QUEM DECIDE QUANDO ISSO ACONTECE: o ChapterEntryPoint, com a mesma regra de "save
/// novo" que já existia (GameSaveManager.SaveAtualEhNovo, a mesma que alimenta
/// EstaEhAPrimeiraEntradaNoCapitulo). Este componente só EXECUTA: não olha o save e não
/// tem flag própria. Em save existente, ou em qualquer entrada seguinte do mesmo save,
/// IniciarCaida() nunca é chamado e este script fica inerte.
///
/// O TRAVAMENTO usa o mecanismo que já existia: ChapterEntryPoint.IsPlayingIntro fica
/// verdadeiro enquanto EstaAtivo for verdadeiro aqui (caída ou levantando).
/// PlayerMovement, PlayerAnimation, HintBoxController, InteractableZone e
/// PlayerInteraction já checam essa flag — nenhum deles precisa saber deste script.
/// O InvisiblePlayer (movInv) não lê input: só copia o X do Player, então fica parado
/// junto com ele (e a CameraIntroZoom só mede distância andada, então também não começa).
///
/// COMO SABE QUE A ANIMAÇÃO ACABOU: pergunta pro Animator (o estado "Levantando"
/// chegou no fim, ou o Animator já saiu dele). Não há tempo fixo: se o clip mudar de
/// duração, o travamento acompanha sozinho. Existe uma rede de segurança de tempo, mas
/// só pra jamais prender o jogador — ela não define a duração da animação.
///
/// MONTAGEM NO EDITOR (passo a passo na conversa): estados "Caido" e "Levantando" no
/// Animator do Player, uma transição Levantando -> Player (Has Exit Time = 1, duração 0)
/// e este componente no GameObject "Player".
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public class PlayerWakeUp : MonoBehaviour
{
    public static PlayerWakeUp Instance { get; private set; }

    [Header("Estados do Animator (nomes EXATOS, na Base Layer do controller do Player)")]
    [Tooltip("Pose da personagem caída, parada (1 frame).")]
    [SerializeField] private string estadoCaido = "Caido";

    [Tooltip("Animação de levantar (toca uma vez, sem loop).")]
    [SerializeField] private string estadoLevantando = "Levantando";

    [Tooltip("Estado normal em pé. No controller atual (Idle.controller) o estado padrão se chama \"Player\".")]
    [SerializeField] private string estadoIdle = "Player";

    [Header("Entrada")]
    [Tooltip("Controle: o analógico esquerdo precisa passar disso pra contar como \"quer andar\" (evita drift do stick).")]
    [SerializeField, Range(0.1f, 0.9f)] private float deadzoneAnalogico = 0.3f;

    [Header("Segurança (rede de proteção: o jogador nunca fica preso)")]
    [Tooltip("Depois de mandar levantar, quanto tempo esperar o Animator realmente entrar no estado antes de desistir e liberar o controle.")]
    [SerializeField, Min(0.2f)] private float tempoMaxParaEntrar = 1f;

    [Tooltip("Piso do tempo máximo do levantar. O limite real é o MAIOR entre este valor e 1,5x a duração do estado. Não é a duração da animação, só um teto de emergência.")]
    [SerializeField, Min(1f)] private float tempoMaxLevantando = 15f;

    private enum Fase { Inativo, Caido, Levantando }

    private Fase fase = Fase.Inativo;

    private Animator anim;
    private SpriteRenderer sr;

    private int hashCaido;
    private int hashLevantando;
    private int hashIdle;

    private bool entrouNoLevantando;
    private float tempoNaFase;
    private float limiteLevantando;
    private float ultimoTempoNormalizado;

    private static readonly int ParamCorrendo = Animator.StringToHash("isRunning");

    /// <summary>Verdadeiro enquanto a personagem está CAÍDA ou LEVANTANDO (controle travado).
    /// Se este componente for desativado, solta o controle na hora (não prende o jogador).</summary>
    public bool EstaAtivo => isActiveAndEnabled && fase != Fase.Inativo;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[PlayerWakeUp] Já existe uma instância — removendo este componente duplicado.");
            Destroy(this); // só o componente: o GameObject pode ter outros scripts importantes
            return;
        }
        Instance = this;

        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        hashCaido = Animator.StringToHash(estadoCaido);
        hashLevantando = Animator.StringToHash(estadoLevantando);
        hashIdle = Animator.StringToHash(estadoIdle);
    }

    private void OnDestroy()
    {
        // Trocar de cena (ex: sair pro menu no meio do levantar) nunca deixa estado velho:
        // a próxima cena de gameplay cria um PlayerWakeUp novo, já Inativo.
        if (Instance == this) Instance = null;
    }

    /// <summary>
    /// Chamado pelo ChapterEntryPoint SÓ na primeira entrada de um save novo: deita a
    /// personagem e segura o controle até ela levantar. Se o Animator não tiver os
    /// estados, loga o motivo e NÃO trava nada (o jogo segue com ela em pé).
    /// </summary>
    public void IniciarCaida()
    {
        if (fase != Fase.Inativo) return;
        if (!AnimatorEstaPronto()) return;

        // A pose caída foi desenhada virada pra direita.
        if (sr != null) sr.flipX = false;

        anim.SetBool(ParamCorrendo, false);
        anim.Play(hashCaido, 0, 0f);
        anim.Update(0f); // aplica a pose agora, no mesmo frame, sem esperar o próximo

        fase = Fase.Caido;
    }

    private void Update()
    {
        if (fase == Fase.Caido) AtualizarCaido();
        else if (fase == Fase.Levantando) AtualizarLevantando();
    }

    // ------------------------------------------------------------------ CAÍDA

    private void AtualizarCaido()
    {
        if (!JogoAceitaInput()) return;
        if (!JogadorQuerAndar()) return;

        // Primeira tecla de movimento: toca o levantar. O controle continua travado
        // (EstaAtivo segue verdadeiro) até o Animator terminar.
        fase = Fase.Levantando;
        entrouNoLevantando = false;
        tempoNaFase = 0f;
        ultimoTempoNormalizado = 0f;
        limiteLevantando = tempoMaxLevantando;

        anim.Play(hashLevantando, 0, 0f);
        anim.Update(0f);
    }

    // ------------------------------------------------------------- LEVANTANDO

    private void AtualizarLevantando()
    {
        // Tempo ESCALADO de propósito: com o menu aberto (Time.timeScale = 0) o Animator
        // também congela, então a rede de segurança congela junto em vez de estourar.
        tempoNaFase += Time.deltaTime;

        AnimatorStateInfo estado = anim.GetCurrentAnimatorStateInfo(0);
        bool noLevantando = estado.shortNameHash == hashLevantando;

        if (noLevantando)
        {
            if (!entrouNoLevantando)
            {
                entrouNoLevantando = true;
                tempoNaFase = 0f;
                limiteLevantando = Mathf.Max(tempoMaxLevantando, estado.length * 1.5f);
            }

            ultimoTempoNormalizado = estado.normalizedTime;

            // Chegou no último frame do clip: terminou.
            if (estado.normalizedTime >= 1f)
            {
                Terminar();
                return;
            }
        }
        else if (entrouNoLevantando)
        {
            // O Animator já saiu do estado sozinho (transição de saída com Has Exit Time): terminou.
            if (ultimoTempoNormalizado < 0.8f)
                Debug.LogWarning("[PlayerWakeUp] O Animator saiu do estado '" + estadoLevantando + "' antes do fim do clip. " +
                                 "Na transição Levantando -> Player deixe Exit Time = 1 e Transition Duration = 0.", this);
            Terminar();
            return;
        }
        else if (tempoNaFase >= tempoMaxParaEntrar)
        {
            Debug.LogError("[PlayerWakeUp] O Animator não entrou no estado '" + estadoLevantando + "' — liberando o controle. " +
                           "Confira se o nome do estado bate exatamente com o do Animator.", this);
            Terminar();
            return;
        }

        if (entrouNoLevantando && tempoNaFase >= limiteLevantando)
        {
            Debug.LogWarning("[PlayerWakeUp] O levantar passou do tempo de segurança (" + limiteLevantando.ToString("0.0") +
                             "s) — liberando o controle.", this);
            Terminar();
        }
    }

    /// <summary>Fim do levantar: devolve o Animator ao estado normal e solta o controle.</summary>
    private void Terminar()
    {
        // Rede de segurança: se o Animator ainda estiver parado no estado "Levantando" (ex: faltou a
        // transição de saída), manda pro idle — senão ela andaria presa na pose final do levantar.
        AnimatorStateInfo estado = anim.GetCurrentAnimatorStateInfo(0);
        if (estado.shortNameHash == hashLevantando && !anim.IsInTransition(0))
        {
            if (anim.HasState(0, hashIdle))
                anim.Play(hashIdle, 0, 0f);
            else
                Debug.LogWarning("[PlayerWakeUp] O estado '" + estadoIdle + "' não existe no Animator — crie a transição " +
                                 "Levantando -> Player (Has Exit Time = 1) pra personagem voltar ao idle.", this);
        }

        // A partir daqui ChapterEntryPoint.IsPlayingIntro volta a ser falso e o jogo segue normal.
        fase = Fase.Inativo;
    }

    // ------------------------------------------------------------------ ENTRADA

    /// <summary>Mesmas travas que o PlayerMovement usa (diálogo, menu, tecla do inventário) e mais duas
    /// específicas daqui: jogo pausado e tela de carregamento ainda cobrindo a cena (senão o levantar
    /// tocaria escondido atrás do fade, e o jogador nunca veria a personagem caída).</summary>
    private bool JogoAceitaInput()
    {
        if (Time.timeScale <= 0f) return false;

        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return false;
        if (MenuFadeController.Instance != null && MenuFadeController.Instance.IsOpen) return false;
        if (FadeScene.Instance != null && FadeScene.Instance.EstaCarregando) return false;
        if (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Inventory")) return false;

        return true;
    }

    /// <summary>"Quer andar" = as MESMAS entradas que o PlayerMovement lê pra mover: teclas Up/Down/Left/Right
    /// do KeybindManager e o analógico esquerdo. Tecla já segurada conta (como no movimento).</summary>
    private bool JogadorQuerAndar()
    {
        KeybindManager km = KeybindManager.Instance;
        if (km != null && Keyboard.current != null &&
            (km.IsPressed("Up") || km.IsPressed("Down") || km.IsPressed("Left") || km.IsPressed("Right")))
            return true;

        Gamepad pad = Gamepad.current;
        if (pad != null && pad.leftStick.ReadValue().magnitude > deadzoneAnalogico)
            return true;

        return false;
    }

    // ---------------------------------------------------------------- VALIDAÇÃO

    private bool AnimatorEstaPronto()
    {
        if (anim == null || anim.runtimeAnimatorController == null)
        {
            Debug.LogError("[PlayerWakeUp] O Player não tem Animator com Controller — pulando a caída e o levantar.", this);
            return false;
        }

        bool temCaido = anim.HasState(0, hashCaido);
        bool temLevantando = anim.HasState(0, hashLevantando);
        if (temCaido && temLevantando) return true;

        string faltando = (!temCaido ? "'" + estadoCaido + "' " : "") + (!temLevantando ? "'" + estadoLevantando + "'" : "");
        Debug.LogError("[PlayerWakeUp] O controller '" + anim.runtimeAnimatorController.name + "' não tem o(s) estado(s) " + faltando.Trim() +
                       " na Base Layer. Crie no Animator (nomes exatos) ou ajuste os nomes neste componente. " +
                       "Pulando a caída e o levantar: a personagem entra em pé.", this);
        return false;
    }
}
