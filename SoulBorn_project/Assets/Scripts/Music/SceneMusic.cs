using UnityEngine;

/// <summary>
/// Toca uma música específica assim que ESTA cena carrega. Existe pra resolver o caso de
/// voltar da gameplay pro menu: o ChapterEntryPoint.cs já troca a música ao ENTRAR num
/// capítulo, mas nada trocava de volta pro tema do menu ao SAIR. Colando este script num
/// objeto da cena de Menu (com o tema do menu no campo "Musica"), o problema se resolve.
///
/// MONTAGEM NO EDITOR:
/// 1. Crie um GameObject vazio na cena StartMenu (ex: "MusicaDoMenu").
/// 2. Coloque este script nele.
/// 3. Arraste o clipe "Into_the_Limbo__SoulBorn" (ou o que for o tema do menu) no campo
///    "Musica".
/// Repita em outras cenas se quiser músicas diferentes por cena (ex: uma pra tela de
/// Configurações, se um dia quiser isso).
/// </summary>
public class SceneMusic : MonoBehaviour
{
    [Tooltip("Música que toca assim que esta cena carrega.")]
    [SerializeField] private AudioClip musica;

    [Tooltip("Marque só se quiser reiniciar a música do zero mesmo que ela já esteja tocando (ex: voltar pro menu depois de ter ficado tocando essa mesma faixa antes). Normalmente pode deixar desmarcado.")]
    [SerializeField] private bool forcarReinicioDoZero = false;

    private void Start()
    {
        if (AudioManager.Instance == null || musica == null) return;

        if (forcarReinicioDoZero)
            AudioManager.Instance.PararMusica();

        AudioManager.Instance.TocarMusica(musica);
    }
}
