using UnityEngine;

// Coloque este script no GameObject "Menu" (a raiz de tudo: Canvas,
// InventoryPage, DocumentsPage, e os managers que estão nele hoje).
//
// Faz duas coisas:
// 1) Torna o "Menu" inteiro persistente entre cenas (DontDestroyOnLoad),
//    com proteção contra duplicar se, por acaso, uma cena futura também
//    tiver um "Menu" próprio — o mais antigo sobrevive, o novo se autodestrói.
// 2) Expõe On()/Off() pra ligar/desligar o menu em telas específicas
//    (ex: numa cutscene, ou numa tela de main menu onde ele não faz sentido).
public class MenuAvailability : MonoBehaviour
{
    public static MenuAvailability Instance { get; private set; }

    // true = ESC funciona normalmente. false = ESC não faz nada, e o menu
    // fecha imediatamente se estiver aberto no momento do Off().
    public static bool IsEnabled { get; private set; } = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Chame MenuAvailability.Instance.On() pra religar o menu numa cena/tela.
    public void On()
    {
        IsEnabled = true;
    }

    // Chame MenuAvailability.Instance.Off() pra desligar o menu numa cena/tela
    // (ex: durante uma cutscene). Se estiver aberto, fecha na hora.
    public void Off()
    {
        IsEnabled = false;

        if (MenuFadeController.Instance != null && MenuFadeController.Instance.IsOpen)
            MenuFadeController.Instance.Close();
    }
}
