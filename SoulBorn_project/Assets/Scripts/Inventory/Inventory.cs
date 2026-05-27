using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public GameObject inventoryUI;
    public UnityEngine.UI.Image[] slots;
    public Sprite[] items;
    public GameObject[] itemObjects;
    public Sprite slotBackground; // arrasta o sprite de fundo dos slots aqui
    public int selectedSlot = 0;

    void Start()
    {
        inventoryUI.SetActive(false);
        items = new Sprite[slots.Length];
        itemObjects = new GameObject[slots.Length];
        UpdateSelection();
    }

    void Update()
    {
        if (Keyboard.current.tabKey.isPressed)
            inventoryUI.SetActive(true);
        else
            inventoryUI.SetActive(false);

        if (inventoryUI.activeSelf)
        {
            if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
                MoveSelection(1);
            if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
                MoveSelection(-1);

            if (Keyboard.current.gKey.wasPressedThisFrame && selectedSlot != 0 && items[selectedSlot] != null)
            {
                DropSelectedItem();
            }
        }
    }

    void MoveSelection(int dir)
    {
        selectedSlot += dir;
        if (selectedSlot < 0) selectedSlot = slots.Length - 1;
        if (selectedSlot >= slots.Length) selectedSlot = 0;
        UpdateSelection();
    }

    void UpdateSelection()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].color = (i == selectedSlot) ? Color.blue : Color.white;
            if (items[i] == null)
                slots[i].sprite = slotBackground;
        }
    }

    public bool AddItem(Sprite itemSprite, GameObject itemObj)
    {
        for (int i = 1; i < slots.Length; i++)
        {
            if (items[i] == null)
            {
                items[i] = itemSprite;
                itemObjects[i] = itemObj;
                slots[i].sprite = itemSprite;
                UpdateSelection();
                return true;
            }
        }
        return false;
    }

    public Sprite GetSelectedItem()
    {
        if (selectedSlot == 0) return null;
        return items[selectedSlot];
    }

    public void DropSelectedItem()
    {
        if (selectedSlot == 0) return;

        GameObject original = itemObjects[selectedSlot];
        Sprite originalSprite = items[selectedSlot];
        items[selectedSlot] = null;
        itemObjects[selectedSlot] = null;
        slots[selectedSlot].sprite = slotBackground;
        UpdateSelection();

        if (original != null)
        {
            original.transform.position = GameObject.Find("Player").transform.position;
            SpriteRenderer sr = original.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = originalSprite;
                sr.sortingOrder = 10;
            }
            original.SetActive(true);
        }
    }
}