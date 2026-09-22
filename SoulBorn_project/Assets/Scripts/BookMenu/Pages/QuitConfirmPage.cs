using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ============================================================================
// "Deseja realmente sair? O que não foi salvo vai ser perdido"  [Sim] [Não]
//
// Aparece por cima do livro quando o jogador clica na aba Sair.
//   Não -> só fecha a confirmação.
//   Sim -> volta pro menu principal (com a tela de carregamento do FadeScene).
//
// O foco do teclado/controle começa no "Não", pra um Enter sem querer não sair do jogo.
// ============================================================================
public class QuitConfirmPage : BookPage
{
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [Tooltip("Cena carregada ao confirmar (a mesma que o botão 'Sim' antigo usava).")]
    [SerializeField] private string mainMenuSceneName = "StartMenu";

    /// <summary>Disparado quando o jogador escolhe "Não".</summary>
    public event Action Cancelled;

    private bool leaving;

    protected override void Awake()
    {
        base.Awake();

        if (yesButton == null || noButton == null)
        {
            Debug.LogError("[QuitConfirmPage] 'Yes Button' e/ou 'No Button' não configurados no Inspector.");
            return;
        }

        yesButton.onClick.AddListener(OnYesClicked);
        noButton.onClick.AddListener(OnNoClicked);
    }

    protected override void OnShown()
    {
        leaving = false;
    }

    public override void FocusDefault()
    {
        if (noButton != null) BookUi.Focus(noButton.gameObject);
    }

    private void OnYesClicked()
    {
        if (leaving) return;
        leaving = true;

        if (FadeScene.Instance != null)
            FadeScene.Instance.CarregarCena(mainMenuSceneName, true);
        else
            SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnNoClicked()
    {
        if (leaving) return;
        if (Cancelled != null) Cancelled();
    }
}
