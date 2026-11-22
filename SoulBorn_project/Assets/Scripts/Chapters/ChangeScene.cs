using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PortaTrocaCena : MonoBehaviour
{
    [Header("Cena")]
    public string nomeDaCena = "NomeDaProximaCena";

    [Header("Animação da porta (opcional)")]
    public SpriteRenderer spriteRenderer;   // o SpriteRenderer da porta
    public Sprite[] framesDaPorta;          // porta_1 até porta_6, em ordem
    public float tempoPorFrame = 0.1f;

    private bool jogadorPerto = false;
    private bool abrindo = false;

    void Update()
    {
        if (!jogadorPerto || abrindo) return;

        Keyboard kb = Keyboard.current;
        if (kb != null && kb.eKey.wasPressedThisFrame)
        {
            StartCoroutine(AbrirEIr());
        }
    }

    IEnumerator AbrirEIr()
    {
        abrindo = true;

        if (spriteRenderer != null && framesDaPorta != null)
        {
            foreach (Sprite frame in framesDaPorta)
            {
                spriteRenderer.sprite = frame;
                yield return new WaitForSeconds(tempoPorFrame);
            }
        }

        SceneManager.LoadScene(nomeDaCena);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) jogadorPerto = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) jogadorPerto = false;
    }
}