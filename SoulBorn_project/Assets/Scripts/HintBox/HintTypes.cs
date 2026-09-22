// ============================================================================
// CAIXA DE DICA DE CONTROLES — tipos compartilhados (enums)
// Sem namespace, como o resto do projeto. Todos os nomes começam com "Hint"
// pra não colidir com nenhuma outra classe de Assets/Scripts.
// ============================================================================

/// <summary>Qual ação o jogador precisa fazer pra a dica ser considerada "cumprida".</summary>
public enum HintAction
{
    /// <summary>Andar (teclas Up/Down/Left/Right do KeybindManager ou analógico esquerdo).</summary>
    Move,
    /// <summary>Apertar a tecla "Interact" do KeybindManager (ou o botão de controle configurado na zona).</summary>
    Interact,
    /// <summary>Abrir o menu em livro (ESC / Start). Conta quando o menu REALMENTE abre.</summary>
    OpenMenu,
    /// <summary>Qualquer ação do KeybindManager pelo nome (ex: "Run", "Inventory").</summary>
    Custom
}

/// <summary>Quando a mesma dica pode aparecer de novo.</summary>
public enum HintRepeatMode
{
    /// <summary>Padrão: volta a aparecer a cada vez que o jogador entra na zona, até ele cumprir a ação uma vez.</summary>
    UntilActionDone,
    /// <summary>Aparece uma vez só: depois de cumprida, expirada ou ignorada (saiu da zona), nunca mais.</summary>
    OnlyOnce,
    /// <summary>Aparece toda vez que o jogador entra na zona, mesmo depois de cumprir a ação.</summary>
    Always
}

/// <summary>Botão de controle usado por uma zona (Interagir/Custom). Só define o botão; o rótulo mostrado se adapta ao controle (Xbox/PlayStation/etc).</summary>
public enum HintPadButton
{
    None,
    South,          // A no Xbox, X (cruz) no PlayStation
    East,           // B no Xbox, O (bolinha) no PlayStation
    West,           // X no Xbox, Quadrado no PlayStation  <- botão de interação do PlayerInteraction
    North,          // Y no Xbox, Triângulo no PlayStation
    Start,
    Select,
    LeftShoulder,
    RightShoulder,
    LeftStickPress,
    RightStickPress
}

/// <summary>Onde a caixa fica na tela. A margem (Margin) sempre empurra a caixa PARA DENTRO da tela.</summary>
public enum HintScreenAnchor
{
    BottomCenter,   // padrão
    BottomLeft,
    BottomRight,
    TopCenter,
    TopLeft,
    TopRight,
    MiddleCenter
}
