using System.Text;
namespace AnalyseLexicale;
public static class Minimization
{
    public static DFA Minimisez(DFA dfa)
    {
        var alphabet = dfa.Alphabet.ToList();
        var tagGroups = new Dictionary<string, HashSet<int>>();
        var nonAccept = new HashSet<int>();
        foreach (int s in dfa.States)
        {
            if (dfa.Accepts.Contains(s))
            {
                string tag = dfa.AcceptTags[s];
                if (!tagGroups.TryGetValue(tag, out var g))
                {
                    tagGroups[tag] = g = new();
                }
                g.Add(s);
            }
            else
            {
                nonAccept.Add(s);
            }
        }
        var partitions = new List<HashSet<int>>();
        if (nonAccept.Count > 0)
        {
            partitions.Add(nonAccept);
        }
        partitions.AddRange(tagGroups.Values);
        Dictionary<int, int> StateToPartition()
        {
            var sp = new Dictionary<int, int>();
            for (int i = 0; i < partitions.Count; i++)
            {
                foreach (int s in partitions[i])
                {
                    sp[s] = i;
                }
            }
            return sp;
        }
        bool changed = true;
        while (changed)
        {
            changed = false;
            var sp = StateToPartition();
            var next = new List<HashSet<int>>();
            foreach (var part in partitions)
            {
                var groups = new Dictionary<string, HashSet<int>>();
                foreach (int s in part)
                {
                    var sig = new StringBuilder();
                    foreach (char sym in alphabet)
                    {
                        int dest = -1;
                        if (dfa.Transitions.TryGetValue(s, out var edges) && edges.TryGetValue(sym, out int d))
                        {
                            dest = sp.GetValueOrDefault(d, -1);
                        }
                        sig.Append(dest).Append(',');
                    }
                    string key = sig.ToString();
                    if (!groups.TryGetValue(key, out var g))
                    {
                        groups[key] = g = new();
                    }
                    g.Add(s);
                }
                if (groups.Count > 1)
                {
                    changed = true;
                }
                next.AddRange(groups.Values);
            }
            partitions = next;
        }
        var sp2 = StateToPartition();
        var compactId = new Dictionary<int, int>();
        int nextId = 0;
        foreach (int i in sp2.Values.Distinct().OrderBy(x => x))
        {
            compactId[i] = nextId++;
        }
        int PID(int state)
        {
            return compactId[sp2[state]];
        }
        var mdfa = new DFA
        {
            Alphabet = new HashSet<char>(dfa.Alphabet)
        };
        mdfa.Start = PID(dfa.Start);
        foreach (var part in partitions)
        {
            int rep = part.Min();
            int newId = PID(rep);
            mdfa.States.Add(newId);
            mdfa.Transitions[newId] = new();
            if (dfa.Transitions.TryGetValue(rep, out var edges))
            {
                foreach (var (sym, dst) in edges)
                {
                    mdfa.Transitions[newId][sym] = PID(dst);
                }
            }
            if (dfa.Accepts.Contains(rep))
            {
                mdfa.Accepts.Add(newId);
                mdfa.AcceptTags[newId] = dfa.AcceptTags[rep];
            }
        }
        return mdfa;
    }
}