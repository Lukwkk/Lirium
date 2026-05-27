using UnityEngine;
using UnityEngine.InputSystem;

public class Item : MonoBehaviour
{
    public Sprite itemSprite;
    public float pickupRange = 1.5f;

    private Inventory inventory;
    private Transform player;

    void Start()
    {
        inventory = FindFirstObjectByType<Inventory>();
        player = GameObject.Find("Player").transform;

        // Pega o sprite direto do SpriteRenderer automaticamente
        if (itemSprite == null)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null) itemSprite = sr.sprite;
        }
    }

    void Update()
    {
        if (!gameObject.activeSelf) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= pickupRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            bool pegou = inventory.AddItem(itemSprite, gameObject);
            if (pegou)
                gameObject.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}