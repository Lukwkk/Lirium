using UnityEngine;

// Coloque este script no GameObject "Layout" (ou "Canvas"), que é o pai
// de HomePage, InventoryPage, DocumentsPage, SettingsPage, etc.
public class MenuPageController : MonoBehaviour
{
    [Tooltip("Arraste aqui TODAS as páginas do menu (HomePage, InventoryPage, DocumentsPage, SettingsPage...).")]
    public GameObject[] allPages;

    // Deixa "pageToShow" ativa e desativa todas as outras.
    // Use esse método no OnClick() de cada botão, passando a página certa.
    public void OpenPage(GameObject pageToShow)
    {
        foreach (GameObject page in allPages)
        {
            if (page != null) page.SetActive(page == pageToShow);
        }
    }

    // Opcional: fecha o menu inteiro (útil no botão de sair/voltar pro jogo)
    public void CloseAllPages()
    {
        foreach (GameObject page in allPages)
        {
            if (page != null) page.SetActive(false);
        }
    }
}
