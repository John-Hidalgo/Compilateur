namespace AnalyseLexicale;
public static class NfaMytExercisesTests
{
    public static void Testez()
    {
        var exercicesPartie1 = new List<string>
        {
            "ab(cb)a",
            "a|b|c",
            "(c(ba)*b)*c",
            "(b|c)*(ab|ac)*",
            "a(c(bc)*|(bc)*b)a|a"
        };
        var exercicesPartie2 = new List<string>
        {
            "a+c?e*",
            "[b-d]+",
            "a?ce?[ace]"
        };
        Console.WriteLine("====================================");
        Console.WriteLine("MYT - NFA des exercices");
        Console.WriteLine("====================================");
        Console.WriteLine();
        Console.WriteLine("----- Partie 1 -----");
        Console.WriteLine();
        foreach (string pattern in exercicesPartie1)
        {
            Exercice(pattern);
        }
        Console.WriteLine("----- Partie 2 -----");
        Console.WriteLine();
        foreach (string pattern in exercicesPartie2)
        {
            Exercice(pattern);
        }
    }

    private static void Exercice(string pattern)
    {
        State.Reset();
        var parser = new AnalyseurRegex(pattern);
        NFADeRegex frag = parser.Analysez();
        Console.WriteLine($"Regex: {pattern}");
        Console.WriteLine($"Start: {frag.Start}");
        Console.WriteLine($"End:   {frag.End}");
        Console.WriteLine(frag.Nfa.AffichezTransitions());
        Console.WriteLine();
    }
}