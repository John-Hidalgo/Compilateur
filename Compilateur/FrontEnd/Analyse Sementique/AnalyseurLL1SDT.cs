namespace AnalyseSyntaxique;

using AnalyseSemantique;

public partial class AnalyseurLL1
{
    private class Entry
    {
        public string? Symbol { get; init; }
        public int RhsIndex { get; init; }
        public List<SDDRegle>? ActionBlock { get; init; }
        public Arbre? ActionLhs { get; init; }
        public Arbre[]? ActionRhs { get; init; }
        private Action? finish;
        public bool IsAction => ActionBlock != null && finish == null;
        public bool IsFinish => finish != null;
        public static Entry Sym(string sym, int rhsIndex) =>
            new() { Symbol = sym, RhsIndex = rhsIndex };
        public static Entry Act(List<SDDRegle> block, Arbre lhs, Arbre[] rhs) =>
            new() { ActionBlock = block, ActionLhs = lhs, ActionRhs = rhs };
        public static Entry Finish(Action f) =>
            new() { finish = f, ActionBlock = new() };
        public void ExecuteFinish() => finish!();
    }

    public bool AnalysezNPP(List<string> inputTokens, SDT sdt, Func<string, (string lexeme, Dictionary<string, object> attrs)> terminalAttrProvider, out Arbre finalArbre)
    {
        var tokens = new List<string>(inputTokens) { "$" };
        var stack = new Stack<Entry>();
        stack.Push(Entry.Sym("$", -1));
        stack.Push(Entry.Sym(symboleDepart, -1));
        Arbre? rootNode = null;
        var frameStack = new Stack<(Arbre lhs, Arbre[] rhs)>();
        frameStack.Push((new Arbre("__root__"), Array.Empty<Arbre>()));
        int i = 0;
        while (stack.Count > 0 && stack.Peek().Symbol != "$")
        {
            var top = stack.Peek();
            if (top.IsFinish)
            {
                stack.Pop();
                top.ExecuteFinish();
                continue;
            }
            if (top.IsAction)
            {
                stack.Pop();
                foreach (var rule in top.ActionBlock!)
                {
                    try
                    {
                        object val = rule.Expression.Calculez(top.ActionLhs!, top.ActionRhs!);
                        if (rule.TargetPos == 0)
                            top.ActionLhs![rule.TargetAttr] = val;
                        else
                            top.ActionRhs![rule.TargetPos - 1][rule.TargetAttr] = val;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"  [Semantic error] {ex.Message}");
                        finalArbre = rootNode ?? new Arbre("error");
                        return false;
                    }
                }
                continue;
            }
            string X = top.Symbol!;
            string a = tokens[i];
            if (terminals.Contains(X) || X == "$")
            {
                if (X != a)
                {
                    Console.WriteLine($"  [Parse error] Expected '{X}', got '{a}'");
                    finalArbre = rootNode ?? new Arbre("error");
                    return false;
                }
                var (lexeme, attrs) = terminalAttrProvider(a);
                var (_, curRhs) = frameStack.Peek();
                int slot = top.RhsIndex;
                if (slot >= 0 && slot < curRhs.Length)
                {
                    foreach (var kv in attrs)
                    {
                        curRhs[slot][kv.Key] = kv.Value;
                    }
                }
                stack.Pop();
                i++;
                continue;
            }
            if (nonTerminals.Contains(X))
            {
                if (!table.TryGetValue((X, a), out int prodIndex))
                {
                    Console.WriteLine($"  [Parse error] No rule for ({X}, {a})");
                    finalArbre = rootNode ?? new Arbre("error");
                    return false;
                }
                var sdtProd = sdt.Productions[prodIndex];
                int parentSlot = top.RhsIndex;
                stack.Pop();
                var grammarSymbols = sdtProd.Rhs.Where(e => !e.IsAction).Select(e => e.Symbol!).ToList();
                var (_, parentRhs) = frameStack.Peek();
                var lhsNode = (parentSlot >= 0 && parentSlot < parentRhs.Length)
                    ? parentRhs[parentSlot]
                    : new Arbre(X);
                if (rootNode == null)
                {
                    rootNode = lhsNode;
                }
                var rhsNodes = grammarSymbols.Select(s => new Arbre(s)).ToArray();
                foreach (var child in rhsNodes)
                {
                    lhsNode.Enfants.Add(child);
                }
                frameStack.Push((lhsNode, rhsNodes));
                stack.Push(Entry.Finish(() => frameStack.Pop()));
                int symIndex = grammarSymbols.Count - 1;
                for (int k = sdtProd.Rhs.Count - 1; k >= 0; k--)
                {
                    var entry = sdtProd.Rhs[k];
                    if (entry.IsAction)
                    {
                        stack.Push(Entry.Act(entry.ActionBlock!, lhsNode, rhsNodes));
                    }
                    else
                    {
                        stack.Push(Entry.Sym(entry.Symbol!, symIndex));
                        symIndex--;
                    }
                }
                continue;
            }

            Console.WriteLine($"  [Parse error] Unknown symbol '{X}'");
            finalArbre = rootNode ?? new Arbre("error");
            return false;
        }
        finalArbre = rootNode ?? new Arbre("error");
        return tokens[i] == "$";
    }
}