namespace AnalyseLexicale;
public static class MYT
{
    public static NFADeRegex Base(NFA nfa, char symbol)
    {
        int start = State.New(), end = State.New();
        nfa.AddTransition(start, symbol, end);
        return new NFADeRegex(nfa, start, end);
    }
    public static NFADeRegex Epsilon(NFA nfa)
    {
        int start = State.New(), end = State.New();
        nfa.AddTransition(start, NFA.Epsilon, end);
        return new NFADeRegex(nfa, start, end);
    }
    public static NFADeRegex Concatenation(NFADeRegex a, NFADeRegex b)
    {
        a.Nfa.AddTransition(a.End, NFA.Epsilon, b.Start);
        return new NFADeRegex(a.Nfa, a.Start, b.End);
    }
    public static NFADeRegex Union(NFADeRegex a, NFADeRegex b)
    {
        NFA nfa = a.Nfa;
        int newStart = State.New(), newEnd = State.New();
        nfa.AddTransition(newStart, NFA.Epsilon, a.Start);
        nfa.AddTransition(newStart, NFA.Epsilon, b.Start);
        nfa.AddTransition(a.End,   NFA.Epsilon, newEnd);
        nfa.AddTransition(b.End,   NFA.Epsilon, newEnd);
        return new NFADeRegex(nfa, newStart, newEnd);
    }
    public static NFADeRegex Star(NFADeRegex a)
    {
        NFA nfa = a.Nfa;
        int newStart = State.New(), newEnd = State.New();
        nfa.AddTransition(newStart, NFA.Epsilon, a.Start);
        nfa.AddTransition(newStart, NFA.Epsilon, newEnd);
        nfa.AddTransition(a.End,   NFA.Epsilon, a.Start);
        nfa.AddTransition(a.End,   NFA.Epsilon, newEnd);
        return new NFADeRegex(nfa, newStart, newEnd);
    }
    public static (NFA nfa, Dictionary<int, string> acceptTags) UnionMaitre(List<(string tokenName, NFADeRegex frag)> taggedFragments)
    {
        if (taggedFragments.Count == 0) throw new ArgumentException("Need's at least one NFA.");
        var acceptTags = new Dictionary<int, string>();
        foreach (var (name, frag) in taggedFragments)
            acceptTags[frag.End] = name;

        NFADeRegex combinaison = taggedFragments[0].frag;
        for (int i = 1; i < taggedFragments.Count; i++)
            combinaison = Union(combinaison, taggedFragments[i].frag);

        NFA maitre = combinaison.Nfa;
        maitre.Start = combinaison.Start;
        maitre.Accepts.Clear();
        foreach (int acc in acceptTags.Keys) maitre.Accepts.Add(acc);
        return (maitre, acceptTags);
    }
}
public class AnalyseurRegex
{
    private readonly string pattern;
    private int position;
    private readonly NFA nfa;
    public AnalyseurRegex(string pattern) { this.pattern = pattern; nfa = new NFA(); }
    public NFADeRegex Analysez()
    {
        Arbre ast = AnalysezExpression();
        Arbre lowered = VersRegexStandard.Transformez(ast);

        NFADeRegex frag = Construisez(lowered);
        nfa.Start = frag.Start;
        nfa.Accepts.Add(frag.End);
        nfa.Etats.Add(frag.Start);
        nfa.Etats.Add(frag.End);
        return frag;
    }
    private char? Suivant() => position < pattern.Length ? pattern[position] : null;
    private char Avancez() => pattern[position++];
    private Arbre AnalysezExpression()
    {
        Arbre left = AnalysezTerme();
        while (Suivant() == '|')
        {
            position++;
            Arbre right = AnalysezTerme();
            left = new Union { Gauche = left, Droite = right };
        }
        return left;
    }
    private Arbre AnalysezTerme()
    {
        Arbre? result = null;
        while (Suivant() != null && Suivant() != '|' && Suivant() != ')')
        {
            Arbre seg = AnalysezArgument();
            result = result == null ? seg : new Concatenation { Gauche = result, Droite = seg };
        }
        return result ?? new Epsilon();
    }
    private Arbre AnalysezArgument()
    {
        Arbre node = AnalysezAtomique();
        while (Suivant() is '*' or '+' or '?')
        {
            char op = Avancez();
            node = op switch
            {
                '*' => new Star { Milieu = node },
                '+' => new Plus { Milieu = node },
                '?' => new PointInterrogation  { Milieu = node },
                _ => node
            };
        }
        return node;
    }
    private Arbre AnalysezAtomique()
    {
        char? ch = Suivant();
        if (ch == '(')
        {
            position++;
            Arbre inner = AnalysezExpression();
            if (Suivant() == ')') position++;
            return inner;
        }
        if (ch == '[') return AnalysezCrochets();
        if (ch == '\\') { position++; return new Atomique { Symbol = Avancez() }; }
        if (ch == '.') { position++; return new Atomique { Symbol = '.' }; }
        if (ch != null && ch != '|' && ch != ')' && ch != '*' && ch != '+' && ch != '?')
        {
            position++;
            return new Atomique { Symbol = (char)ch };
        }
        return new Epsilon();
    }
    private Arbre AnalysezCrochets()
    {
        position++;
        var arbres = new List<Arbre>();
        while (Suivant() != ']' && Suivant() != null)
        {
            if (Suivant() == '\\') { position++; arbres.Add(new Atomique { Symbol = Avancez() }); continue; }
            char c = Avancez();
            if (Suivant() == '-' && position < pattern.Length - 1 && pattern[position + 1] != ']')
            {
                position++;
                char end = Avancez();
                arbres.Add(new ConsecutiveCharactere { From = c, To = end });
            }
            else arbres.Add(new Atomique { Symbol = c });
        }
        if (Suivant() == ']') position++;
        return new ClasseCaractere { Elements = arbres };
    }
    private NFADeRegex Construisez(Arbre arbre) => arbre switch
    {
        Atomique n => MYT.Base(nfa, n.Symbol),
        Epsilon _ => MYT.Epsilon(nfa),
        Concatenation n => MYT.Concatenation(Construisez(n.Gauche), Construisez(n.Droite)),
        Union n => MYT.Union(Construisez(n.Gauche), Construisez(n.Droite)),
        Star n => MYT.Star(Construisez(n.Milieu)),
        _ => throw new InvalidOperationException($"Unknown: {arbre.GetType()}")
    };
    public Arbre AnalysezAst()
    {
        position = 0;
        return AnalysezExpression();
    }

    public Arbre AnalysezAstStandard()
    {
        position = 0;
        Arbre ast = AnalysezExpression();
        return VersRegexStandard.Transformez(ast);
    }
}