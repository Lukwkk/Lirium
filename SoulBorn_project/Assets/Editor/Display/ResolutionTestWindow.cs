using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// ============================================================================
// SoulBorn > Resolucao > Janela de Testes
//
// Adiciona as 13 resoluções ao dropdown do Game view e troca entre elas com um clique, com
// um checklist (salvo no seu Editor) do que conferir em cada uma.
//
// Só mexe na lista de tamanhos do Game view (preferência do Editor). NÃO abre, edita nem salva
// cenas ou prefabs.
// ============================================================================
public class ResolutionTestWindow : EditorWindow
{
    private struct Entry
    {
        public int w;
        public int h;
        public string aspect;
        public string note;

        public Entry(int w, int h, string aspect, string note)
        {
            this.w = w;
            this.h = h;
            this.aspect = aspect;
            this.note = note;
        }
    }

    // MinAspect 16:10 / MaxAspect 2,4 (DisplayRuntime): só 4:3 e 5:4 ganham barras (em cima/embaixo).
    private static readonly Entry[] Entries =
    {
        new Entry(1024,  768, "4:3",   "COM barras em cima/embaixo (viewport 16:10)"),
        new Entry(1280,  720, "16:9",  "sem barras"),
        new Entry(1280,  800, "16:10", "sem barras (limite mínimo)"),
        new Entry(1280, 1024, "5:4",   "COM barras em cima/embaixo (viewport 16:10)"),
        new Entry(1366,  768, "~16:9", "a do seu amigo — sem barras, 1px de diferença"),
        new Entry(1440,  900, "16:10", "sem barras"),
        new Entry(1600,  900, "16:9",  "sem barras"),
        new Entry(1920, 1080, "16:9",  "REFERÊNCIA — tem que ficar igual a antes"),
        new Entry(1920, 1200, "16:10", "sem barras"),
        new Entry(2560, 1080, "21:9",  "ultrawide — sem barras (2,37 < 2,4)"),
        new Entry(2560, 1440, "16:9",  "sem barras"),
        new Entry(3440, 1440, "21:9",  "ultrawide — sem barras (2,39 < 2,4)"),
        new Entry(3840, 2160, "16:9",  "4K — sem barras"),
    };

    private static readonly string[] CheckItems =
    {
        "Menu inicial: todos os botões visíveis (incluindo Sair) e alinhados",
        "Tela de carregamento: barra, spinner e texto \"Carregando...\" visíveis",
        "Configurações (todas as telas): títulos, Voltar e valores sem corte",
        "Vídeo: lista só com resoluções que cabem; trocar resolução e modo funciona",
        "Intro (Startup) e cutscene: vídeo inteiro, sem esticar, barras pretas limpas",
        "Gameplay: enquadramento igual ao 1080p, nada fora do mapa, sem esticar",
        "Diálogo: painel inteiro, retrato/nome no lugar, texto dentro da caixa",
        "HintBox: caixa inteira, legível, longe da borda",
        "Menu em livro: livro inteiro, abas e textos legíveis (mín. ~16 px reais)",
        "Sem linhas entre sprites nem borrão estranho; F10 mostra o esperado",
    };

    private Vector2 _scroll;
    private int _open = -1;

    [MenuItem("SoulBorn/Resolucao/Janela de Testes")]
    public static void Open()
    {
        ResolutionTestWindow window = GetWindow<ResolutionTestWindow>("Teste de Resolução");
        window.minSize = new Vector2(560f, 420f);
    }

    private void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "1) Clique em \"Adicionar todas ao Game view\" (uma vez).\n" +
            "2) Dê Play e use \"Game view\" em cada linha. Dentro do jogo: F10 = overlay de debug, F8 = liga/desliga letterbox.\n" +
            "3) Marque o checklist de cada resolução. Nada aqui altera cenas ou prefabs.",
            MessageType.Info);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Adicionar todas ao Game view", GUILayout.Height(24f)))
                AddAll();

            if (GUILayout.Button("Zerar checklists", GUILayout.Height(24f), GUILayout.Width(130f)))
                ResetChecks();

            if (GUILayout.Button("Auditar Canvas Scalers", GUILayout.Height(24f), GUILayout.Width(150f)))
                CanvasScalerAuditor.AuditMenu();
        }

        EditorGUILayout.Space();
        _scroll = EditorGUILayout.BeginScrollView(_scroll);

        for (int i = 0; i < Entries.Length; i++)
        {
            Entry e = Entries[i];
            int done = CountChecked(e);

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label(e.w + "x" + e.h, EditorStyles.boldLabel, GUILayout.Width(86f));
                GUILayout.Label(e.aspect, GUILayout.Width(46f));
                GUILayout.Label(e.note, GUILayout.ExpandWidth(true));
                GUILayout.Label(done + "/" + CheckItems.Length, GUILayout.Width(40f));

                if (GUILayout.Button("Game view", GUILayout.Width(80f)))
                {
                    ApplyToGameView(e);
                    _open = i;
                }

                if (GUILayout.Button(_open == i ? "Fechar" : "Checklist", GUILayout.Width(70f)))
                    _open = (_open == i) ? -1 : i;
            }

            if (_open == i)
            {
                EditorGUI.indentLevel++;
                for (int c = 0; c < CheckItems.Length; c++)
                {
                    string key = Key(e, c);
                    bool value = EditorPrefs.GetBool(key, false);
                    bool next = EditorGUILayout.ToggleLeft(CheckItems[c], value);
                    if (next != value) EditorPrefs.SetBool(key, next);
                }
                EditorGUI.indentLevel--;
                EditorGUILayout.Space();
            }
        }

        EditorGUILayout.EndScrollView();
    }

    // ------------------------------------------------------------------ checklist

    private static string Key(Entry e, int item)
    {
        return "SoulBorn.ResCheck." + e.w + "x" + e.h + "." + item;
    }

    private static int CountChecked(Entry e)
    {
        int n = 0;
        for (int c = 0; c < CheckItems.Length; c++)
            if (EditorPrefs.GetBool(Key(e, c), false)) n++;
        return n;
    }

    private static void ResetChecks()
    {
        if (!EditorUtility.DisplayDialog("Zerar checklists", "Desmarcar todos os itens de todas as resoluções?", "Zerar", "Cancelar"))
            return;

        for (int i = 0; i < Entries.Length; i++)
            for (int c = 0; c < CheckItems.Length; c++)
                EditorPrefs.DeleteKey(Key(Entries[i], c));
    }

    // ------------------------------------------------------------------ Game view

    private static string LabelOf(Entry e)
    {
        return "SB " + e.w + "x" + e.h + " (" + e.aspect + ")";
    }

    private static void AddAll()
    {
        try
        {
            for (int i = 0; i < Entries.Length; i++)
                GameViewSizeHelper.EnsureSize(Entries[i].w, Entries[i].h, LabelOf(Entries[i]));

            Debug.Log("[SoulBorn] " + Entries.Length + " resoluções disponíveis no dropdown do Game view (prefixo \"SB\").");
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[SoulBorn] Não consegui mexer na lista do Game view automaticamente (" + ex.Message +
                             "). Faça manualmente: Game view > dropdown de resolução > \"+\" > Fixed Resolution.");
        }
    }

    private static void ApplyToGameView(Entry e)
    {
        try
        {
            int index = GameViewSizeHelper.EnsureSize(e.w, e.h, LabelOf(e));
            GameViewSizeHelper.Select(index);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[SoulBorn] Não consegui trocar o Game view sozinho (" + ex.Message +
                             "). Escolha " + e.w + "x" + e.h + " no dropdown de resolução do Game view.");
        }
    }

    // Os tipos de tamanho do Game view são internos da Unity; acessamos por reflexão (padrão conhecido,
    // funciona entre versões). Se a Unity mudar algo, o try/catch acima avisa e você escolhe na mão.
    private static class GameViewSizeHelper
    {
        private static readonly Assembly EditorAssembly = typeof(Editor).Assembly;
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private static object GetCurrentGroup()
        {
            Type sizesType = EditorAssembly.GetType("UnityEditor.GameViewSizes");
            Type singletonType = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            object instance = singletonType.GetProperty("instance", Any).GetValue(null, null);

            object groupType = sizesType.GetProperty("currentGroupType", Any).GetValue(instance, null);
            return sizesType.GetMethod("GetGroup", Any).Invoke(instance, new object[] { groupType });
        }

        public static int EnsureSize(int width, int height, string label)
        {
            object group = GetCurrentGroup();
            Type groupType = group.GetType();

            int index = IndexOf(group, groupType, width, height);
            if (index >= 0) return index;

            Type sizeType = EditorAssembly.GetType("UnityEditor.GameViewSize");
            Type sizeKind = EditorAssembly.GetType("UnityEditor.GameViewSizeType");
            ConstructorInfo ctor = sizeType.GetConstructor(new Type[] { sizeKind, typeof(int), typeof(int), typeof(string) });

            object fixedResolution = Enum.ToObject(sizeKind, 1); // GameViewSizeType.FixedResolution
            object size = ctor.Invoke(new object[] { fixedResolution, width, height, label });

            groupType.GetMethod("AddCustomSize", Any).Invoke(group, new object[] { size });
            return IndexOf(group, groupType, width, height);
        }

        private static int IndexOf(object group, Type groupType, int width, int height)
        {
            int total = (int)groupType.GetMethod("GetTotalCount", Any).Invoke(group, null);
            MethodInfo getSize = groupType.GetMethod("GetGameViewSize", Any);

            for (int i = 0; i < total; i++)
            {
                object size = getSize.Invoke(group, new object[] { i });
                Type sizeType = size.GetType();
                int w = (int)sizeType.GetProperty("width", Any).GetValue(size, null);
                int h = (int)sizeType.GetProperty("height", Any).GetValue(size, null);
                int kind = Convert.ToInt32(sizeType.GetProperty("sizeType", Any).GetValue(size, null));

                if (kind == 1 && w == width && h == height) return i; // só tamanhos fixos
            }

            return -1;
        }

        public static void Select(int index)
        {
            if (index < 0) throw new InvalidOperationException("tamanho não encontrado");

            Type gameViewType = EditorAssembly.GetType("UnityEditor.GameView");
            EditorWindow gameView = EditorWindow.GetWindow(gameViewType);

            PropertyInfo selected = gameViewType.GetProperty("selectedSizeIndex", Any);
            if (selected != null)
            {
                selected.SetValue(gameView, index, null);
            }
            else
            {
                MethodInfo callback = gameViewType.GetMethod("SizeSelectionCallback", Any);
                if (callback == null) throw new MissingMethodException("GameView.selectedSizeIndex");
                callback.Invoke(gameView, new object[] { index, null });
            }

            gameView.Repaint();
        }
    }
}
