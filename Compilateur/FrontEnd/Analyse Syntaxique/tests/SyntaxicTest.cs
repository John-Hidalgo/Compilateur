using AnalyseSyntaxique;
using AnalyseSemantique;

internal class SyntaxicTest
{
    public static void TestNotreLangage()
    {
        AnalyseurLL1 analyseur = AnalyseSyntaxique.NotreProductions.Creez();
        List<List<string>> acceptes =
        [
            ["id", "<-", "nb", "+", "nb", "sup", "nb", "#"],
            ["id", "<-", "nb", "infeg", "nb", "#"],
            ["id", "<-", "nb", "+", "nb", "supeg", "nb", "+", "nb", "#"],
        ];
        List<List<string>> rejetes =
        [
            ["id", "<-", "nb", "+", "nb", "infeg", "nb", "+", "nb", "inf", "nb", "#"],
            ["id", "<-", "nb", "+", "#"],
            ["nb", "<-", "nb", "#"]
        ];
        Console.WriteLine("====================================");
        Console.WriteLine("Séquences acceptées");
        Console.WriteLine("====================================");
        foreach (var sequence in acceptes)
        {
            Console.WriteLine("Test : " + string.Join(" ", sequence));
            analyseur.AnalysezNPP(sequence);
            Console.WriteLine();
        }
        Console.WriteLine("====================================");
        Console.WriteLine("Séquences rejetées");
        Console.WriteLine("====================================");
        foreach (var sequence in rejetes)
        {
            Console.WriteLine("Test : " + string.Join(" ", sequence));
            analyseur.AnalysezNPP(sequence);
            Console.WriteLine();
        }
    }
}