using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Orquestrador central do sistema de diálogo. Recebe um pedido de um
/// trigger (PlayDialogue), busca os dados no DialogueDatabase, aplica os
/// overrides do Inspector, e vai avançando fala por fala conforme o
/// jogador aperta o botão de avançar.
///
/// Existem DOIS painéis fixos: um para o(s) personagem(ns) principal(is)
/// (esquerda) e outro para NPCs (direita). O papel de cada speaker é
/// descoberto automaticamente pelo CharacterNameDatabase, olhando o
/// names.json do capítulo atual. Só um painel fica visível por vez — ao
/// trocar de quem fala, o painel atual fecha (animado) e o do outro lado
/// abre (animado).
///
/// Coloque este script num GameObject persistente (pode ser o mesmo
/// GameManager do LocalizationManager/DialogueDatabase).
/// </summary>
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Tooltip("Painel usado para o(s) personagem(ns) principal(is) (persPrinc)")]
    [SerializeField] private DialoguePanelUI leftPanel;

    [Tooltip("Painel usado para NPCs")]
    [SerializeField] private DialoguePanelUI rightPanel;

    [Tooltip("Tecla (teclado) usada para avançar o diálogo (completar página / próxima página / próxima fala)")]
    [SerializeField] private Key advanceKey = Key.E;

    public bool IsDialogueActive { get; private set; }

    private List<DialogueLine> currentLines;
    private int currentLineIndex;
    private Action onDialogueFinished;
    private string currentCapitulo;

    private DialoguePanelUI activePanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (leftPanel != null) leftPanel.OnLineFullyFinished += HandleCurrentLineFinished;
        if (rightPanel != null) rightPanel.OnLineFullyFinished += HandleCurrentLineFinished;
    }

    private void OnDisable()
    {
        if (leftPanel != null) leftPanel.OnLineFullyFinished -= HandleCurrentLineFinished;
        if (rightPanel != null) rightPanel.OnLineFullyFinished -= HandleCurrentLineFinished;
    }

    private void Update()
    {
        if (!IsDialogueActive || activePanel == null) return;

        bool advancePressed = Keyboard.current != null && Keyboard.current[advanceKey].wasPressedThisFrame;

        if (!advancePressed && Gamepad.current != null)
            advancePressed = Gamepad.current.buttonSouth.wasPressedThisFrame;

        if (advancePressed)
            activePanel.Advance();
    }

    /// <summary>Chamado pelos triggers (aproximação ou interação) para iniciar um bloco de diálogo.</summary>
    public void PlayDialogue(string blockKey, List<DialogueLineOverride> overrides, Action onFinished = null)
    {
        var rawLines = DialogueDatabase.Instance.GetBlock(blockKey);

        if (rawLines == null || rawLines.Count == 0)
        {
            Debug.LogError($"[DialogueManager] Não foi possível iniciar o diálogo '{blockKey}'.");
            onFinished?.Invoke();
            return;
        }

        currentLines = ResolveLines(rawLines, overrides);
        currentLineIndex = -1;
        onDialogueFinished = onFinished;
        currentCapitulo = ExtractCapitulo(blockKey);
        activePanel = null;

        IsDialogueActive = true;

        AdvanceToNextLine();
    }

    private static string ExtractCapitulo(string blockKey)
    {
        int dotIndex = blockKey.IndexOf('.');
        return dotIndex >= 0 ? blockKey.Substring(0, dotIndex) : blockKey;
    }

    private List<DialogueLine> ResolveLines(List<DialogueLineData> rawLines, List<DialogueLineOverride> overrides)
    {
        var result = new List<DialogueLine>(rawLines.Count);

        for (int i = 0; i < rawLines.Count; i++)
        {
            DialogueLineData raw = rawLines[i];
            DialogueLineOverride over = (overrides != null && i < overrides.Count) ? overrides[i] : null;

            result.Add(new DialogueLine
            {
                Speaker = !string.IsNullOrEmpty(over?.speaker) ? over.speaker : raw.speaker,
                Portrait = !string.IsNullOrEmpty(over?.portrait) ? over.portrait : raw.portrait,
                PrtNumber = !string.IsNullOrEmpty(over?.prtnumber) ? over.prtnumber : raw.prtnumber,
                Voice = !string.IsNullOrEmpty(over?.voice) ? over.voice : raw.voice,
                VelocidadeDeEscrita = over != null && over.velocidadeDeEscrita > 0f ? over.velocidadeDeEscrita : 30f,
                LocalizationKey = raw.localizationKey
            });
        }

        return result;
    }

    private void HandleCurrentLineFinished()
    {
        AdvanceToNextLine();
    }

    private void AdvanceToNextLine()
    {
        currentLineIndex++;

        if (currentLines == null || currentLineIndex >= currentLines.Count)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = currentLines[currentLineIndex];

        CharacterNameDatabase.Instance.TryGetCharacter(currentCapitulo, line.Speaker, out CharacterRole role, out string displayName);
        DialoguePanelUI targetPanel = role == CharacterRole.PersPrinc ? leftPanel : rightPanel;
        Sprite sprite = GetSprite(line);

        void ShowLineOnPanel()
        {
            targetPanel.SetPortrait(sprite);
            targetPanel.SetSpeakerName(displayName);
            targetPanel.DisplayLine(line.GetText(), line.VelocidadeDeEscrita, line.Voice);
        }

        if (activePanel == targetPanel)
        {
            // Mesmo personagem/lado de antes: só atualiza, sem animar abrir/fechar.
            ShowLineOnPanel();
            return;
        }

        DialoguePanelUI previousPanel = activePanel;
        activePanel = targetPanel;

        if (previousPanel == null)
        {
            // Primeira fala do bloco: nada para fechar, só abre.
            targetPanel.PlayOpenAnimation();
            ShowLineOnPanel();
        }
        else
        {
            // Trocou de personagem: fecha o painel atual, depois abre o outro.
            previousPanel.PlayCloseAnimation(() =>
            {
                targetPanel.PlayOpenAnimation();
                ShowLineOnPanel();
            });
        }
    }

    private Sprite GetSprite(DialogueLine line)
    {
        return PortraitLoader.GetSprite(line.Speaker, line.Portrait, line.PrtNumber);
    }

    private void EndDialogue()
    {
        IsDialogueActive = false;

        DialoguePanelUI panelToClose = activePanel;
        activePanel = null;

        Action callback = onDialogueFinished;
        onDialogueFinished = null;
        currentLines = null;

        if (panelToClose != null)
            panelToClose.PlayCloseAnimation(() => callback?.Invoke());
        else
            callback?.Invoke();
    }
}
