using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class BotaoCena : MonoBehaviour
{
#if UNITY_EDITOR
    public SceneAsset cenaDestino;
#endif
    public string nomeCena;

#if UNITY_EDITOR
    void OnValidate()
    {
        if (cenaDestino != null)
            nomeCena = cenaDestino.name;
    }
#endif

    public void Carregar()
    {
        if (FadeScene.Instance != null)
            FadeScene.Instance.CarregarCena(nomeCena);
        else
            SceneManager.LoadScene(nomeCena);
    }
}