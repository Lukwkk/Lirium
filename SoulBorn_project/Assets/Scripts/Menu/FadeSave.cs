using UnityEngine;
using System.Collections;

public class FadeSave : MonoBehaviour
{
    [Header("Configurações do Fade")]
    public float duracaoFade = 0.5f;

    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void FadeIn()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(FadeCoroutine(0f, 1f));
    }

    public void FadeOut(System.Action onComplete = null)
    {
        StopAllCoroutines();
        StartCoroutine(FadeCoroutine(1f, 0f, onComplete));
    }

    private IEnumerator FadeCoroutine(float de, float para, System.Action onComplete = null)
    {
        canvasGroup.alpha = de;
        float tempo = 0f;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(de, para, tempo / duracaoFade);
            yield return null;
        }

        canvasGroup.alpha = para;

        // Primeiro chama o callback, depois desativa
        onComplete?.Invoke();

        if (para == 0f)
            gameObject.SetActive(false);
    }
}