using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugCamera : MonoBehaviour
{
    void OnDisable()
    {
        Debug.Log($"[CAM] DESATIVADA no frame {Time.frameCount}", this);
    }

    void OnDestroy()
    {
        Debug.Log($"[CAM] DESTRUÍDA no frame {Time.frameCount} | cena: {gameObject.scene.name} | cena carregada: {gameObject.scene.isLoaded} | cenas abertas: {SceneManager.sceneCount}", this);
    }
}