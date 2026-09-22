using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

// Coloque este script no GameObject "CameraOBJ" (o pai da Main Camera + CM).
// Torna o CameraOBJ persistente ENQUANTO o jogador estiver dentro de cenas
// de gameplay (listadas em "gameplaySceneNames"), re-ligando o Cinemachine
// nos alvos certos a cada load. Ao carregar qualquer cena que NÃO seja de
// gameplay (menus, etc.), o objeto se autodestrói — cada cena de menu já
// tem sua própria Main Camera/AudioListener, então manter este vivo
// causava "There are 2 audio listeners" e problemas de áudio.
public class PersistentGameplayCamera : MonoBehaviour
{
    public static PersistentGameplayCamera Instance { get; private set; }

    [Tooltip("Arraste aqui o componente CM (CinemachineCamera) que fica dentro do CameraOBJ.")]
    [SerializeField] private CinemachineCamera cmCamera;

    [Tooltip("Nome exato do GameObject que a câmera deve seguir (ex: 'InvisiblePlayer').")]
    [SerializeField] private string playerObjectName = "InvisiblePlayer";

    [Tooltip("Nome exato do GameObject 'Limits' de cada cena (usado pro Confiner).")]
    [SerializeField] private string limitsObjectName = "Limits";

    [Tooltip("Cenas onde esta câmera deve continuar existindo. Qualquer outra cena carregada faz este objeto se autodestruir.")]
    [SerializeField] private string[] gameplaySceneNames = { "GameplayGeneral" };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        transform.SetParent(null);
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
        if (!IsGameplayScene(scene.name))
        {
            // Saiu da gameplay (voltou pro menu, etc.) — este objeto e seu
            // AudioListener não deveriam existir aqui.
            if (Instance == this) Instance = null;
            Destroy(gameObject);
            return;
        }

        RebindTargets();
    }

    private bool IsGameplayScene(string sceneName)
    {
        foreach (string name in gameplaySceneNames)
            if (name == sceneName) return true;
        return false;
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
                confiner.InvalidateBoundingShapeCache();
            }
        }
        else
        {
            Debug.LogWarning($"[PersistentGameplayCamera] Nenhum objeto chamado '{limitsObjectName}' encontrado na cena '{SceneManager.GetActiveScene().name}'.");
        }
    }
}