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

    [Tooltip("Marque só nos botões de entrar/sair de um save (ex: 'Voltar ao Menu' durante a " +
        "gameplay). Nos outros botões (navegação normal do menu) deixe desmarcado — fica só o " +
        "fade preto simples.")]
    public bool usarTelaDeCarregamento = false;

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
            FadeScene.Instance.CarregarCena(nomeCena, usarTelaDeCarregamento);
        else
            SceneManager.LoadScene(nomeCena);
    }
}