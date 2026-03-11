namespace AnalyseSyntaxique;

public class Production
{
    public string Lhs { get; }
    public List<string> Rhs { get; }
    public Production(string lhs, List<string> rhs)
    {
        Lhs = lhs;
        Rhs = rhs;
    }
    public Production(string lhs, params string[] rhs)
    {
        Lhs = lhs;
        Rhs = rhs.ToList();
    }
    public override string ToString()
    {
        return $"{Lhs} → {string.Join(" ", Rhs)}";
    }
}