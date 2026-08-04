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

        if (dialogueActive)
        {
            anim.SetBool("isRunning", false);
            return;
        }

        if (Keyboard.current.tabKey.isPressed == false)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                sr.flipX = true; // esquerda
            }

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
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
            bool isMoving = Keyboard.current.aKey.isPressed ||
                            Keyboard.current.dKey.isPressed ||
                            Keyboard.current.wKey.isPressed ||
                            Keyboard.current.sKey.isPressed ||
                            Keyboard.current.leftArrowKey.isPressed ||
                            Keyboard.current.rightArrowKey.isPressed ||
                            Keyboard.current.upArrowKey.isPressed ||
                            Keyboard.current.downArrowKey.isPressed;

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
