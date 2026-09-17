using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleMoveLeftRight : MonoBehaviour
{
    private Rigidbody2D _rb;
    public float baseSpeed = 5f;
    public float runMultiplier = 1.4f;
    private SpriteRenderer sr;
    private float _moveInput;
    private bool _isRunning;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Travado durante um diálogo
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
        {
            _moveInput = 0f;
            return;
        }

        // Travado durante a introdução do capítulo (cutscene/placeholder)
        if (ChapterEntryPoint.IsPlayingIntro)
        {
            _moveInput = 0f;
            return;
        }

        // Travado com o menu (inventário/documentos/settings) aberto
        if (MenuFadeController.Instance != null && MenuFadeController.Instance.IsOpen)
        {
            _moveInput = 0f;
            return;
        }

        if (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Inventory"))
        {
            _moveInput = 0f;
            return;
        }

        _moveInput = 0f;
        _isRunning = false;

        // - CONTROLE
        if (Gamepad.current != null)
        {
            _moveInput = Gamepad.current.leftStick.ReadValue().x;
            if (Gamepad.current.rightTrigger.ReadValue() > 0.1f)
                _isRunning = true;
        }

        // - TECLADO (Left/Right/Run vêm do KeybindManager, configuráveis na tela de opções;
        // as setas continuam funcionando sempre, como alternativa fixa)
        if (Keyboard.current != null)
        {
            float keyboardInput = 0f;

            bool leftPressed = Keyboard.current.leftArrowKey.isPressed
                || (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Left"));
            bool rightPressed = Keyboard.current.rightArrowKey.isPressed
                || (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Right"));
            bool runPressed = Keyboard.current.shiftKey.isPressed
                || (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Run"));

            if (leftPressed) keyboardInput -= 1;
            if (rightPressed) keyboardInput += 1;
            if (runPressed) _isRunning = true;

            if (keyboardInput != 0f)
                _moveInput = keyboardInput;
        }

        if (sr != null && _moveInput != 0f)
            sr.flipX = _moveInput < 0f;
    }

    void FixedUpdate()
    {
        float speed = _isRunning ? baseSpeed * runMultiplier : baseSpeed;
        float movementX = _moveInput * speed * Time.fixedDeltaTime;


        _rb.MovePosition(_rb.position + new Vector2(movementX, 0f));
    }
}