using UnityEngine;

/// <summary>
/// Decide o que acontece quando a cena de gameplay carrega, dependendo do
/// save ativo:
///
///   - SAVE NOVO (checkpointId ainda vazio) → posiciona o player no ponto
///     de spawn deste capítulo e marca o checkpoint inicial
///     (TocarIntroducao → FinalizarIntroducao). O VÍDEO da cutscene NÃO toca
///     aqui: ele toca antes, numa cena própria (CutsceneInicial), escolhida
///     pelo NewGame.cs com a mesma regra (GameSaveManager.SaveAtualEhNovo).
///   - SAVE EM ANDAMENTO (já tem checkpointId) → pula a introdução e
///     reposiciona o player direto na posição salva (posX/posY).
///
/// MONTAGEM NO EDITOR:
/// 1. Crie um GameObject vazio na cena de gameplay (ex: "EntradaPrologo").
/// 2. Coloque este script nele.
/// 3. Preencha "Chapter Id" com o id deste capítulo (ex: "prologo") — tem
///    que bater com o chapterId usado no chapters.json e no SaveData.
/// 4. Crie (ou use) um GameObject marcando o ponto de spawn inicial do
///    capítulo (ex: "SpawnInicial_Prologo") e arraste no campo
///    "Spawn Point".
///
/// CUTSCENE EM VÍDEO (primeira entrada de um save novo):
/// NewGame → [carregamento] → Cutscene_Inicial (CutsceneInicial.cs) →
/// [carregamento] → GameplayGeneral (este script). Quando este Start roda, a
/// cutscene (se houve) já passou. Em seguida vem a introdução DENTRO da gameplay:
/// TocarIntroducao() manda o PlayerWakeUp deitar a personagem (caída) — ela só
/// levanta quando o jogador apertar uma tecla de movimento — e o controle fica
/// travado (IsPlayingIntro) até o fim do levantar. FinalizarIntroducao() grava o
/// checkpoint "entrada_capitulo" NO MESMO FRAME, sem esperar o levantar — é ISSO
/// que faz a cutscene (e a caída) nunca mais tocarem neste save (o save deixa de
/// ser "novo"), mesmo que o jogador saia do jogo no meio da animação.
/// </summary>
public class ChapterEntryPoint : MonoBehaviour
{
    // Só fica verdadeiro entre o início de TocarIntroducao e o FinalizarIntroducao (mesmo frame).
    private static bool _introTocando;

    /// <summary>
    /// Verdadeiro enquanto a introdução está tocando — o controle do player fica travado.
    /// Cobre (a) o instante em que a introdução é disparada e (b) todo o tempo em que a
    /// personagem está CAÍDA ou LEVANTANDO (PlayerWakeUp). Quem lê isso (PlayerMovement,
    /// PlayerAnimation, HintBoxController, InteractableZone, PlayerInteraction...) não precisa
    /// saber de nada disso: continua checando só esta propriedade. Como (b) vem da instância do
    /// PlayerWakeUp, ela some junto com a cena — não sobra "travado" de uma sessão anterior.
    /// </summary>
    public static bool IsPlayingIntro =>
        _introTocando || (PlayerWakeUp.Instance != null && PlayerWakeUp.Instance.EstaAtivo);

    /// <summary>
    /// Verdadeiro se, quando esta cena carregou, o save AINDA não tinha checkpoint
    /// (ou seja, essa é mesmo a primeira entrada neste capítulo). Guardamos isso
    /// aqui, congelado, ANTES de qualquer coisa mexer no checkpoint — porque hoje
    /// o placeholder de introdução (TocarIntroducao -> FinalizarIntroducao) marca
    /// o checkpoint imediatamente, no mesmo frame. Sem isso, outros scripts (como
    /// o CameraIntroZoom) que só checassem o SaveData diretamente veriam o
    /// checkpoint já preenchido e achariam, errado, que não era save novo.
    /// </summary>
    public static bool EstaEhAPrimeiraEntradaNoCapitulo { get; private set; }

    [Header("Identificação")]
    [Tooltip("Precisa bater com o chapterId do save (ex: \"prologo\")")]
    [SerializeField] private string chapterId;

    [Header("Spawn")]
    [Tooltip("Ponto de spawn usado quando é um save NOVO neste capítulo")]
    [SerializeField] private Transform spawnPoint;

    [Tooltip("Tag usada pelo GameObject do jogador")]
    [SerializeField] private string playerTag = "Player";

    [Tooltip("Id salvo como checkpoint assim que a introdução termina, pra ela nunca tocar de novo neste save")]
    [SerializeField] private string checkpointIdAposIntroducao = "entrada_capitulo";

    [Header("Música")]
    [Tooltip("Música que toca assim que este capítulo/gameplay começa. Se deixar vazio, só para a música anterior (comportamento antigo).")]
    [SerializeField] private AudioClip musicaDoCapitulo;

    private void Start()
    {
        // Toca a música deste capítulo assim que a gameplay carrega. Usar
        // TocarMusica() (em vez de só PararMusica()) evita depender da ordem
        // de execução entre o AudioManager e este script: TocarMusica troca
        // pra faixa certa e dá Play direto, sem risco de "nascer tocando e
        // ser parado logo em seguida" se os Start() rodarem numa ordem ruim.
        if (AudioManager.Instance != null)
        {
            if (musicaDoCapitulo != null)
                AudioManager.Instance.TocarMusica(musicaDoCapitulo);
            else
                AudioManager.Instance.PararMusica();
        }

        if (GameSaveManager.Instance == null || GameSaveManager.Instance.CurrentSave == null)
        {
            Debug.LogWarning("[ChapterEntryPoint] Nenhum save ativo — provavelmente a cena foi aberta direto no Editor, sem passar pelo menu (Startup -> StartMenu -> NewGame). Nada foi posicionado.");
            EstaEhAPrimeiraEntradaNoCapitulo = true; // sem contexto de save (teste direto no Editor): assume primeira entrada
            return;
        }

        SaveData save = GameSaveManager.Instance.CurrentSave;
        Debug.Log($"[ChapterEntryPoint] Save ativo OK. chapterId salvo='{save.chapterId}' | chapterId deste ponto='{chapterId}' | checkpointId='{save.checkpointId}'");

        if (!string.IsNullOrEmpty(chapterId) && save.chapterId != chapterId)
        {
            // Este ponto de entrada não é o do capítulo do save ativo (útil quando,
            // no futuro, várias cenas/capítulos compartilharem checagens parecidas).
            Debug.LogWarning($"[ChapterEntryPoint] chapterId do save ('{save.chapterId}') não bate com o deste ponto de entrada ('{chapterId}'). Nada foi posicionado aqui.");
            return;
        }

        // Mesma regra que o NewGame usou pra decidir se passava pela cutscene.
        bool ehSaveNovo = GameSaveManager.Instance.SaveAtualEhNovo;

        // Congela a resposta AQUI, antes do placeholder de introdução (linhas
        // abaixo) ter qualquer chance de marcar o checkpoint.
        EstaEhAPrimeiraEntradaNoCapitulo = ehSaveNovo;

        if (ehSaveNovo)
        {
            Vector2 destino = spawnPoint != null ? (Vector2)spawnPoint.position : Vector2.zero;
            Debug.Log($"[ChapterEntryPoint] Save novo — reposicionando player em {destino} (spawnPoint={(spawnPoint != null ? spawnPoint.name : "NULO")}).");
            PosicionarPlayer(destino);
            _introTocando = true;
            TocarIntroducao();
        }
        else
        {
            Vector2 destino = new Vector2(save.posX, save.posY);
            Debug.Log($"[ChapterEntryPoint] Save em andamento — reposicionando player em {destino} (checkpoint salvo).");
            PosicionarPlayer(destino);
        }

        // Restaura o inventário salvo (funciona tanto pra save novo — lista
        // vazia — quanto pra save em andamento).
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.RestoreInventory(save.inventoryItemIds);
    }

    /// <summary>
    /// Introdução dentro da gameplay: deita a personagem (PlayerWakeUp) e grava o
    /// checkpoint inicial. A cutscene em vídeo NÃO passa por aqui — ela toca na cena
    /// Cutscene_Inicial, antes desta cena carregar (ver comentário da classe).
    /// </summary>
    private void TocarIntroducao()
    {
        // A personagem fica CAÍDA até o jogador apertar uma tecla de movimento e depois toca o
        // levantar; o PlayerWakeUp segura o controle travado (IsPlayingIntro) até o fim. Se ele não
        // estiver no Player (ou o Animator não tiver os estados), o jogo segue como antes: em pé.
        if (PlayerWakeUp.Instance != null)
            PlayerWakeUp.Instance.IniciarCaida();
        else
            Debug.LogWarning("[ChapterEntryPoint] PlayerWakeUp não encontrado no Player — a personagem entra em pé, sem caída/levantar. (Add Component > PlayerWakeUp no GameObject 'Player'.)");

        // O checkpoint continua sendo gravado AGORA, no mesmo frame de sempre — sem esperar o
        // levantar. É ele que faz o save deixar de ser "novo": se o jogador sair do jogo durante a
        // caída ou o levantar, ao voltar o save já é "existente" (sem cutscene, sem caída).
        FinalizarIntroducao();
    }

    /// <summary>Marca a introdução como vista: encerra a fase "introdução disparada" e grava o
    /// checkpoint inicial. Quem segura o controle travado depois disso (caída/levantar) é o
    /// PlayerWakeUp, via IsPlayingIntro.</summary>
    public void FinalizarIntroducao()
    {
        _introTocando = false;

        // Marca que a introdução já foi vista, pra nunca mais tocar de novo neste save.
        if (GameSaveManager.Instance != null && spawnPoint != null)
        {
            GameSaveManager.Instance.SalvarProgresso(
                chapterId, null, null,
                checkpointIdAposIntroducao,
                spawnPoint.position.x, spawnPoint.position.y);
        }
    }

    private void PosicionarPlayer(Vector2 posicao)
    {
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player == null)
        {
            Debug.LogWarning("[ChapterEntryPoint] Nenhum GameObject com a tag 'Player' encontrado na cena.");
            return;
        }

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // IMPORTANTE: com Rigidbody2D "Dynamic" + "Interpolate" ligado (como
            // está configurado no Player), só mexer em transform.position não é
            // confiável — a física pode "puxar" o objeto de volta pra posição
            // antiga no próximo FixedUpdate, fazendo ele parecer que nunca saiu
            // do lugar. Setar rb.position diretamente é a forma correta de
            // teleportar um Rigidbody2D.
            rb.position = posicao;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        player.transform.position = posicao;

        // Força a física a sincronizar com o Transform imediatamente, no
        // mesmo frame, em vez de esperar o próximo FixedUpdate.
        Physics2D.SyncTransforms();

        // O alvo de câmera (InvisiblePlayer / movInv.cs) não é filho do
        // Player e não se move sozinho — sem isso a câmera continua
        // mostrando a posição antiga mesmo com o Player já no lugar certo.
        if (movInv.Instance != null)
            movInv.Instance.Resync(posicao);
        else
            Debug.LogWarning("[ChapterEntryPoint] movInv (InvisiblePlayer) não encontrado — a câmera pode não acompanhar o teleporte.");

        Debug.Log($"[ChapterEntryPoint] Player teleportado para {posicao} (posição final do Transform: {player.transform.position}).");
    }
}
