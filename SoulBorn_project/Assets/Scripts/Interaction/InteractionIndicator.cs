using UnityEngine;

/// <summary>
/// Puramente visual: mostra/esconde o ícone que indica "você pode
/// interagir aqui". Não tem nenhuma lógica de jogo.
/// Coloque num filho do NPC/objeto interagível, desativado por padrão.
/// </summary>
public class InteractionIndicator : MonoBehaviour
{
    private void Awake()
    {
        Hide();
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
