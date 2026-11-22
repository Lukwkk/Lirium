using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PortaTrocaCena : MonoBehaviour
{
#if UNITY_EDITOR
    [Header("Cena (arraste aqui)")]
    public SceneAsset cena;   // arraste a cena do Project para este campo
#endif

    [SerializeField, HideInInspector]
    private string nomeDaCena;   // preenchido automaticamente

    [Header("Animação da porta (opcional)")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] framesDaPorta;
    public float tempoPorFrame = 0.1f;

    private bool jogadorPerto = false;
    private bool abrindo = false;

#if UNITY_EDITOR
    // Roda no Editor sempre que você muda algo no Inspector
    void OnValidate()
    {
        nomeDaCena = cena != null ? cena.name : "";
    }
#endif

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