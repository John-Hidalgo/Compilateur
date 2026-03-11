namespace AnalyseSyntaxique;

public class FirstSets
{
    private readonly Grammaire grammaire;
    private readonly Dictionary<string, HashSet<string>> first;
    public FirstSets(Grammaire g)
    {
        grammaire = g;
        first = Initialisez();
        Calculez();
    }
    public IReadOnlyDictionary<string, HashSet<string>> Map => first;
    public HashSet<string> Of(string symbol) => first[symbol];
    public HashSet<string> OfSequence(List<string> sequence)
    {
        var result = new HashSet<string>();
        if (sequence.Count == 0 || sequence[0] == Grammaire.Epsilon)
        {
            result.Add(Grammaire.Epsilon);
            return result;
        }
        foreach (var symbol in sequence)
        {
            var symbolFirst = first[symbol];
            result.UnionWith(symbolFirst.Where(s => s != Grammaire.Epsilon));
            if (!symbolFirst.Contains(Grammaire.Epsilon))
            {
                return result;
            }
        }
        result.Add(Grammaire.Epsilon);
        return result;
    }

    public void Affichez()
    {
        foreach (var nt in grammaire.NonTerminals)
        {
            var content = string.Join(", ", first[nt].OrderBy(x => x));
            Console.WriteLine($"FIRST({nt}) = {{{content}}}");
        }
    }
    private Dictionary<string, HashSet<string>> Initialisez()
    {
        var dict = new Dictionary<string, HashSet<string>>();
        foreach (var terminal in grammaire.Terminals)
        {
            dict[terminal] = new HashSet<string> { terminal };
        }
        dict[Grammaire.Epsilon] = new HashSet<string> { Grammaire.Epsilon };
        foreach (var nonTerminal in grammaire.NonTerminals)
        {
            dict[nonTerminal] = new HashSet<string>();
        }
        return dict;
    }
    private void Calculez()
    {
        bool changed;
        do
        {
            changed = false;

            foreach (var prod in grammaire.Productions)
            {
                var rhsFirst = OfSequence(prod.Rhs);

                foreach (var symbol in rhsFirst)
                {
                    if (first[prod.Lhs].Add(symbol))
                        changed = true;
                }
            }
        } while (changed);
    }
}