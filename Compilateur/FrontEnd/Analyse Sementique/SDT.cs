namespace AnalyseSemantique;
using AnalyseSyntaxique;
public class AttributeType
{
    public HashSet<string> Inherited { get; } = new();
    public HashSet<string> Synthesized { get; } = new();
}
public class AttributeClassifier
{
    private readonly Dictionary<string, AttributeType> types = new();
    public AttributeClassifier(List<SDDProduction> productions)
    {
        foreach (var sdd in productions)
        {
            var lhs = sdd.Production.Lhs;
            var rhs = sdd.RhsSymbols;
            foreach (var rule in sdd.Rules)
            {
                string targetSymbol = rule.TargetPos == 0
                    ? lhs
                    : rhs[rule.TargetPos - 1];

                if (!types.ContainsKey(targetSymbol))
                {
                    types[targetSymbol] = new AttributeType();
                }
                if (rule.TargetPos == 0)
                {
                    types[targetSymbol].Synthesized.Add(rule.TargetAttr);
                }
                else
                {
                    types[targetSymbol].Inherited.Add(rule.TargetAttr);
                }
            }
        }
    }
    public bool IsInherited(string symbol, string attr)
        => types.TryGetValue(symbol, out var k) && k.Inherited.Contains(attr);
    public bool IsSynthesized(string symbol, string attr)
        => types.TryGetValue(symbol, out var k) && k.Synthesized.Contains(attr);
}
public class SDTEntry
{
    public string? Symbol { get; init; }
    public List<SDDRegle>? ActionBlock { get; init; }
    public bool IsAction => ActionBlock != null;
}
public class SDTProduction
{
    public string Lhs { get; }
    public List<string> RhsSymbols { get; }
    public List<SDTEntry> Rhs { get; } = new();
    public SDTProduction(string lhs, List<string> rhsSymbols)
    {
        Lhs = lhs;
        RhsSymbols = rhsSymbols;
    }
    public void Affichez()
    {
        Console.Write($"  {Lhs} → ");
        foreach (var entry in Rhs)
        {
            if (entry.IsAction)
            {
                Console.Write("{ ");
                foreach (var rule in entry.ActionBlock!)
                {
                    Console.Write($"{rule.Display(Lhs, RhsSymbols)}; ");
                }
                Console.Write("} ");
            }
            else
            {
                Console.Write($"{entry.Symbol} ");
            }
        }
        Console.WriteLine();
    }
}
public class SDT
{
    public List<SDTProduction> Productions { get; } = new();
    public SDT(List<SDDProduction> sddProductions)
    {
        foreach (var sdd in sddProductions)
        {
            Productions.Add(Traduisez(sdd));
        }
    }
    private SDTProduction Traduisez(SDDProduction sdd)
    {
        var lhs = sdd.Production.Lhs;
        var rhsSymbols = sdd.RhsSymbols.Where(s => s != "ϵ").ToList();
        var result = new SDTProduction(lhs, rhsSymbols);
        var remaining = new List<SDDRegle>(sdd.Rules);
        var processed = new HashSet<int> { 0 };
        for (int i = 1; i <= rhsSymbols.Count; i++)
        {
            var canExecute = remaining
                .Where(r => r.TargetPos == i && AllDepsProcessed(r.Expression, processed))
                .ToList();
            if (canExecute.Any())
            {
                result.Rhs.Add(new SDTEntry { ActionBlock = canExecute });
                foreach (var r in canExecute) remaining.Remove(r);
            }
            result.Rhs.Add(new SDTEntry { Symbol = rhsSymbols[i - 1] });
            processed.Add(i);
        }
        if (remaining.Any())
        {
            result.Rhs.Add(new SDTEntry { ActionBlock = remaining });
        }
        return result;
    }
    private bool AllDepsProcessed(Expression expression, HashSet<int> processed)
        => expression.References().All(r => processed.Contains(r.pos));
    public void Affichez()
    {
        foreach (var prod in Productions)
        {
            prod.Affichez();
        }
    }
}
public class Arbre
{
    private readonly Dictionary<string, object> attributes = new();
    public string Symbol { get; }
    public List<Arbre> Enfants { get; } = new();
    public Arbre(string symbol) { Symbol = symbol; }
    public object this[string attr]
    {
        get => attributes[attr];
        set => attributes[attr] = value;
    }
    public void Affichez(AttributeClassifier classifier, string indent = "", bool last = true)
    {
        string branch = indent == "" ? "" : (last ? "└── " : "├── ");
        string childIndent = indent == "" ? "" : (last ? "    " : "│   ");
        var inherited = attributes
            .Where(kv => classifier.IsInherited(Symbol, kv.Key))
            .Select(kv => $"{kv.Key}={kv.Value}");
        var synthesized = attributes
            .Where(kv => classifier.IsSynthesized(Symbol, kv.Key))
            .Select(kv => $"{kv.Key}={kv.Value}");
        var terminal = attributes
            .Where(kv => !classifier.IsInherited(Symbol, kv.Key) && !classifier.IsSynthesized(Symbol, kv.Key))
            .Select(kv => $"{kv.Key}={kv.Value}");
        string inhStr  = inherited.Any()   ? string.Join(" ", inherited)   + "  " : "";
        string synStr  = synthesized.Any() ? "  " + string.Join(" ", synthesized) : "";
        string termStr = terminal.Any()    ? "  " + string.Join(" ", terminal)    : "";
        Console.WriteLine($"{indent}{branch}{inhStr}{Symbol}{synStr}{termStr}");
        for (int i = 0; i < Enfants.Count; i++)
        {
            Enfants[i].Affichez(classifier, indent + childIndent, i == Enfants.Count - 1);
        }
    }
}