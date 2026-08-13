using UnityEngine;
using UnityEngine.InputSystem;

// Coloque este script no GameObject "Point" (a seta).
public class InventorySelector : MonoBehaviour
{
    public InventoryManager inventory;

    [Tooltip("Transform que será movido para apontar para o slot selecionado (pode ser o próprio Point).")]
    public RectTransform pointTransform;

    private int currentIndex = 0;

    // Distância fixa entre a seta e o texto do slot (calculada uma vez no início,
    // a partir de onde você posicionou o Point manualmente no item1 no Editor).
    private Vector3 offsetFromSlot;
    private bool offsetCaptured = false;

    private void Start()
    {
        if (pointTransform == null) pointTransform = GetComponent<RectTransform>();
        CaptureOffset();
        SnapToSlot(currentIndex);
        RefreshSelection();
    }

    private void CaptureOffset()
    {
        if (offsetCaptured || inventory.slots.Length == 0 || pointTransform == null) return;

        RectTransform firstSlot = inventory.slots[currentIndex].GetComponent<RectTransform>();
        if (firstSlot == null) return;

        offsetFromSlot = pointTransform.position - firstSlot.position;
        offsetCaptured = true;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
            Move(1);
        else if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
            Move(-1);
    }

    private void Move(int direction)
    {
        int occupied = inventory.GetOccupiedCount();
        if (occupied == 0) return; // inventário vazio, seta não anda

        int newIndex = currentIndex + direction;
        newIndex = Mathf.Clamp(newIndex, 0, occupied - 1);
        currentIndex = newIndex;

        RefreshSelection();
        SnapToSlot(currentIndex);
    }

    // Atualiza descrição + ícone do slot atualmente selecionado
    private void RefreshSelection()
    {
        inventory.UpdateDescription(currentIndex);
        inventory.UpdateIcon(currentIndex);
    }

    // Move a seta (Point) até a posição do slot atual, mantendo a mesma
    // distância (offset) em X e Y que ela tinha em relação ao item1 — assim
    // funciona tanto na coluna da esquerda quanto na da direita.
    private void SnapToSlot(int index)
    {
        if (index < 0 || index >= inventory.slots.Length) return;

        RectTransform targetSlot = inventory.slots[index].GetComponent<RectTransform>();
        if (targetSlot == null || pointTransform == null) return;

        pointTransform.position = targetSlot.position + offsetFromSlot;
    }

    // Chame este método no OnClick do botão "Throw Away"
    public void ThrowSelected()
    {
        string removedId = inventory.RemoveItem(currentIndex);
        if (string.IsNullOrEmpty(removedId)) return; // não tinha nada nesse slot

        if (ItemDropManager.Instance != null)
            ItemDropManager.Instance.SpawnDroppedItem(removedId);

        // Reajusta a seta pro slot certo depois da compactação
        int occupied = inventory.GetOccupiedCount();
        currentIndex = Mathf.Clamp(currentIndex, 0, Mathf.Max(0, occupied - 1));

        RefreshSelection();
        SnapToSlot(currentIndex);
    }

    public int GetSelectedIndex() => currentIndex;
}