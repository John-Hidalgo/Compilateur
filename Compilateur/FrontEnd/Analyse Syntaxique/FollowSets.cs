namespace AnalyseSyntaxique;

public class FollowSets
{
    private readonly Grammaire grammaire;
    private readonly FirstSets first;
    private readonly Dictionary<string, HashSet<string>> follow;
    public FollowSets(Grammaire g, FirstSets p_first)
    {
        grammaire = g;
        first = p_first;
        follow = Initialisez();
        Calculez();
    }
    public IReadOnlyDictionary<string, HashSet<string>> Map => follow;
    public HashSet<string> Of(string nonTerminal) => follow[nonTerminal];
    public void Affichez()
    {
        foreach (var nt in grammaire.NonTerminals)
        {
            var content = string.Join(", ", follow[nt].OrderBy(x => x));
            Console.WriteLine($"FOLLOW({nt}) = {{{content}}}");
        }
    }
    private Dictionary<string, HashSet<string>> Initialisez()
    {
        var dict = new Dictionary<string, HashSet<string>>();

        foreach (var nt in grammaire.NonTerminals)
            dict[nt] = new HashSet<string>();

        dict[grammaire.SymboleDepart].Add(Grammaire.EOF);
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
                for (int i = 0; i < prod.Rhs.Count; i++)
                {
                    string B = prod.Rhs[i];
                    if (!grammaire.NonTerminals.Contains(B))
                        continue;

                    var beta = prod.Rhs.Skip(i + 1).ToList();
                    var firstBeta = first.OfSequence(beta);

                    foreach (var t in firstBeta.Where(x => x != Grammaire.Epsilon))
                    {
                        if (follow[B].Add(t))
                            changed = true;
                    }

                    if (beta.Count == 0 || firstBeta.Contains(Grammaire.Epsilon))
                    {
                        foreach (var t in follow[prod.Lhs])
                        {
                            if (follow[B].Add(t))
                                changed = true;
                        }
                    }
                }
            }
        } while (changed);
    }
}