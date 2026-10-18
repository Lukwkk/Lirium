using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

/// <summary>
/// Cutscene em vídeo da PRIMEIRA entrada de um save NOVO. Vive numa cena própria
/// (ex: "Cutscene_Inicial"), entre o menu e a gameplay:
///
///   NewGame.EntrarNaGameplay()
///     → [tela de carregamento]            (FadeScene)
///     → ESTA cena: o vídeo toca
///     → vídeo termina → [tela de carregamento de novo]   (FadeScene)
///     → GameplayGeneral
///
/// Quem decide se esta cena entra no fluxo é o NewGame.cs, usando a mesma regra do
/// ChapterEntryPoint (GameSaveManager.SaveAtualEhNovo). Save já existente nunca chega aqui.
///
/// Mesmo padrão da intro da Startup (VideoSceneSwitcher): só avança quando o vídeo
/// TERMINA de verdade (loopPointReached), com trava contra disparo duplo, e a música
/// do menu é parada pra não sobrepor o áudio do vídeo.
///
/// Diferenças pra Startup: usa o FadeScene (que já existe e persiste desde o menu) pra
/// ter a tela de carregamento completa, e só dá Play() depois que a tela de carregamento
/// anterior sumiu — o vídeo é preparado (Prepare) enquanto ela ainda cobre a tela.
///
/// SEGURANÇA: se o vídeo não estiver configurado, falhar ao preparar ou der erro de
/// reprodução, o jogo segue pra gameplay do mesmo jeito (nunca fica preso numa tela preta).
/// Como o checkpoint do save só é gravado quando a gameplay começa, uma cutscene que
/// falhou ou foi interrompida tenta tocar de novo na próxima vez que o save for aberto.
///
/// MONTAGEM NO EDITOR: ver as instruções passo a passo (cena Cutscene_Inicial).
/// </summary>
public class CutsceneInicial : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("VideoPlayer com o vídeo da cutscene. Se deixar vazio, pega o do próprio objeto. " +
        "No VideoPlayer, deixe 'Play On Awake' DESMARCADO — este script é quem dá o Play.")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("Fluxo")]
    [Tooltip("Cena carregada (com a tela de carregamento) quando o vídeo termina.")]
    [SerializeField] private string nomeCenaGameplay = "GameplayGeneral";

    [Header("Segurança")]
    [Tooltip("Se o vídeo não ficar pronto em X segundos (arquivo corrompido, codec não suportado...), " +
        "desiste da cutscene e vai pra gameplay.")]
    [SerializeField] private float tempoMaximoDePreparo = 10f;

    private bool encerrando;

    private void Awake()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer != null)
        {
            // Rede de segurança (mesma ideia do AudioManager): se o "Play On Awake" ficou
            // marcado no Inspector, o vídeo começaria sozinho, escondido atrás da tela de
            // carregamento. Aqui garantimos que quem controla o início é este script.
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            if (videoPlayer.isPlaying) videoPlayer.Stop();
        }

        // A música do menu continua tocando entre cenas (o AudioManager é persistente).
        // Sem isto ela tocaria por cima do áudio do vídeo. Na gameplay, o
        // ChapterEntryPoint troca pra música do capítulo.
        if (AudioManager.Instance != null)
            AudioManager.Instance.PararMusica();
    }

    private void Start()
    {
        StartCoroutine(RotinaDaCutscene());
    }

    private IEnumerator RotinaDaCutscene()
    {
        if (videoPlayer == null)
        {
            Debug.LogError("[CutsceneInicial] Nenhum VideoPlayer encontrado — pulando a cutscene.", this);
            IrParaGameplay();
            yield break;
        }

        bool semVideo =
            (videoPlayer.source == VideoSource.VideoClip && videoPlayer.clip == null) ||
            (videoPlayer.source == VideoSource.Url && string.IsNullOrEmpty(videoPlayer.url));

        if (semVideo)
        {
            Debug.LogWarning("[CutsceneInicial] O VideoPlayer está sem vídeo (Video Clip vazio) — pulando a cutscene.", this);
            IrParaGameplay();
            yield break;
        }

        videoPlayer.loopPointReached += AoTerminarVideo;
        videoPlayer.errorReceived += AoReceberErro;

        // 1) Prepara o vídeo (decodifica o 1º frame) enquanto a tela de carregamento ainda
        //    está cobrindo a tela — assim o Play() abaixo começa instantâneo, sem "piscar".
        videoPlayer.Prepare();

        float esperado = 0f;
        while (!videoPlayer.isPrepared && !encerrando && esperado < tempoMaximoDePreparo)
        {
            esperado += Time.unscaledDeltaTime;
            yield return null;
        }

        if (encerrando) yield break; // o erro já mandou pra gameplay

        if (!videoPlayer.isPrepared)
        {
            Debug.LogError($"[CutsceneInicial] O vídeo não ficou pronto em {tempoMaximoDePreparo}s — pulando a cutscene.", this);
            IrParaGameplay();
            yield break;
        }

        // 2) Espera a tela de carregamento anterior sumir DE VEZ (fade de volta incluso).
        //    Assim "terminou de carregar" -> "a cutscene começa" é literal. Sem FadeScene
        //    (cena aberta direto no Editor) não há o que esperar.
        while (FadeScene.Instance != null && FadeScene.Instance.EstaCarregando)
            yield return null;

        if (encerrando) yield break;

        // 3) Toca. O fim vem em AoTerminarVideo.
        videoPlayer.Play();
    }

    private void AoTerminarVideo(VideoPlayer vp)
    {
        IrParaGameplay();
    }

    private void AoReceberErro(VideoPlayer vp, string mensagem)
    {
        Debug.LogError($"[CutsceneInicial] Erro ao reproduzir o vídeo: {mensagem} — pulando a cutscene.", this);
        IrParaGameplay();
    }

    /// <summary>Trava contra disparo duplo (fim do vídeo + erro, ou loopPointReached repetido).</summary>
    private void IrParaGameplay()
    {
        if (encerrando) return;
        encerrando = true;
        StartCoroutine(RotinaIrParaGameplay());
    }

    private IEnumerator RotinaIrParaGameplay()
    {
        // Confere ANTES, senão o FadeScene escureceria a tela e travaria em preto pra sempre.
        if (!Application.CanStreamedLevelBeLoaded(nomeCenaGameplay))
        {
            Debug.LogError($"[CutsceneInicial] A cena '{nomeCenaGameplay}' não está no Build Settings (File > Build Profiles > Scene List).", this);
            yield break;
        }

        // O FadeScene ignora pedidos feitos enquanto ainda está terminando a transição
        // anterior (acontece se o vídeo der erro logo no começo). Espera ele liberar.
        while (FadeScene.Instance != null && FadeScene.Instance.EstaCarregando)
            yield return null;

        // true = tela de carregamento completa (barra/spinner/texto), o "segundo carregamento".
        if (FadeScene.Instance != null)
            FadeScene.Instance.CarregarCena(nomeCenaGameplay, true);
        else
            SceneManager.LoadScene(nomeCenaGameplay);
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= AoTerminarVideo;
            videoPlayer.errorReceived -= AoReceberErro;
        }
    }
}
