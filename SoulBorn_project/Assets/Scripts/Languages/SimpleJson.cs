using System.Collections.Generic;
using System.Text;

// Conversor simples de Dictionary<string,string> para JSON e vice-versa.
// Não usa bibliotecas externas, evita dependências.
public static class SimpleJson
{
    public static string Serialize(Dictionary<string, string> dict)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("{\n");
        int i = 0;
        foreach (var kvp in dict)
        {
            sb.Append("  \"").Append(Escape(kvp.Key)).Append("\": \"").Append(Escape(kvp.Value)).Append("\"");
            i++;
            if (i < dict.Count) sb.Append(",");
            sb.Append("\n");
        }
        sb.Append("}");
        return sb.ToString();
    }

    public static Dictionary<string, string> Deserialize(string json)
    {
        Dictionary<string, string> result = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(json)) return result;

        int i = 0;
        SkipWhitespace(json, ref i);
        if (i >= json.Length || json[i] != '{') return result;
        i++;

        while (i < json.Length)
        {
            SkipWhitespace(json, ref i);
            if (i >= json.Length || json[i] == '}') break;

            string key = ReadString(json, ref i);
            SkipWhitespace(json, ref i);
            if (i < json.Length && json[i] == ':') i++;
            SkipWhitespace(json, ref i);
            string value = ReadString(json, ref i);

            result[key] = value;

            SkipWhitespace(json, ref i);
            if (i < json.Length && json[i] == ',') i++;
        }

        return result;
    }

    private static void SkipWhitespace(string s, ref int i)
    {
        while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
    }

    private static string ReadString(string s, ref int i)
    {
        if (i >= s.Length || s[i] != '"') return "";
        i++;
        StringBuilder sb = new StringBuilder();
        while (i < s.Length && s[i] != '"')
        {
            if (s[i] == '\\' && i + 1 < s.Length)
            {
                i++;
                switch (s[i])
                {
                    case 'n': sb.Append('\n'); break;
                    case 't': sb.Append('\t'); break;
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    default: sb.Append(s[i]); break;
                }
            }
            else
            {
                sb.Append(s[i]);
            }
            i++;
        }
        i++; // pula a aspas final
        return sb.ToString();
    }

    private static string Escape(string s)
    {
        return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");
    }
}
