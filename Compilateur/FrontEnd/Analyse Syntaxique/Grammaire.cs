namespace AnalyseSyntaxique;

public class Grammaire
{
    public const string Epsilon = "ϵ";
    public const string EOF = "$";

    public string SymboleDepart { get; }
    public IReadOnlyList<Production> Productions { get; }

    public IReadOnlyCollection<string> NonTerminals { get; }
    public IReadOnlyCollection<string> Terminals { get; }

    public Grammaire(string p_symboleDepart, IEnumerable<Production> p_productions, IEnumerable<string> p_nonTerminals, IEnumerable<string> p_terminals)
    {
        SymboleDepart = p_symboleDepart;
        Productions = p_productions.ToList();
        NonTerminals = p_nonTerminals.ToList();
        Terminals = p_terminals.ToList();
        
    }
}