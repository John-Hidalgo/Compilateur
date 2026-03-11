namespace AnalyseLexicale;
public class DFA
{
    public HashSet<int> States { get; } = new();
    public HashSet<char> Alphabet { get; set; } = new();
    public Dictionary<int, Dictionary<char, int>> Transitions { get; } = new();
    public int Start { get; set; }
    public HashSet<int> Accepts { get; } = new();
    public Dictionary<int, string> AcceptTags { get; } = new();
    public string AffichezInfo(string label = "DFA") =>
        $"=== {label} ===\n" +
        $"  States  : {States.Count}\n" +
        $"  Start   : {Start}\n" +
        $"  Accepts : [{string.Join(", ", Accepts.OrderBy(x => x))}]\n" +
        $"  Tags    : {{{string.Join(", ", AcceptTags.Select(kv => $"{kv.Key}={kv.Value}"))}}}";
    public string AffichezTransitions()
    {
        var lignes = new List<string>();

        foreach (var src in Transitions.Keys.OrderBy(x => x))
        {
            foreach (var kv in Transitions[src].OrderBy(k => k.Key))
            {
                char sym = kv.Key;
                int dst = kv.Value;

                lignes.Add($"{src} --{sym}--> {dst}");
            }
        }

        return string.Join(Environment.NewLine, lignes);
    }
    public bool Accepte(string input)
    {
        int etat = Start;
        foreach (char c in input)
        {
            if (!Transitions.TryGetValue(etat, out var edges))
            {
                return false;
            }
            if (!edges.TryGetValue(c, out int next))
            {
                return false;
            }
            etat = next;
        }
        return Accepts.Contains(etat);
    }
}