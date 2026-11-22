using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// ============================================================================
// SoulBorn > Resolucao > Auditar Canvas Scalers
//
// Lê (SOMENTE LEITURA, como texto) todos os .unity e .prefab em Assets/ e lista todo Canvas Scaler
// fora do padrão do projeto: Scale With Screen Size, referência 1920x1080, Screen Match Mode = Expand.
// Não abre nem modifica nenhuma cena/prefab.
//
// Também roda automaticamente ao gerar um build e mostra um AVISO no Console (nunca bloqueia o build).
// É a trava pra "esse tipo de problema não voltar": Canvas novo em Constant Pixel Size aparece aqui.
// ============================================================================
public class CanvasScalerAuditor : IPreprocessBuildWithReport
{
    private const int ExpectedWidth = 1920;
    private const int ExpectedHeight = 1080;

    public int callbackOrder
    {
        get { return 0; }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        List<string> problems = Audit();
        if (problems.Count > 0)
        {
            Debug.LogWarning("[SoulBorn] Auditoria de resolução: " + problems.Count +
                             " Canvas Scaler(s) fora do padrão (1920x1080 / Scale With Screen Size / Expand). " +
                             "Veja SoulBorn > Resolucao > Auditar Canvas Scalers.");
        }
    }

    [MenuItem("SoulBorn/Resolucao/Auditar Canvas Scalers")]
    public static void AuditMenu()
    {
        List<string> problems = Audit();

        if (problems.Count == 0)
        {
            Debug.Log("[SoulBorn] Auditoria de Canvas Scalers: tudo no padrão (Scale With Screen Size, 1920x1080, Expand).");
            return;
        }

        Debug.LogWarning("[SoulBorn] Auditoria de Canvas Scalers: " + problems.Count + " fora do padrão:\n" + string.Join("\n", problems));
    }

    private static List<string> Audit()
    {
        List<string> problems = new List<string>();

        string[] sceneFiles = Directory.GetFiles(Application.dataPath, "*.unity", SearchOption.AllDirectories);
        string[] prefabFiles = Directory.GetFiles(Application.dataPath, "*.prefab", SearchOption.AllDirectories);

        AuditFiles(sceneFiles, problems);
        AuditFiles(prefabFiles, problems);

        return problems;
    }

    private static void AuditFiles(string[] files, List<string> problems)
    {
        for (int f = 0; f < files.Length; f++)
        {
            string text = File.ReadAllText(files[f]);
            string[] docs = Regex.Split(text, @"^--- !u!", RegexOptions.Multiline);

            // fileID do GameObject -> nome (pra mensagem ficar legível)
            Dictionary<string, string> names = new Dictionary<string, string>();
            for (int i = 0; i < docs.Length; i++)
            {
                Match head = Regex.Match(docs[i], @"^1 &(-?\d+)");
                if (!head.Success) continue;

                Match name = Regex.Match(docs[i], @"m_Name:[ \t]*(.*?)\r?$", RegexOptions.Multiline);
                names[head.Groups[1].Value] = name.Success ? name.Groups[1].Value : "?";
            }

            string relative = "Assets" + files[f].Substring(Application.dataPath.Length).Replace('\\', '/');

            for (int i = 0; i < docs.Length; i++)
            {
                string doc = docs[i];
                if (!doc.StartsWith("114 &")) continue;
                if (!doc.Contains("m_UiScaleMode:") || !doc.Contains("m_ReferenceResolution:")) continue; // não é CanvasScaler

                int mode = ReadInt(doc, @"m_UiScaleMode:\s*(\d+)", -1);
                int match = ReadInt(doc, @"m_ScreenMatchMode:\s*(\d+)", -1);
                Match res = Regex.Match(doc, @"m_ReferenceResolution:\s*\{x:\s*([-\d.]+),\s*y:\s*([-\d.]+)\}");

                float rx = res.Success ? float.Parse(res.Groups[1].Value, CultureInfo.InvariantCulture) : 0f;
                float ry = res.Success ? float.Parse(res.Groups[2].Value, CultureInfo.InvariantCulture) : 0f;

                string goId = Regex.Match(doc, @"m_GameObject:\s*\{fileID:\s*(-?\d+)\}").Groups[1].Value;
                string goName;
                if (!names.TryGetValue(goId, out goName)) goName = "?";

                List<string> issues = new List<string>();
                if (mode != 1)
                    issues.Add(mode == 0 ? "Constant Pixel Size (não escala!)" : "UI Scale Mode = " + mode + " (esperado Scale With Screen Size)");
                else
                {
                    if (Mathf.Abs(rx - ExpectedWidth) > 0.5f || Mathf.Abs(ry - ExpectedHeight) > 0.5f)
                        issues.Add("Reference Resolution " + rx + "x" + ry + " (esperado " + ExpectedWidth + "x" + ExpectedHeight + ")");
                    if (match != 1)
                        issues.Add("Screen Match Mode = " + (match == 0 ? "Match Width Or Height" : match == 2 ? "Shrink" : match.ToString()) + " (esperado Expand)");
                }

                if (issues.Count > 0)
                    problems.Add(" - " + relative + "  ->  Canvas \"" + goName + "\": " + string.Join("; ", issues));
            }
        }
    }

    private static int ReadInt(string text, string pattern, int fallback)
    {
        Match m = Regex.Match(text, pattern);
        int value;
        return m.Success && int.TryParse(m.Groups[1].Value, out value) ? value : fallback;
    }
}
