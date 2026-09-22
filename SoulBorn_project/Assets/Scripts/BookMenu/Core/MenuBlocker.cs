using UnityEngine;

// Opcional. Coloque em qualquer GameObject da cena de gameplay que deva impedir o
// menu de abrir enquanto existir/estiver ativo (ex: um objeto de cutscene). Se o
// menu estiver aberto quando ele ativar, fecha na hora. Ao desativar, libera de novo.
public class MenuBlocker : MonoBehaviour
{
    private void OnEnable()
    {
        if (MenuFadeController.Instance != null)
            MenuFadeController.Instance.SetAvailable(false);
    }

    private void OnDisable()
    {
        if (MenuFadeController.Instance != null)
            MenuFadeController.Instance.SetAvailable(true);
    }
}
