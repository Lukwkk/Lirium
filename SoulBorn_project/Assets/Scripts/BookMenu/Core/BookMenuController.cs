using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ============================================================================
// Cuida das abas e de qual página do livro está aberta. Fica no GameObject
// "Menu", junto do MenuFadeController.
//
// Quem abre/fecha o menu (ESC, fade, pausa) é o MenuFadeController — este script
// só é avisado (OnMenuOpened / OnMenuClosed) e cuida do que aparece dentro.
// ============================================================================
public class BookMenuController : MonoBehaviour
{
    [Tooltip("Todas as abas, na ordem em que aparecem (Home, Itens, Documentos, Configurações, Sair).")]
    [SerializeField] private BookTab[] tabs;

    [Tooltip("Aba selecionada toda vez que o menu abre (a do Home).")]
    [SerializeField] private BookTab defaultTab;

    [Tooltip("Tela 'Deseja realmente sair?'.")]
    [SerializeField] private QuitConfirmPage quitConfirm;

    private BookTab currentTab;
    private BookTab exitTab;
    private bool menuOpen;

    public bool IsQuitConfirmShown => quitConfirm != null && quitConfirm.IsShown;

    private void Awake()
    {
        if (tabs == null || tabs.Length == 0)
        {
            Debug.LogError("[BookMenuController] A lista 'Tabs' está vazia no Inspector.");
            return;
        }

        foreach (BookTab tab in tabs)
        {
            if (tab == null)
            {
                Debug.LogError("[BookMenuController] Tem um elemento vazio na lista 'Tabs'.");
                continue;
            }

            // Uma página desativada nunca roda Awake() e nunca aparece — ativa antes.
            if (tab.Page != null && !tab.Page.gameObject.activeSelf)
            {
                Debug.LogWarning($"[BookMenuController] A página '{tab.Page.name}' estava DESATIVADA na cena. Ativei — deixe o checkbox dela marcado no Editor.");
                tab.Page.gameObject.SetActive(true);
            }

            tab.Clicked += OnTabClicked;
            tab.SetSelected(false);

            if (tab.OpensQuitConfirm) exitTab = tab;
        }

        if (quitConfirm != null)
        {
            if (!quitConfirm.gameObject.activeSelf) quitConfirm.gameObject.SetActive(true);
            quitConfirm.Cancelled += HideQuitConfirm;
        }
        else if (exitTab != null)
        {
            Debug.LogError("[BookMenuController] Existe uma aba Sair, mas 'Quit Confirm' não foi configurado.");
        }

        if (defaultTab == null) defaultTab = FirstPageTab();
    }

    private void OnDestroy()
    {
        if (tabs != null)
        {
            foreach (BookTab tab in tabs)
            {
                if (tab != null) tab.Clicked -= OnTabClicked;
            }
        }

        if (quitConfirm != null) quitConfirm.Cancelled -= HideQuitConfirm;
    }

    private void Update()
    {
        if (!menuOpen || IsQuitConfirmShown) return;

        // Durante o fade de saída o menu já está "fechado" — não troca mais de aba.
        if (MenuFadeController.Instance == null || !MenuFadeController.Instance.IsOpen) return;

        int direction = 0;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame) direction = -1;
            else if (Keyboard.current.eKey.wasPressedThisFrame) direction = 1;
        }

        if (direction == 0 && Gamepad.current != null)
        {
            if (Gamepad.current.leftShoulder.wasPressedThisFrame) direction = -1;
            else if (Gamepad.current.rightShoulder.wasPressedThisFrame) direction = 1;
        }

        if (direction != 0) CycleTab(direction);
    }

    // --- Chamado pelo MenuFadeController ---

    public void OnMenuOpened()
    {
        menuOpen = true;

        HideEverything();
        currentTab = null;
        SelectTab(defaultTab);
    }

    public void OnMenuClosed()
    {
        menuOpen = false;

        HideEverything();
        currentTab = null;
        BookUi.Focus(null);
    }

    /// <summary>ESC / botão B: se a confirmação de saída está aberta, fecha só ela e devolve true
    /// (o MenuFadeController então NÃO fecha o menu). Senão devolve false.</summary>
    public bool TryDismissOverlay()
    {
        if (!IsQuitConfirmShown) return false;
        HideQuitConfirm();
        return true;
    }

    // --- Abas ---

    private void OnTabClicked(BookTab tab)
    {
        if (!menuOpen || IsQuitConfirmShown) return;

        if (tab.OpensQuitConfirm) ShowQuitConfirm();
        else SelectTab(tab);
    }

    private void SelectTab(BookTab tab)
    {
        if (tab == null || tab.Page == null) return;
        if (tab == currentTab && tab.Page.IsShown) return;

        if (currentTab != null)
        {
            currentTab.SetSelected(false);
            currentTab.Page.Hide();
        }

        currentTab = tab;
        tab.SetSelected(true);
        tab.Page.Show();
        tab.Page.FocusDefault();
    }

    private void CycleTab(int direction)
    {
        List<BookTab> pageTabs = new List<BookTab>();
        foreach (BookTab tab in tabs)
        {
            if (tab != null && tab.Page != null && !tab.OpensQuitConfirm) pageTabs.Add(tab);
        }
        if (pageTabs.Count == 0) return;

        int index = currentTab != null ? pageTabs.IndexOf(currentTab) : -1;
        int next = index < 0 ? 0 : (index + direction + pageTabs.Count) % pageTabs.Count;
        SelectTab(pageTabs[next]);
    }

    private BookTab FirstPageTab()
    {
        foreach (BookTab tab in tabs)
        {
            if (tab != null && tab.Page != null && !tab.OpensQuitConfirm) return tab;
        }
        return null;
    }

    // --- Confirmação de saída ---

    private void ShowQuitConfirm()
    {
        if (quitConfirm == null)
        {
            Debug.LogError("[BookMenuController] 'Quit Confirm' não foi configurado no Inspector.");
            return;
        }

        if (currentTab != null)
        {
            currentTab.SetSelected(false);
            currentTab.Page.SetInteractable(false);
        }
        if (exitTab != null) exitTab.SetSelected(true);

        quitConfirm.Show();
        quitConfirm.FocusDefault();
    }

    private void HideQuitConfirm()
    {
        if (quitConfirm != null) quitConfirm.Hide();
        if (exitTab != null) exitTab.SetSelected(false);

        if (currentTab != null)
        {
            currentTab.SetSelected(true);
            currentTab.Page.SetInteractable(true);
            currentTab.Page.FocusDefault();
        }
    }

    private void HideEverything()
    {
        if (tabs != null)
        {
            foreach (BookTab tab in tabs)
            {
                if (tab == null) continue;
                tab.SetSelected(false);
                if (tab.Page != null) tab.Page.Hide();
            }
        }

        if (quitConfirm != null) quitConfirm.Hide();
    }
}
