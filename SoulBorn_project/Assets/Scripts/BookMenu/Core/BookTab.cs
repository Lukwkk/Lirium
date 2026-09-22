using System;
using UnityEngine;
using UnityEngine.UI;

// ============================================================================
// Uma aba na lateral esquerda do livro (estilo Enter the Gungeon).
// - Aba normal: arraste a página que ela abre em "Page".
// - Aba Sair: deixe "Page" vazio e marque "Opens Quit Confirm".
// A aba selecionada desliza um pouco pra fora e mostra a setinha ("Active Arrow").
//
// Monte assim: raiz da aba (Button + este script) > filho "Visual" (Image + texto
// + setinha). Arraste o "Visual" em "Slide Target" — é ele que desliza, não a raiz.
// ============================================================================
[RequireComponent(typeof(Button))]
public class BookTab : MonoBehaviour
{
    [Tooltip("Página que esta aba abre. Deixe vazio na aba Sair.")]
    [SerializeField] private BookPage page;

    [Tooltip("Marque só na aba Sair: em vez de trocar de página, abre a confirmação.")]
    [SerializeField] private bool opensQuitConfirm;

    [Tooltip("Objeto (filho da aba) que desliza pra fora quando ela está ativa.")]
    [SerializeField] private RectTransform slideTarget;

    [Tooltip("Setinha que só aparece na aba ativa.")]
    [SerializeField] private GameObject activeArrow;

    [SerializeField] private float slideDistance = 24f;
    [SerializeField] private float slideSpeed = 14f;

    public BookPage Page => page;
    public bool OpensQuitConfirm => opensQuitConfirm;

    public event Action<BookTab> Clicked;

    private Button button;
    private Vector2 restPosition;
    private bool selected;

    private void Awake()
    {
        button = GetComponent<Button>();

        // O teclado/controle troca de aba com Q/E (ou ombros do controle), não pela
        // navegação automática — senão as setas "escapariam" das listas pras abas.
        Navigation navigation = button.navigation;
        navigation.mode = Navigation.Mode.None;
        button.navigation = navigation;

        if (slideTarget == null) slideTarget = (RectTransform)transform;
        restPosition = slideTarget.anchoredPosition;

        if (activeArrow != null) activeArrow.SetActive(false);
    }

    private void OnEnable()
    {
        if (button == null) button = GetComponent<Button>();
        button.onClick.AddListener(HandleClick);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(HandleClick);
    }

    private void Update()
    {
        Vector2 target = selected ? restPosition + Vector2.left * slideDistance : restPosition;

        // unscaledDeltaTime: o menu pausa o jogo (timeScale = 0) e a aba ainda precisa animar.
        float t = 1f - Mathf.Exp(-slideSpeed * Time.unscaledDeltaTime);
        slideTarget.anchoredPosition = Vector2.Lerp(slideTarget.anchoredPosition, target, t);
    }

    public void SetSelected(bool value)
    {
        selected = value;
        if (activeArrow != null) activeArrow.SetActive(value);
    }

    private void HandleClick()
    {
        Clicked?.Invoke(this);
    }
}
