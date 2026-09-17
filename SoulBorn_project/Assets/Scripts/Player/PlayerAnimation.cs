using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    private SpriteRenderer sr;

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Travado durante um diálogo: congela a animação (isRunning = false) e não vira o sprite
        bool dialogueActive = DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive;

        // Travado durante a introdução do capítulo (cutscene/placeholder)
        bool introActive = ChapterEntryPoint.IsPlayingIntro;

        // Travado com o menu (inventário/documentos/settings) aberto
        bool menuOpen = MenuFadeController.Instance != null && MenuFadeController.Instance.IsOpen;

        if (dialogueActive || introActive || menuOpen)
        {
            anim.SetBool("isRunning", false);
            return;
        }

        // Teclas vêm do KeybindManager (configuráveis na tela de opções);
        // as setas continuam funcionando sempre, como alternativa fixa.
        bool inventoryPressed = Keyboard.current.tabKey.isPressed
            || (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Inventory"));

        if (!inventoryPressed)
        {
            bool leftPressed = Keyboard.current.leftArrowKey.isPressed
                || (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Left"));
            bool rightPressed = Keyboard.current.rightArrowKey.isPressed
                || (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Right"));
            bool upPressed = Keyboard.current.upArrowKey.isPressed
                || (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Up"));
            bool downPressed = Keyboard.current.downArrowKey.isPressed
                || (KeybindManager.Instance != null && KeybindManager.Instance.IsPressed("Down"));

            if (leftPressed)
            {
                sr.flipX = true; // esquerda
            }

            if (rightPressed)
            {
                sr.flipX = false; // direita
            }

            if (Gamepad.current != null)
            {
                if (Gamepad.current.leftStick.x.ReadValue() < -0.1f)
                    sr.flipX = true; // esquerda

                if (Gamepad.current.leftStick.x.ReadValue() > 0.1f)
                    sr.flipX = false; // direita
            }

            bool isMoving = leftPressed || rightPressed || upPressed || downPressed;

            if (Gamepad.current != null)
            {
                Vector2 stick = Gamepad.current.leftStick.ReadValue();
                if (stick.magnitude > 0.1f)
                    isMoving = true;
            }

            anim.SetBool("isRunning", isMoving);
        }
    }
}