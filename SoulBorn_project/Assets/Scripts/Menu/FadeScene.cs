using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

/// <summary>
/// Ponto único de troca de cena do jogo. Chame FadeScene.Instance.CarregarCena("NomeDaCena")
/// e ele cuida de: fade pra tela de loading -> carregar a cena em segundo plano (com progresso
/// real) -> segurar um tempo mínimo (pra não "piscar" em cenas rápidas) -> ativar a cena -> fade
/// de volta pro jogo.
///
/// Como NewGame.cs (save novo e continuar save) e o BotaoCena de LoadScene.cs (ex: botão de
/// sair pro menu) já chamam esse método, os três casos (entrar num save novo, continuar um save,
/// sair da gameplay) ganham a tela de carregamento automaticamente — não precisa mexer em mais
/// nenhum outro script.
///
/// IMPORTANTE: toda a UI da tela de carregamento (fundo, spinner, barra, texto) deve ficar
/// dentro do MESMO objeto que tem este script (ou filho dele), porque é esse objeto que recebe
/// DontDestroyOnLoad. Não precisa mais ter um "FadeImage" em cada cena.
/// </summary>
public class FadeScene : MonoBehaviour
{
    public static FadeScene Instance;

    [Header("Referências da UI (tudo dentro deste mesmo objeto, ver comentário acima)")]
    [Tooltip("CanvasGroup no objeto raiz da tela de carregamento. Controla o fade e bloqueia clique. Deve conter só o FUNDO PRETO diretamente (spinner/barra/texto ficam dentro de 'Elementos De Carregamento' abaixo).")]
    public CanvasGroup grupoTela;

    [Tooltip("Objeto (filho de Grupo Tela) que agrupa spinner + barra + texto. Só fica visível quando usarTelaDeCarregamento = true. Nos fades simples (navegação de menu) ele continua desativado e só o fundo preto aparece.")]
    public GameObject elementosDeCarregamento;

    [Tooltip("Opcional. Deixe null se não quiser barra de progresso.")]
    public Slider barraProgresso;

    [Tooltip("Opcional. Ex: 'Carregando... 42%'.")]
    public TMP_Text textoProgresso;

    [Tooltip("Opcional. Ícone/imagem que fica girando enquanto carrega.")]
    public RectTransform spinner;

    [Header("Tempos")]
    public float duracaoFade = 0.35f;
    [Tooltip("Tempo mínimo que a tela de carregamento fica visível, mesmo se a cena carregar rápido.")]
    public float tempoMinimoTelaCarregamento = 1f;
    public float velocidadeSpinner = 200f;

    private bool carregando = false;
    private bool telaCompletaAtiva = false;

    /// <summary>Verdadeiro durante TODA a troca de cena: fade pra preto, carregamento, ativação
    /// da cena e fade de volta. Fica false só quando a tela de carregamento sumiu de vez.
    /// Use pra esperar a transição terminar antes de começar algo na cena nova (ex: o vídeo
    /// da CutsceneInicial) — CarregarCena() ignora pedidos feitos enquanto isto é true.</summary>
    public bool EstaCarregando => carregando;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (grupoTela != null)
        {
            grupoTela.alpha = 0f;
            grupoTela.blocksRaycasts = false;
            grupoTela.gameObject.SetActive(false);
        }

        if (elementosDeCarregamento != null)
            elementosDeCarregamento.SetActive(false);
    }

    void Update()
    {
        if (carregando && telaCompletaAtiva && spinner != null)
            spinner.Rotate(0f, 0f, -velocidadeSpinner * Time.unscaledDeltaTime);
    }

    /// <summary>Chame isso pra trocar de cena.
    /// usarTelaDeCarregamento = false (padrão): só o fade preto, sem barra/spinner/texto —
    ///   use pra navegação normal de menu (configs, voltar, etc), fica mais limpo.
    /// usarTelaDeCarregamento = true: fade + barra de progresso/spinner/texto — use pra
    ///   entrar num save novo, continuar um save, ou sair da gameplay pro menu.
    /// Se já tiver um carregamento rolando, ignora cliques duplicados.</summary>
    public void CarregarCena(string nomeCena, bool usarTelaDeCarregamento = false)
    {
        if (carregando)
        {
            Debug.LogWarning("[FadeScene] Já existe um carregamento em andamento, ignorando novo pedido.");
            return;
        }

        StartCoroutine(RotinaDeCarregamento(nomeCena, usarTelaDeCarregamento));
    }

    private IEnumerator RotinaDeCarregamento(string nomeCena, bool usarTelaDeCarregamento)
    {
        carregando = true;
        telaCompletaAtiva = usarTelaDeCarregamento;

        // Se o jogador está saindo da gameplay (ou vai entrar nela de novo) com o menu
        // in-game aberto, manda ele começar a fechar JÁ — antes até da tela preta
        // aparecer. Como o fechamento do menu (MenuFadeController) tem seu próprio
        // fade rápido (~0.25s) independente do nosso, chamar ele bem cedo garante que
        // ele termina escondido atrás da nossa tela preta, em vez de se sobrepor à
        // troca de cena e aparecer "piscando"/pela metade.
        if (usarTelaDeCarregamento && MenuFadeController.Instance != null)
            MenuFadeController.Instance.Close();

        if (elementosDeCarregamento != null)
            elementosDeCarregamento.SetActive(usarTelaDeCarregamento);

        // 1) Fade pra tela de carregamento (por cima da cena atual)
        yield return StartCoroutine(Fade(0f, 1f));

        AtualizarProgresso(0f);

        float inicio = Time.unscaledTime;

        // 2) Carrega a próxima cena em segundo plano, sem trocar ainda
        AsyncOperation op = SceneManager.LoadSceneAsync(nomeCena);
        op.allowSceneActivation = false;

        // Unity trava o progress em 0.9 até allowSceneActivation = true.
        // Por isso normalizamos progress / 0.9 pra barra chegar em 100% de verdade.
        while (op.progress < 0.9f)
        {
            AtualizarProgresso(op.progress / 0.9f);
            yield return null;
        }

        AtualizarProgresso(1f);

        // 3) Garante um tempo mínimo de tela, só quando é a tela de carregamento completa
        // (na navegação de menu simples não queremos segurar artificialmente).
        if (usarTelaDeCarregamento)
        {
            float decorrido = Time.unscaledTime - inicio;
            if (decorrido < tempoMinimoTelaCarregamento)
                yield return new WaitForSecondsRealtime(tempoMinimoTelaCarregamento - decorrido);
        }

        // 4) Ativa a cena de fato e espera ela terminar de entrar
        op.allowSceneActivation = true;
        yield return op;

        // 5) Fade de volta pro jogo
        yield return StartCoroutine(Fade(1f, 0f));

        if (elementosDeCarregamento != null)
            elementosDeCarregamento.SetActive(false);

        carregando = false;
        telaCompletaAtiva = false;
    }

    private IEnumerator Fade(float de, float para)
    {
        if (grupoTela == null) yield break;

        grupoTela.gameObject.SetActive(true);
        grupoTela.blocksRaycasts = true;
        grupoTela.alpha = de;

        float tempo = 0f;
        while (tempo < duracaoFade)
        {
            tempo += Time.unscaledDeltaTime;
            grupoTela.alpha = Mathf.Lerp(de, para, tempo / duracaoFade);
            yield return null;
        }

        grupoTela.alpha = para;

        if (para <= 0f)
        {
            grupoTela.blocksRaycasts = false;
            grupoTela.gameObject.SetActive(false);
        }
    }

    private void AtualizarProgresso(float valor01)
    {
        if (barraProgresso != null) barraProgresso.value = valor01;
        if (textoProgresso != null) textoProgresso.text = $"Carregando... {Mathf.RoundToInt(valor01 * 100f)}%";
    }
}
