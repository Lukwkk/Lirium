using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine; // se sua versão for CM2, troque pra "using Cinemachine;"

// Coloque este script no GameObject "CameraOBJ" (o pai da Main Camera + CM).
// Torna o CameraOBJ inteiro persistente entre cenas, e depois de cada load
// de cena, re-liga o Cinemachine nos alvos certos daquela cena nova
// (player pra seguir, e os Limits pro confiner), porque esses objetos são
// recriados a cada cena e as referências antigas ficam quebradas.
public class PersistentGameplayCamera : MonoBehaviour
{
    public static PersistentGameplayCamera Instance { get; private set; }

    [Tooltip("Arraste aqui o componente CM (CinemachineCamera / CinemachineVirtualCamera) que fica dentro do CameraOBJ.")]
    [SerializeField] private CinemachineCamera cmCamera; // troque o tipo pra CinemachineVirtualCamera se for CM2

    [Tooltip("Nome exato do GameObject que a câmera deve seguir (ex: 'InvisiblePlayer'). Precisa estar ATIVO na cena pra ser encontrado.")]
    [SerializeField] private string playerObjectName = "InvisiblePlayer";

    [Tooltip("Nome exato do GameObject 'Limits' de cada cena (usado pro Confiner).")]
    [SerializeField] private string limitsObjectName = "Limits";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Já existe um CameraOBJ persistente de sessão anterior —
            // este daqui é o duplicado "de fábrica" da cena nova, descarta.
            Destroy(gameObject);
            return;
        }

        Instance = this;

        transform.SetParent(null); // precisa ser raiz pra DontDestroyOnLoad funcionar
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RebindTargets();
    }

    private void RebindTargets()
    {
        if (cmCamera == null)
        {
            Debug.LogWarning("[PersistentGameplayCamera] 'cmCamera' não configurado no Inspector.");
            return;
        }

        RebindPlayer();
        RebindLimits();
    }

    // Re-liga o Follow/LookAt no player da cena nova (busca por NOME, não tag).
    // Isolado num try/catch e num método próprio pra nunca travar o resto
    // do rebind (Limits/Confiner) se algo der errado aqui.
    private void RebindPlayer()
    {
        try
        {
            GameObject player = GameObject.Find(playerObjectName);
            if (player != null)
            {
                cmCamera.Follow = player.transform;
                cmCamera.LookAt = player.transform;
            }
            else
            {
                Debug.LogWarning($"[PersistentGameplayCamera] Nenhum objeto chamado '{playerObjectName}' encontrado na cena '{SceneManager.GetActiveScene().name}'.");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[PersistentGameplayCamera] Erro ao buscar o player: {e.Message}");
        }
    }

    // Re-liga o Confiner nos Limits da cena nova (usa CinemachineConfiner2D
    // com um Collider2D em "Limits").
    private void RebindLimits()
    {
        GameObject limits = GameObject.Find(limitsObjectName);
        if (limits != null)
        {
            var confiner = cmCamera.GetComponent<CinemachineConfiner2D>();
            Collider2D boundingShape = limits.GetComponent<Collider2D>();

            if (confiner != null && boundingShape != null)
            {
                confiner.BoundingShape2D = boundingShape;
                confiner.InvalidateBoundingShapeCache(); // força recalcular
            }
        }
        else
        {
            Debug.LogWarning($"[PersistentGameplayCamera] Nenhum objeto chamado '{limitsObjectName}' encontrado na cena '{SceneManager.GetActiveScene().name}'.");
        }
    }
}