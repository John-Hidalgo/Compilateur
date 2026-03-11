namespace AnalyseLexicale;
public class NFA
{
    public const char Epsilon = '\0';
    public HashSet<int> Etats { get; } = new();
    public HashSet<char> Alphabet { get; } = new();
    public Dictionary<int, Dictionary<char, HashSet<int>>> Transitions { get; } = new();
    public int Start { get; set; }
    public HashSet<int> Accepts { get; } = new();
    public void AddTransition(int src, char sym, int dst)
    {
        Etats.Add(src);
        Etats.Add(dst);
        if (sym != Epsilon) Alphabet.Add(sym);
        if (!Transitions.TryGetValue(src, out var arrets))
            Transitions[src] = arrets = new();
        if (!arrets.TryGetValue(sym, out var dsts))
            arrets[sym] = dsts = new();
        dsts.Add(dst);
    }
    public HashSet<int> FermetureEpsilon(IEnumerable<int> seeds)
    {
        var ferm  = new HashSet<int>(seeds);
        var stack = new Stack<int>(ferm);
        while (stack.Count > 0)
        {
            int s = stack.Pop();
            if (Transitions.TryGetValue(s, out var arrets) && arrets.TryGetValue(Epsilon, out var cibles))
                foreach (int t in cibles)
                {
                    if (ferm.Add(t))
                    {
                        stack.Push(t);
                    }
                }
        }
        return ferm;
    }
    public HashSet<int> Move(IEnumerable<int> states, char sym)
    {
        var result = new HashSet<int>();
        foreach (int s in states)
            if (Transitions.TryGetValue(s, out var arrets) && arrets.TryGetValue(sym, out var cibles))
            {
                result.UnionWith(cibles);
            }
        return result;
    }
    public void AbsorbTransitions(NFA other)
    {
        Etats.UnionWith(other.Etats);
        Alphabet.UnionWith(other.Alphabet);
        foreach (var (src, edges) in other.Transitions)
        {
            if (!Transitions.TryGetValue(src, out var myEdges))
            {
                Transitions[src] = myEdges = new();
            }
            foreach (var (sym, dsts) in edges)
            {
                if (!myEdges.TryGetValue(sym, out var myDsts))
                    myEdges[sym] = myDsts = new();
                myDsts.UnionWith(dsts);
            }
        }
    }
    public string AffichezInformation(string label = "NFA") =>
        $"=== {label} ===\n" +
        $"  States  : {Etats.Count}\n" +
        $"  Start   : {Start}\n" +
        $"  Accepts : [{string.Join(", ", Accepts.OrderBy(x => x))}]\n" +
        $"  Alphabet: [{string.Join(", ", Alphabet.OrderBy(c => c))}]";
    public string AffichezTransitions()
    {
        var lignes = new List<string>();
        foreach (var src in Transitions.Keys.OrderBy(x => x))
        {
            foreach (var sym in Transitions[src].Keys.OrderBy(c => c))
            {
                foreach (var dst in Transitions[src][sym].OrderBy(x => x))
                {
                    string etiquette = sym == Epsilon ? "ε" : sym.ToString();
                    lignes.Add($"{src} --{etiquette}--> {dst}");
                }
            }
        }
        return string.Join(Environment.NewLine, lignes);
    }

    public bool Accepte(string input)
    {
        var courants = FermetureEpsilon(new[] { Start });
        foreach (char c in input)
        {
            var suivants = Move(courants, c);
            courants = FermetureEpsilon(suivants);

            if (courants.Count == 0)
            {
                return false;
            }
        }
        return courants.Any(s => Accepts.Contains(s));
    }
}
public struct NFADeRegex
{
    public NFA Nfa;
    public int Start;
    public int End;
    public NFADeRegex(NFA nfa, int start, int end) { Nfa = nfa; Start = start; End = end; }
}