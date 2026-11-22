using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;

public class VideoSpeedUp : MonoBehaviour
{
    public VideoPlayer videoPlayer;      // arraste o VideoPlayer aqui no Inspector
    public float fastSpeed = 2f;         // velocidade acelerada
    public float normalSpeed = 1f;       // velocidade normal

    private bool isFast = false;

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        bool ctrl = kb.ctrlKey.isPressed;
        bool shift = kb.shiftKey.isPressed;

        if (ctrl && shift && kb.rKey.wasPressedThisFrame)
        {
            isFast = !isFast;
            videoPlayer.playbackSpeed = isFast ? fastSpeed : normalSpeed;
        }
    }
}