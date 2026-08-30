# Sistema de Save — o que foi feito e como instalar

## Arquivos novos
- `Assets/Scripts/Chapters/ChapterInfo.cs`
- `Assets/Scripts/Chapters/ChapterDatabase.cs`
- `Assets/Resources/Chapters/chapters.json`
- `Assets/Scripts/Player/PlayTimeTracker.cs`
- `Assets/Scripts/Menu/Save/SaveIndicatorUI.cs`
- `Assets/Scripts/Menu/Save/SaveSlotUI.cs`
- `Assets/Scripts/Save/AutoSaveCheckpoint.cs`
- `Assets/Scripts/Save/SavePointInteractable.cs`

## Arquivos modificados (substituem os seus)
- `Assets/Scripts/Menu/NewGame.cs` — `SaveData` ganhou `chapterId`, `subChapterId`, `characterId`, `checkpointId`, `playTimeSeconds`, `lastSavedAt`; `AtualizarMenu()` agora também atualiza a UI de cada slot.
- `Assets/Scripts/Menu/GameSaveManager.cs` — novos métodos `SetChapter`, `SetCheckpoint`, `SalvarProgresso`, `AddPlayTime` e evento `OnGameSaved`.
- `Assets/Scripts/Menu/DeleteSave.cs` — agora exige confirmação antes de apagar.
- `Assets/Scripts/Items/WorldItem/WorldItem.cs` — salva o jogo ao pegar um item.
- `Assets/Scripts/Dialogue/Triggers/DialogueTriggerOnInteract.cs` — salva o jogo ao terminar um diálogo de interação.

Copie esses arquivos para dentro da sua pasta `Assets`, sobrescrevendo os antigos.

---

## Passo a passo no Editor

### 1. `ChapterDatabase`
Coloque o script `ChapterDatabase` no mesmo GameObject persistente que já tem o `ItemDatabase`/`LocalizationManager` (ex: `GameManager`).

### 2. `PlayTimeTracker`
Coloque no mesmo GameObject persistente (ex: `GameManager`). Não precisa configurar nada.

### 3. `chapters.json` e sprites
Em `Assets/Resources/Chapters/`, crie as pastas `Icons/` e `Backgrounds/` e importe:
- Ícone do personagem: `Resources/Chapters/Icons/prologo_icon.png`
- Fundo do menu: `Resources/Chapters/Backgrounds/prologo_bg.png`

Edite `chapters.json` e adicione uma entrada para cada capítulo/subcapítulo, ex:
```json
{
  "chapters": [
    { "id": "prologo", "nameKey": "chapters.prologo.name", "characterId": "protagonista_prologo",
      "characterIconPath": "Chapters/Icons/prologo_icon", "backgroundPath": "Chapters/Backgrounds/prologo_bg" },
    { "id": "cap1_sub1", "nameKey": "chapters.cap1_sub1.name", "characterId": "personagem_x",
      "characterIconPath": "Chapters/Icons/cap1_icon", "backgroundPath": "Chapters/Backgrounds/cap1_bg" }
  ]
}
```

### 4. Nome do capítulo no `language.json`
Adicione uma entrada pra cada `nameKey` usado no `chapters.json`, seguindo o padrão que vocês já usam:
```json
"chapters": {
  "prologo": {
    "name": { "en": "Prologue", "es": "Prólogo", "pt": "Prólogo" }
  }
}
```

### 5. Checkpoint automático (gatilho 1)
1. Crie um GameObject vazio no ponto do mapa desejado.
2. Adicione um `Collider2D` (ex: `BoxCollider2D`) → marque **Is Trigger**.
3. Adicione o componente `AutoSaveCheckpoint`.
4. Preencha `checkpointId` (único) e `chapterId`.
5. Deixe "Salvar Apenas Uma Vez" marcado se for um ponto de passagem único (ex: fim de uma cutscene).

### 6. Ponto de save manual (gatilho 3)
1. Crie um GameObject no mundo (com sprite se quiser, ex: um totem).
2. Adicione `Collider2D` (Is Trigger) + `InteractableZone` (já existente no projeto).
3. Adicione o componente `SavePointInteractable` no mesmo GameObject.
4. No `InteractableZone`, arraste esse mesmo GameObject no campo **Interactable Behaviour**.
5. Preencha `checkpointId`/`chapterId`.

### 7. Interação com item/diálogo (gatilho 2)
`WorldItem.cs` e `DialogueTriggerOnInteract.cs` agora têm um campo **"Salvar Ao Interagir"** no Inspector, desmarcado por padrão. Marque esse campo só nos itens/diálogos que devem disparar um save automático (ex: um documento importante da história, uma conversa que fecha um capítulo) — itens comuns ou falas rápidas podem ficar desmarcados e não vão salvar sozinhos.

### 8. Aviso "Salvando..."
1. No Canvas de gameplay, crie um GameObject de UI com um `CanvasGroup` + texto/ícone "Salvando...".
2. Adicione o script `SaveIndicatorUI`.
3. **Deixe o GameObject ativo na cena** (o próprio script cuida de ficar invisível — se ele começar desativado, o Awake não roda e o aviso não funciona).

### 9. Menu "Iniciar Jogo" — metadados de cada slot
Para cada um dos 3 frames de save (os retângulos das suas imagens):
1. Adicione o componente `SaveSlotUI` no frame (ou num filho dele).
2. Arraste: texto do nome do capítulo, texto do tempo de jogo, `Image` do ícone do personagem, `Image` de fundo do frame.
3. No `NewGame` (o script que já gerencia o menu), arraste esse `SaveSlotUI` no campo `save1UI`/`save2UI`/`save3UI` correspondente ao slot certo.

### 10. Confirmação ao apagar save
1. Crie um painel simples: fundo + texto "Tem certeza que deseja apagar este save?" + botão "Sim" + botão "Não". Deixe **desativado** por padrão.
2. No `DeleteSave` de cada lixeira, arraste esse painel no campo `painelConfirmacao`.
3. Troque o `OnClick` da lixeira: antes chamava `DeletarSave()` direto, agora deve chamar **`PedirConfirmacao()`**.
4. No botão "Sim" do painel → `ConfirmarExclusao()`. No botão "Não" → `CancelarExclusao()`.

---

## Observação sobre `capitulo` → `chapterId`
O campo antigo `capitulo` (int) foi substituído por `chapterId` (string), como combinado. Como o projeto ainda não tem saves em produção, não precisei escrever migração — se já existirem saves de teste no disco, é só apagar os arquivos `save_slot*.json` da pasta `Application.persistentDataPath` uma vez.
