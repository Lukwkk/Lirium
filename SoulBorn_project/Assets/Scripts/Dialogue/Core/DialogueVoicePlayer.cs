using UnityEngine;

/// <summary>
/// Toca o blipe de voz (som curto por letra/sílaba, estilo Undertale)
/// enquanto o texto está sendo digitado. Fica no painel de diálogo, num
/// AudioSource dedicado.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class DialogueVoicePlayer : MonoBehaviour
{
    [Tooltip("Variação aleatória de pitch a cada blipe, para não soar repetitivo/robótico")]
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    public void PlayBlip(string voiceId)
    {
        AudioClip clip = VoiceClipLoader.GetClip(voiceId);
        if (clip == null) return;

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clip);
    }
}
