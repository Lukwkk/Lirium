/// <summary>
/// Qualquer NPC ou objeto que possa ser interagido implementa esta
/// interface. O sistema de interação (InteractableZone) não sabe nada
/// sobre diálogo, baús, alavancas, etc — ele só chama Interact().
/// </summary>
public interface IInteractable
{
    bool CanInteract { get; }
    void Interact();
}
