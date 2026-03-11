namespace AnalyseLexicale;
public static class AstMytExercisesTests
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
        Console.WriteLine("MYT - Arbes des exercices");
        Console.WriteLine("====================================");
        Console.WriteLine();
        Console.WriteLine("----- Partie 1 -----");
        Console.WriteLine();
        foreach (string pattern in exercicesPartie1)
        {
            var parser = new AnalyseurRegex(pattern);
            Arbre ast = parser.AnalysezAst();
            Console.WriteLine($"Regex: {pattern}");
            Console.WriteLine(ArbreDebug.Affichez(ast));
            Console.WriteLine();
        }
        Console.WriteLine("----- Partie 2 : forme originale -----");
        Console.WriteLine();
        foreach (string pattern in exercicesPartie2)
        {
            var parser = new AnalyseurRegex(pattern);
            Arbre ast = parser.AnalysezAst();
            Console.WriteLine($"Regex: {pattern}");
            Console.WriteLine(ArbreDebug.Affichez(ast));
            Console.WriteLine();
        }
        Console.WriteLine("----- Partie 2 : forme standard -----");
        Console.WriteLine();
        foreach (string pattern in exercicesPartie2)
        {
            var parser = new AnalyseurRegex(pattern);
            Arbre astStandard = parser.AnalysezAstStandard();
            Console.WriteLine($"Regex: {pattern}");
            Console.WriteLine(ArbreDebug.Affichez(astStandard));
            Console.WriteLine();
        }
    }
}