using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class VideoSceneSwitcher : MonoBehaviour
{
    [Tooltip("Arraste aqui o componente VideoPlayer")]
    public VideoPlayer videoPlayer;

#if UNITY_EDITOR
    [Tooltip("Arraste aqui a cena do projeto")]
    public SceneAsset cenaDestino;
#endif

    [HideInInspector] public string nomeDaCena;

    [Header("Transição (fade pra preto)")]
    [Tooltip("Segundos pra escurecer a tela quando o vídeo termina. 0 = corte seco.")]
    public float duracaoFadeOut = 1f;

    [Tooltip("Segundos pra clarear a tela já na cena nova (menu). 0 = corte seco.")]
    public float duracaoFadeIn = 1f;

    private bool transicionando;

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.loopPointReached += OnVideoTerminou;
    }

    void OnVideoTerminou(VideoPlayer vp)
    {
        if (string.IsNullOrEmpty(nomeDaCena))
        {
            Debug.LogWarning("Nenhuma cena foi selecionada!");
            return;
        }

        if (transicionando) return;

        // Confere ANTES de escurecer a tela, senão ela ficaria preta pra sempre se a cena
        // não estiver no Build Settings.
        if (!Application.CanStreamedLevelBeLoaded(nomeDaCena))
        {
            Debug.LogError($"[VideoSceneSwitcher] A cena '{nomeDaCena}' não está no Build Settings (File > Build Profiles/Settings > Scene List).");
            return;
        }

        transicionando = true;
        StartCoroutine(TransicaoParaCena());
    }

    private IEnumerator TransicaoParaCena()
    {
        // 1) Fade pra preto por cima do último frame do vídeo
        IntroFadeOverlay overlay = IntroFadeOverlay.Criar();
        yield return overlay.FadeTo(1f, duracaoFadeOut);

        // 2) Avisa o overlay (que sobrevive à troca de cena) pra clarear sozinho quando a
        //    cena nova carregar, e só então troca de cena.
        overlay.FadeInQuandoProximaCenaCarregar(duracaoFadeIn);
        SceneManager.LoadSceneAsync(nomeDaCena);
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoTerminou;
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (cenaDestino != null)
            nomeDaCena = cenaDestino.name;
    }
#endif
}