namespace AnalyseSyntaxique;

using System;
using System.Collections.Generic;
using System.Linq;

public partial class AnalyseurLL1
{
    private readonly List<string> terminals;
    private readonly List<string> nonTerminals;
    private readonly List<Production> productions;
    private readonly Dictionary<(string, string), int> table;
    private readonly string symboleDepart;
    public AnalyseurLL1(List<string> p_terminals, List<string> p_nonTerminals, List<Production> p_productions, Dictionary<(string, string), int> p_table, string p_SymboleDepart)
    {
        terminals = p_terminals.Where(t => t != "ϵ").ToList();
        if (!terminals.Contains("$"))
        {
            terminals.Add("$");
        }
        nonTerminals = p_nonTerminals;
        productions = p_productions;
        table = p_table;
        symboleDepart = p_SymboleDepart;
    }
    public AnalyseurLL1(Grammaire g, Dictionary<(string, string), int> p_table)
        : this(g.Terminals.ToList(), g.NonTerminals.ToList(), g.Productions.ToList(), p_table, g.SymboleDepart)
    {
    }

    public bool AnalysezNPP(List<string> inputTokens)
    {
        inputTokens = new List<string>(inputTokens);
        inputTokens.Add("$");

        Stack<string> stack = new Stack<string>();
        stack.Push("$");
        stack.Push(symboleDepart);

        int i = 0;

        while (stack.Peek() != "$")
        {
            string X = stack.Peek();
            string a = inputTokens[i];

            Console.WriteLine($"Pile: {string.Join(" ", stack.Reverse())} \t Entrée: {string.Join("", inputTokens.Skip(i))}");

            if (terminals.Contains(X) || X == "$")
            {
                if (X == a)
                {
                    stack.Pop();
                    i++;
                }
                else
                {
                    Console.WriteLine("Rejeter l'entrée");
                    return false;
                }
            }
            else if (nonTerminals.Contains(X))
            {
                if (table.TryGetValue((X, a), out int prodIndex))
                {
                    stack.Pop();
                    var prod = productions[prodIndex];

                    if (!(prod.Rhs.Count == 1 && prod.Rhs[0] == "ϵ"))
                    {
                        for (int k = prod.Rhs.Count - 1; k >= 0; k--)
                            stack.Push(prod.Rhs[k]);
                    }
                }
                else
                {
                    Console.WriteLine("Rejeter l'entrée");
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Rejeter l'entrée");
                return false;
            }
        }

        if (inputTokens[i] == "$")
        {
            Console.WriteLine("Accepter l’entrée");
            return true;
        }

        Console.WriteLine("Rejeter l'entrée");
        return false;
    }
}