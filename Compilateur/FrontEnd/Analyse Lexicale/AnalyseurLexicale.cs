namespace AnalyseLexicale;
public static class AnalyseurLexicale
{
    public static Tokenizer Construisez(List<(string name, string pattern)> taggedPatterns)
    {
        var (masterNfa, acceptTags, priorityOrder) = NFAMaitre.Contruisez(taggedPatterns);
        DFA dfa  = NFAVersDFA.Construisez(masterNfa, acceptTags, priorityOrder);
        Console.WriteLine(dfa.AffichezInfo());
        DFA mdfa = Minimization.Minimisez(dfa);
        Console.WriteLine(mdfa.AffichezInfo());
        return new Tokenizer(mdfa);
    }
    public static NFA ConstruisezNfa(List<(string name, string pattern)> taggedPatterns)
    {
        var (masterNfa, _, _) = NFAMaitre.Contruisez(taggedPatterns);
        return masterNfa;
    }
    public static DFA ConstruisezDfa(List<(string name, string pattern)> taggedPatterns)
    {
        var (masterNfa, acceptTags, priorityOrder) = NFAMaitre.Contruisez(taggedPatterns);
        return NFAVersDFA.Construisez(masterNfa, acceptTags, priorityOrder);
    }
    public static DFA ConstruisezDfaMinimise(List<(string name, string pattern)> taggedPatterns)
    {
        var (masterNfa, acceptTags, priorityOrder) = NFAMaitre.Contruisez(taggedPatterns);
        DFA dfa = NFAVersDFA.Construisez(masterNfa, acceptTags, priorityOrder);
        return Minimization.Minimisez(dfa);
    }
}