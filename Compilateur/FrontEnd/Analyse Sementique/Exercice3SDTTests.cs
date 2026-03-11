namespace AnalyseSemantique;
using AnalyseSyntaxique;
using static AnalyseSemantique.Expression;
internal static class Exercice3SDTTests
{
    public static void Test()
    {
        var analyseur = CreezAnalyseur();
        var sdd = CreezSDD();
        var sdt = new SDT(sdd);
        var classifier = new AttributeClassifier(sdd);
        Console.WriteLine("====================================");
        Console.WriteLine("Exercice 3 - Traduction");
        Console.WriteLine("====================================");
        Console.WriteLine();
        Console.WriteLine("SDD");
        foreach (var prod in sdd)
        {
            prod.Affichez();
        }
        Console.WriteLine();
        Console.WriteLine("SDT");
        sdt.Affichez();
        Console.WriteLine();
        TestezSequence(
            analyseur,
            sdt,
            classifier,
            "3(a) : b a",
            new List<string> { "b", "a" },
            -24);
        TestezSequence(
            analyseur,
            sdt,
            classifier,
            "3(b) : a a b b",
            new List<string> { "a", "a", "b", "b" },
            -126);
        TestezSequence(
            analyseur,
            sdt,
            classifier,
            "3(c) : a b b b a a",
            new List<string> { "a", "b", "b", "b", "a", "a" },
            0);
    }
    private static AnalyseurLL1 CreezAnalyseur()
    {
        var terminals = new List<string> { "a", "b", "$" };
        var nonTerminals = new List<string> { "S", "A", "B" };
        var productions = new List<Production>
        {
            new Production("S", "A", "B"),
            new Production("A", "a", "B"),
            new Production("A", "b"),
            new Production("B", "b", "A"),
            new Production("B", "a")
        };
        var grammaire = new Grammaire("S", productions, nonTerminals, terminals);
        var firstSets = new FirstSets(grammaire);
        var followSets = new FollowSets(grammaire, firstSets);
        var tableAnalyse = new TableAnalyse(grammaire, firstSets, followSets);
        tableAnalyse.Construisez();
        Console.WriteLine("Table d'analyse");
        tableAnalyse.Affichez();
        Console.WriteLine();
        return new AnalyseurLL1(terminals, nonTerminals, productions, tableAnalyse.Table, "S");
    }
    private static List<SDDProduction> CreezSDD()
    {
        // (1) S → A B
        //     A.x = -1
        //     B.x = 1 - A.y
        //     S.z = A.y * B.y
        var prod1 = new SDDConstructeur("S", "A", "B")
            .Regle(1, "x", Const(-1))
            .Regle(2, "x", Sub(Const(1), Attribute(1, "y")))
            .Regle(0, "z", Mul(Attribute(1, "y"), Attribute(2, "y")))
            .Construisez();
        // (2) A → a B
        //     B.x = A.x - a.z
        //     A.y = A.x + a.z - B.y
        var prod2 = new SDDConstructeur("A", "a", "B")
            .Regle(2, "x", Sub(Attribute(0, "x"), Attribute(1, "z")))
            .Regle(0, "y", Sub(Add(Attribute(0, "x"), Attribute(1, "z")), Attribute(2, "y")))
            .Construisez();
        // (3) A → b
        //     A.y = A.x * b.z
        var prod3 = new SDDConstructeur("A", "b")
            .Regle(0, "y", Mul(Attribute(0, "x"), Attribute(1, "z")))
            .Construisez();
        // (4) B → b A
        //     A.x = B.x + b.z
        //     B.y = B.x - b.z + A.y
        var prod4 = new SDDConstructeur("B", "b", "A")
            .Regle(2, "x", Add(Attribute(0, "x"), Attribute(1, "z")))
            .Regle(0, "y", Add(Sub(Attribute(0, "x"), Attribute(1, "z")), Attribute(2, "y")))
            .Construisez();
        // (5) B → a
        //     B.y = B.x * a.z
        var prod5 = new SDDConstructeur("B", "a")
            .Regle(0, "y", Mul(Attribute(0, "x"), Attribute(1, "z")))
            .Construisez();
        return new List<SDDProduction> { prod1, prod2, prod3, prod4, prod5 };
    }
    private static void TestezSequence(AnalyseurLL1 analyseur, SDT sdt, AttributeClassifier classifier, string titre, List<string> tokens, int valeurAttendue)
    {
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine(titre);
        Console.WriteLine("Entrée : " + string.Join(" ", tokens));
        Console.WriteLine();
        bool ok = analyseur.AnalysezNPP(tokens, sdt, DefinnissezAttributsTerminal, out Arbre arbre);
        if (!ok)
        {
            Console.WriteLine("Échec de l'analyse.");
            Console.WriteLine();
            return;
        }
        int valeurObtenue = (int)arbre["z"];
        Console.WriteLine($"S.z attendu : {valeurAttendue}");
        Console.WriteLine($"S.z obtenu  : {valeurObtenue}");
        Console.WriteLine(valeurObtenue == valeurAttendue ? "OK" : "ERREUR");
        Console.WriteLine();
        arbre.Affichez(classifier);
        Console.WriteLine();
    }
    private static (string lexeme, Dictionary<string, object> attrs) DefinnissezAttributsTerminal(string token)
    {
        var attrs = new Dictionary<string, object>();
        if (token == "a")
        {
            attrs["z"] = 2;
        }
        if (token == "b")
        {
            attrs["z"] = 3;
        }
        return (token, attrs);
    }
}