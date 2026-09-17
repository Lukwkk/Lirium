using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    public float baseSpeed = 5f;
    public float runMultiplier = 1.4f;
    private SpriteRenderer sr;
    private Vector2 _moveInput;
    private bool _isRunning;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Travado durante um diálogo (mesmo comportamento do Tab, mas para o sistema de diálogo)
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
        {
            _moveInput = Vector2.zero;
            return;
        }

        // Travado durante a introdução do capítulo (cutscene/placeholder)
        if (ChapterEntryPoint.IsPlayingIntro)
        {
            _moveInput = Vector2.zero;
            return;
        }

        // Travado com o menu (inventário/documentos/settings) aberto
        if (MenuFadeController.Instance != null && MenuFadeController.Instance.IsOpen)
        {
            _moveInput = Vector2.zero;
            return;
        }

        if (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Inventory"))
        {
            _moveInput = Vector2.zero;
            return;
        }

        _moveInput = Vector2.zero;
        _isRunning = false;

        // -CONTROLE correr
        if (Gamepad.current != null)
        {
            _moveInput = Gamepad.current.leftStick.ReadValue();
            if (Gamepad.current.rightTrigger.ReadValue() > 0.1f)
                _isRunning = true;
        }

        // - TECLADO (teclas vêm do KeybindManager, configuráveis na tela de opções)
        if (Keyboard.current != null && KeybindManager.Instance != null)
        {
            Vector2 keyboardInput = Vector2.zero;
            if (KeybindManager.Instance.IsPressed("Up")) keyboardInput.y += 1;
            if (KeybindManager.Instance.IsPressed("Down")) keyboardInput.y -= 1;
            if (KeybindManager.Instance.IsPressed("Left")) keyboardInput.x -= 1;
            if (KeybindManager.Instance.IsPressed("Right")) keyboardInput.x += 1;
            if (KeybindManager.Instance.IsPressed("Run")) _isRunning = true;

            if (keyboardInput != Vector2.zero)
                _moveInput = keyboardInput;
        }
    }

    void FixedUpdate()
    {
        float speed = _isRunning ? baseSpeed * runMultiplier : baseSpeed;
        Vector2 movement = _moveInput.normalized * speed * Time.fixedDeltaTime;
        _rb.MovePosition(_rb.position + movement);
    }
}