using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PortaTeleporte : MonoBehaviour
{
    [Header("Destino")]
    [SerializeField] private Transform destino;                 // objeto vazio no local de chegada

    [Header("Player")]
    [SerializeField] private Transform raizDoPlayer;            // arraste o PlayerOBJ

    [Header("Câmera")]
    [SerializeField] private CinemachineCamera cameraVirtual;   // arraste o CM
    [SerializeField] private Collider2D novoLimiteDaCamera;     // limite da área de destino (opcional)

    [Header("Configurações")]
    [SerializeField] private bool exigeTecla = true;            // false = teleporta ao encostar
    [SerializeField] private string tagDoPlayer = "Player";
    [SerializeField] private float cooldown = 0.5f;

    private bool playerNaPorta;
    private Transform player;
    private static float ultimoTeleporte;

    private void Update()
    {
        if (!exigeTecla || !playerNaPorta) return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            Teleportar();
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag(tagDoPlayer)) return;

        playerNaPorta = true;
        player = col.transform;

        if (!exigeTecla)
            Teleportar();
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (!col.CompareTag(tagDoPlayer)) return;

        playerNaPorta = false;
        player = null;
    }

    private void Teleportar()
    {
        if (destino == null || player == null) return;
        if (Time.time < ultimoTeleporte + cooldown) return;
        ultimoTeleporte = Time.time;

        Debug.Log("Teleportou para " + destino.name);

        Vector3 delta = destino.position - player.position;
        delta.z = 0f;

        // Move o pai (leva o InvisiblePlayer junto)
        Transform alvo = raizDoPlayer != null ? raizDoPlayer : player;
        alvo.position += delta;

        // Move o Rigidbody de verdade, senão a física devolve o player pro lugar antigo
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = (Vector2)destino.position;
            rb.linearVelocity = Vector2.zero;
        }

        Physics2D.SyncTransforms(); // força a física a aceitar a nova posição

        if (cameraVirtual != null)
        {
            var confiner = cameraVirtual.GetComponent<CinemachineConfiner2D>();
            if (confiner != null && novoLimiteDaCamera != null)
            {
                confiner.BoundingShape2D = novoLimiteDaCamera;
                confiner.InvalidateBoundingShapeCache();
            }

            if (cameraVirtual.Follow != null)
                cameraVirtual.OnTargetObjectWarped(cameraVirtual.Follow, delta);
        }
    }
}