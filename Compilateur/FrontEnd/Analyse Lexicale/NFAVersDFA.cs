namespace AnalyseLexicale;
public static class NFAVersDFA
{
    public static DFA Construisez(NFA nfa, Dictionary<int, string> acceptTags, List<string> priorityOrder)
    {
        var dfa = new DFA { Alphabet = new HashSet<char>(nfa.Alphabet) };
        var setToId = new Dictionary<EtatIDs, int>();
        int idCounter = 0;
        int GetId(IEnumerable<int> s)
        {
            var key = new EtatIDs(s);
            if (!setToId.TryGetValue(key, out int id))
            {
                setToId[key] = id = idCounter++;
            }
            return id;
        }
        string BestTag(IEnumerable<int> nfaStates)
        {
            var candidates = nfaStates.Where(s => acceptTags.ContainsKey(s)).Select(s => acceptTags[s]).ToHashSet(); 
            return priorityOrder.FirstOrDefault(t => candidates.Contains(t));
        }
        var startClosure = nfa.FermetureEpsilon(new[] { nfa.Start });
        dfa.Start = GetId(startClosure);
        var queue   = new Queue<IReadOnlySet<int>>();
        var visited = new HashSet<EtatIDs>();
        queue.Enqueue(startClosure);
        visited.Add(new EtatIDs(startClosure));
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            int curId   = GetId(current);
            dfa.States.Add(curId);
            dfa.Transitions[curId] = new();
            string tag = BestTag(current);
            if (tag != null) { dfa.Accepts.Add(curId); dfa.AcceptTags[curId] = tag; }
            foreach (char sym in nfa.Alphabet.OrderBy(c => c))
            {
                var moved = nfa.Move(current, sym);
                if (moved.Count == 0)
                {
                    continue;
                }
                var nextSet = nfa.FermetureEpsilon(moved);
                if (nextSet.Count == 0)
                {
                    continue;
                }
                int nextId = GetId(nextSet);
                dfa.Transitions[curId][sym] = nextId;
                dfa.States.Add(nextId);
                var key = new EtatIDs(nextSet);
                if (visited.Add(key))
                {
                    queue.Enqueue(nextSet);
                }
            }
        }
        return dfa;
    }
    private class EtatIDs : IEquatable<EtatIDs>
    {
        private readonly int[] sorted;
        private readonly int hash;
        public EtatIDs(IEnumerable<int> s)
        {
            sorted = s.Distinct().OrderBy(x => x).ToArray(); var h = new HashCode();
            foreach (int x in sorted)
            {
                h.Add(x);
            } 
            hash = h.ToHashCode();
        }
        public bool Equals(EtatIDs o) => o != null && sorted.SequenceEqual(o.sorted);
        public override bool Equals(object obj) => Equals(obj as EtatIDs);
        public override int GetHashCode() => hash;
    }
}