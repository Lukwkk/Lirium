using UnityEngine;

// Coloque este script em qualquer GameObject da cena onde você quer
// que o menu fique DESLIGADO (ex: uma cutscene, tela de main menu, etc).
//
// Enquanto este objeto existir na cena, MenuAvailability.IsEnabled = false,
// então o ESC não abre o menu, e se ele já estiver aberto, fecha na hora.
//
// Quando a cena for trocada (e este objeto for destruído), o menu volta
// a funcionar normalmente sozinho.
public class MenuBlocker : MonoBehaviour
{
    private void OnEnable()
    {
        if (MenuAvailability.Instance != null)
            MenuAvailability.Instance.Off();
    }

    private void OnDisable()
    {
        // Só religa se o jogo não estiver fechando (evita erro no encerramento)
        if (MenuAvailability.Instance != null)
            MenuAvailability.Instance.On();
    }
}