namespace AnalyseLexicale;
public static class NFAMaitre
{
    public static (NFA maitreNFA, Dictionary<int, string> acceptTags, List<string> priorityOrder) Contruisez(List<(string name, string pattern)> taggedPatterns)
    {
        var sharedNfa = new NFA();
        var taggedFragments = new List<(string name, NFADeRegex frag)>();
        var priorityOrder= taggedPatterns.Select(t => t.name).ToList();
        foreach (var (name, pattern) in taggedPatterns)
        {
            var parser = new AnalyseurRegex(pattern);
            NFADeRegex frag = parser.Analysez();
            sharedNfa.AbsorbTransitions(frag.Nfa);
            var sharedFrag  = new NFADeRegex(sharedNfa, frag.Start, frag.End);
            taggedFragments.Add((name, sharedFrag));
        }
        var (masterNfa, acceptTags) = MYT.UnionMaitre(taggedFragments);
        return (masterNfa, acceptTags, priorityOrder);
    }
}