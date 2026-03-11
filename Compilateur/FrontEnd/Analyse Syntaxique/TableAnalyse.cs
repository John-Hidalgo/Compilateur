namespace AnalyseSyntaxique;

public class TableAnalyse
{
    private readonly Grammaire grammaire;
    private readonly FirstSets first;
    private readonly IReadOnlyDictionary<string, HashSet<string>> followSets;
    public Dictionary<(string, string), int> Table { get; }
    public TableAnalyse(Grammaire g, FirstSets p_first, FollowSets p_follow)
    {
        grammaire = g;
        first = p_first;
        followSets = p_follow.Map;
        Table = new Dictionary<(string, string), int>();
    }
    public void Construisez()
    {
        Table.Clear();
        for (int i = 0; i < grammaire.Productions.Count; i++)
        {
            var prod = grammaire.Productions[i];
            var firstOfAlpha = first.OfSequence(prod.Rhs);
            foreach (var a in firstOfAlpha.Where(t => t != Grammaire.Epsilon))
            {
                Ajoutez(prod.Lhs, a, i);
            }
            if (firstOfAlpha.Contains(Grammaire.Epsilon))
            {
                foreach (var b in followSets[prod.Lhs])
                {
                    Ajoutez(prod.Lhs, b, i);
                }
            }
        }
    }
    private void Ajoutez(string nonTerminal, string terminal, int productionIndex)
    {
        var key = (nonTerminal, terminal);
        if (Table.ContainsKey(key))
        {
            var existing = Table[key];
            var prod1 = grammaire.Productions[existing];
            var prod2 = grammaire.Productions[productionIndex];
            throw new Exception(
                $"Conflit à M[{nonTerminal}, {terminal}]:\n" +
                $"  {prod1}\n" +
                $"  {prod2}");
        }
        Table[key] = productionIndex;
    }

    public void Affichez()
    {
        var allTerminals = grammaire.Terminals
            .Where(t => t != Grammaire.Epsilon)
            .Append(Grammaire.EOF)
            .ToList();
        Console.WriteLine("\nTable d'analyse :");
        Console.Write("Non-terminal\t");
        foreach (var t in allTerminals)
        {
            Console.Write($"{t}\t");
        }
        Console.WriteLine();
        foreach (var nt in grammaire.NonTerminals)
        {
            Console.Write($"{nt}\t\t");
            foreach (var t in allTerminals)
            {
                if (Table.TryGetValue((nt, t), out int prodIndex))
                {
                    var prod = grammaire.Productions[prodIndex];
                    Console.Write($"{prod.Lhs}→{string.Join("", prod.Rhs)}\t");
                }
                else
                {
                    Console.Write("\t");
                }
            }
            Console.WriteLine();
        }
    }
}