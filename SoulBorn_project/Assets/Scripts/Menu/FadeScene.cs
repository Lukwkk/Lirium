using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeScene : MonoBehaviour
{
    public static FadeScene Instance;

    [Header("Duração do fade")]
    public float duracao = 0.5f;

    private Image imagemFade;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Busca a Image pela tag na nova cena
        GameObject obj = GameObject.FindWithTag("FadeImage");
        if (obj != null)
            imagemFade = obj.GetComponent<Image>();

        StartCoroutine(FadeIn());
    }

    public void CarregarCena(string nomeCena)
    {
        StartCoroutine(FadeECarregar(nomeCena));
    }

    private IEnumerator FadeECarregar(string nomeCena)
    {
        yield return StartCoroutine(FadeOut());
        SceneManager.LoadScene(nomeCena);
    }

    private IEnumerator FadeOut()
    {
        if (imagemFade == null) yield break;

        float tempo = 0f;
        imagemFade.gameObject.SetActive(true);

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            imagemFade.color = new Color(0, 0, 0, Mathf.Lerp(0f, 1f, tempo / duracao));
            yield return null;
        }

        imagemFade.color = new Color(0, 0, 0, 1f);
    }

    private IEnumerator FadeIn()
    {
        if (imagemFade == null) yield break;

        float tempo = 0f;
        imagemFade.gameObject.SetActive(true);
        imagemFade.color = new Color(0, 0, 0, 1f);

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            imagemFade.color = new Color(0, 0, 0, Mathf.Lerp(1f, 0f, tempo / duracao));
            yield return null;
        }

        imagemFade.color = new Color(0, 0, 0, 0f);
        imagemFade.gameObject.SetActive(false);
    }
}