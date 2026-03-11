namespace AnalyseLexicale;
public static class MinimisationExercisesTests
{
    public static void Testez()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("Exercices minimisation DFA");
        Console.WriteLine("====================================");
        Console.WriteLine();
        Exercice("Exercice (a)", ConstruisezA());
        Exercice("Exercice (b)", ConstruisezB());
        Exercice("Exercice (c)", ConstruisezC());
        Exercice("Exercice (d)", ConstruisezD());
        Exercice("Exercice (e)", ConstruisezE());
    }

    private static void Exercice(string titre, DFA dfa)
    {
        Console.WriteLine($"----- {titre} -----");
        Console.WriteLine();
        Console.WriteLine("DFA original");
        Console.WriteLine(dfa.AffichezInfo());
        Console.WriteLine(dfa.AffichezTransitions());
        Console.WriteLine();
        DFA minimise = Minimization.Minimisez(dfa);
        Console.WriteLine("DFA minimisé");
        Console.WriteLine(minimise.AffichezInfo());
        Console.WriteLine(minimise.AffichezTransitions());
        Console.WriteLine();
        Console.WriteLine("Tests d'acceptation");
        string[] tests =
        {
            "",
            "a",
            "b",
            "aa",
            "ab",
            "ba",
            "bb",
            "aba",
            "abb",
            "baa",
            "bbb"
        };
        foreach (string mot in tests)
        {
            bool avant = dfa.Accepte(mot);
            bool apres = minimise.Accepte(mot);
            Console.WriteLine($"  \"{mot}\" -> avant={avant}, après={apres}, {(avant == apres ? "OK" : "FAIL")}");
        }
        Console.WriteLine();
    }
    private static DFA ConstruisezA()
    {
        var dfa = NouveauDfa(new[] { "A", "B", "C" }, "A", new[] { "C" });
        Ajoutez(dfa, "A", 'a', "B");
        Ajoutez(dfa, "A", 'b', "C");
        Ajoutez(dfa, "B", 'a', "B");
        Ajoutez(dfa, "B", 'b', "C");
        Ajoutez(dfa, "C", 'a', "A");
        Ajoutez(dfa, "C", 'b', "A");
        return dfa;
    }
    private static DFA ConstruisezB()
    {
        var dfa = NouveauDfa(new[] { "A", "B", "C", "D", "E", "F" }, "A", new[] { "B", "C", "E" });
        Ajoutez(dfa, "A", 'a', "D");
        Ajoutez(dfa, "A", 'b', "B");
        Ajoutez(dfa, "B", 'a', "C");
        Ajoutez(dfa, "B", 'b', "F");
        Ajoutez(dfa, "C", 'a', "C");
        Ajoutez(dfa, "C", 'b', "F");
        Ajoutez(dfa, "D", 'a', "A");
        Ajoutez(dfa, "D", 'b', "E");
        Ajoutez(dfa, "E", 'a', "C");
        Ajoutez(dfa, "E", 'b', "F");
        Ajoutez(dfa, "F", 'a', "F");
        Ajoutez(dfa, "F", 'b', "F");
        return dfa;
    }
    private static DFA ConstruisezC()
    {
        var dfa = NouveauDfa(new[] { "A", "B", "C", "D", "E" }, "A", new[] { "E" });
        Ajoutez(dfa, "A", 'a', "B");
        Ajoutez(dfa, "A", 'b', "C");
        Ajoutez(dfa, "B", 'a', "D");
        Ajoutez(dfa, "B", 'b', "C");
        Ajoutez(dfa, "C", 'a', "D");
        Ajoutez(dfa, "C", 'b', "C");
        Ajoutez(dfa, "D", 'a', "A");
        Ajoutez(dfa, "D", 'b', "E");
        Ajoutez(dfa, "E", 'a', "A");
        Ajoutez(dfa, "E", 'b', "D");
        return dfa;
    }
    private static DFA ConstruisezD()
    {
        var dfa = NouveauDfa(
            new[] { "A", "B", "C", "D", "E", "F", "G", "H", "I" },
            "A",
            new[] { "C", "G" }
        );
        Ajoutez(dfa, "A", 'a', "D");
        Ajoutez(dfa, "A", 'b', "D");
        Ajoutez(dfa, "B", 'a', "A");
        Ajoutez(dfa, "B", 'b', "E");
        Ajoutez(dfa, "C", 'a', "B");
        Ajoutez(dfa, "C", 'b', "B");
        Ajoutez(dfa, "D", 'a', "G");
        Ajoutez(dfa, "D", 'b', "E");
        Ajoutez(dfa, "E", 'a', "G");
        Ajoutez(dfa, "E", 'b', "C");
        Ajoutez(dfa, "F", 'a', "C");
        Ajoutez(dfa, "F", 'b', "E");
        Ajoutez(dfa, "G", 'a', "H");
        Ajoutez(dfa, "G", 'b', "H");
        Ajoutez(dfa, "H", 'a', "I");
        Ajoutez(dfa, "H", 'b', "E");
        Ajoutez(dfa, "I", 'a', "F");
        Ajoutez(dfa, "I", 'b', "F");
        return dfa;
    }

    private static DFA ConstruisezE()
    {
        var dfa = NouveauDfa(
            new[] { "A", "B", "C", "D", "E", "F", "G" },
            "A",
            new[] { "A", "G" }
        );
        Ajoutez(dfa, "A", 'a', "C");
        Ajoutez(dfa, "A", 'b', "G");
        Ajoutez(dfa, "B", 'a', "A");
        Ajoutez(dfa, "B", 'b', "E");
        Ajoutez(dfa, "C", 'a', "D");
        Ajoutez(dfa, "C", 'b', "F");
        Ajoutez(dfa, "D", 'a', "B");
        Ajoutez(dfa, "D", 'b', "F");
        Ajoutez(dfa, "E", 'a', "B");
        Ajoutez(dfa, "E", 'b', "D");
        Ajoutez(dfa, "F", 'a', "C");
        Ajoutez(dfa, "F", 'b', "G");
        Ajoutez(dfa, "G", 'a', "A");
        Ajoutez(dfa, "G", 'b', "E");
        return dfa;
    }

    private static DFA NouveauDfa(IEnumerable<string> etats, string start, IEnumerable<string> accepts)
    {
        var dfa = new DFA();
        dfa.Alphabet.Add('a');
        dfa.Alphabet.Add('b');
        foreach (string etat in etats)
        {
            int id = Id(etat);
            dfa.States.Add(id);
            dfa.Transitions[id] = new();
        }
        dfa.Start = Id(start);
        foreach (string etat in accepts)
        {
            dfa.Accepts.Add(Id(etat));
            dfa.AcceptTags[Id(etat)] = "accept";
        }
        return dfa;
    }
    private static void Ajoutez(DFA dfa, string src, char sym, string dst)
    {
        dfa.Transitions[Id(src)][sym] = Id(dst);
    }
    private static int Id(string nom)
    {
        return nom[0] - 'A';
    }
}