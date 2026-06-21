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

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.loopPointReached += OnVideoTerminou;
    }

    void OnVideoTerminou(VideoPlayer vp)
    {
        if (!string.IsNullOrEmpty(nomeDaCena))
            SceneManager.LoadScene(nomeDaCena);
        else
            Debug.LogWarning("Nenhuma cena foi selecionada!");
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