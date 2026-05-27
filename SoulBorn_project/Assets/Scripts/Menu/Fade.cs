using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Fade : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UnityEngine.UI.Image background;
    public UnityEngine.UI.Image picture;
    public UnityEngine.UI.Image trash;

    public float velocidade = 5f;
    private bool hover = false;

    private Color corEscura = new Color(0.353f, 0.353f, 0.353f, 1f);
    private Color corClara = Color.white;

    void Update()
    {
        Color alvo = hover ? corClara : corEscura;

        background.color = Color.Lerp(background.color, alvo, Time.deltaTime * velocidade);
        picture.color = Color.Lerp(picture.color, alvo, Time.deltaTime * velocidade);
        trash.color = Color.Lerp(picture.color, alvo, Time.deltaTime * velocidade);
    }

    public void OnPointerEnter(PointerEventData e) => hover = true;
    public void OnPointerExit(PointerEventData e) => hover = false;
}