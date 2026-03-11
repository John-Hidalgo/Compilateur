using AnalyseSemantique;
using AnalyseSyntaxique;
using System.Globalization;
using static AnalyseSemantique.Expression;

public class SemantiqueTest
{
    public static void TestNotreLangage()
    {
        var analyseur = AnalyseSemantique.NotreProductions.Creez();
        var sddProductions = AnalyseSemantique.NotreProductions.CreezSDD();
        var classifier = new AttributeClassifier(sddProductions);
        var sdt = new SDT(sddProductions);
        Console.WriteLine("\n=== SDD ===");
        foreach (var sdd in sddProductions)
        {
            sdd.Affichez();
        }
        Console.WriteLine("\n=== SDT ===");
        sdt.Affichez();
        TestezSequence(
            "Séquence 1 (acceptée)",
            new List<string> { "id", "<-", "nb", "+", "nb", "+", "nb", "#" },
            new List<(string, string)>
            {
                ("id", "monEntier"),
                ("op", "<-"),
                ("nb", "12"),
                ("op", "+"),
                ("nb", "3"),
                ("op", "+"),
                ("nb", "5"),
                ("op", "#")
            },
            analyseur,
            sdt,
            classifier
        );
        TestezSequence(
            "Séquence 2 (acceptée)",
            new List<string> { "id", "<-", "nb", "#" },
            new List<(string, string)>
            {
                ("id", "resultat"),
                ("op", "<-"),
                ("nb", "99"),
                ("op", "#")
            },
            analyseur,
            sdt,
            classifier
        );
        TestezSequence(//programme = "bobi <- 0.4 + 2.8f infeg 2.2f + 1.0f #";
            "Séquence 3 (acceptée)",
            new List<string> { "id", "<-", "nb", "+", "nb", "infeg", "nb", "#" },
            new List<(string, string)>
            {
                ("id", "monEntier"),
                ("op", "<-"),
                ("nb", "12"),
                ("op", "+"),
                ("nb", "3"),
                ("op", "infeg"),
                ("nb", "5"),
                ("op", "+"),
                ("nb", "6"),
                ("op", "#")
            },
            analyseur,
            sdt,
            classifier
        );
        TestezSequence(
            "Séquence 4 (rejetée)",
            new List<string> { "id", "<-", "nb", "+", "#" },
            new List<(string, string)>
            {
                ("id", "a"),
                ("op", "<-"),
                ("nb", "12"),
                ("op", "+"),
                ("op", "#")
            },
            analyseur,
            sdt,
            classifier
        );
        TestezSequence(
            "Séquence 5 (rejetée)",
            new List<string> { "nb", "<-", "nb", "#" },
            new List<(string, string)>
            {
                ("nb", "12"),
                ("op", "<-"),
                ("nb", "7"),
                ("op", "#")
            },
            analyseur,
            sdt,
            classifier
        );
    }

    private static void TestezSequence(string titre, List<string> tokens, List<(string, string)> tokenStream, AnalyseurLL1 analyseur, SDT sdt, AttributeClassifier classifier)
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine(titre);
        Console.WriteLine("====================================");
        Console.WriteLine("Tokens: " + string.Join(", ", tokens));
        Console.Write("Token stream: ");
        foreach (var token in tokenStream)
        {
            Console.Write($"({token.Item1}, {token.Item2})");
        }
        Console.WriteLine();

        int pos = 0;

        (string lexeme, Dictionary<string, object> attrs) TermAttrs(string tokenType)
        {
            string lexeme = tokenStream[pos].Item2;
            var attrs = new Dictionary<string, object>();

            if (tokenType == "nb")
            {
                attrs["d"] = float.Parse(lexeme.TrimEnd('f'), CultureInfo.InvariantCulture);
            }

            pos++;
            return (lexeme, attrs);
        }
        Console.WriteLine("\n=== NPP ===");
        analyseur.AnalysezNPP(tokens);
        pos = 0;
        bool ok = analyseur.AnalysezNPP(tokens, sdt, TermAttrs, out var root);
        Console.WriteLine($"\nParse result: {ok}");
        if (ok)
        {
            Console.WriteLine("\n=== Arbre ===");
            root.Affichez(classifier);
        }
    }
}

public static class Exercice1d
{
    public static List<SDDProduction> CreateSDD()
    {
        var prod1 = new SDDConstructeur("S", "A", "B")
            .Regle(1, "x", Const(-1))
            .Regle(2, "x", Sub(Const(1), Attribute(1, "y")))
            .Regle(0, "z", Mul(Attribute(1, "y"), Attribute(2, "y")))
            .Construisez();
        var prod2 = new SDDConstructeur("A", "a", "B")
            .Regle(2, "x", Sub(Attribute(0, "x"), Attribute(1, "z")))
            .Regle(0, "y", Sub(Add(Attribute(0, "x"), Attribute(1, "z")), Attribute(2, "y")))
            .Construisez();
        var prod3 = new SDDConstructeur("A", "b")
            .Regle(0, "y", Mul(Attribute(0, "x"), Attribute(1, "z")))
            .Construisez();
        var prod4 = new SDDConstructeur("B", "b", "A")
            .Regle(2, "x", Add(Attribute(0, "x"), Attribute(1, "z")))
            .Regle(0, "y", Add(Sub(Attribute(0, "x"), Attribute(1, "z")), Attribute(2, "y")))
            .Construisez();
        var prod5 = new SDDConstructeur("B", "a")
            .Regle(0, "y", Mul(Attribute(0, "x"), Attribute(1, "z")))
            .Construisez();
        return new List<SDDProduction> { prod1, prod2, prod3, prod4, prod5 };
    }
    public static void ExerciceTraduction()
    {
        Console.WriteLine("=== LANGUAGE 3: Exercise 3b — aabb ===\n");
        string input = "aabb";
        var testTokens = new List<string>{"a","a","b","b"};
        var terminals    = new List<string> { "a", "b" };
        var nonTerminals = new List<string> { "S", "A", "B" };
        var productions  = new List<Production>
        {
            new Production("S", "A", "B"),
            new Production("A", "a", "B"),
            new Production("A", "b"),
            new Production("B", "b", "A"),
            new Production("B", "a")
        };
        var grammaire    = new Grammaire("S", productions, nonTerminals, terminals);
        var firstSets    = new FirstSets(grammaire);
        var followSets   = new FollowSets(grammaire, firstSets);
        var tableAnalyse = new TableAnalyse(grammaire, firstSets, followSets);
        tableAnalyse.Construisez();
        tableAnalyse.Affichez();
        
        var sddProductions = Exercice1d.CreateSDD();
        var classifier = new AttributeClassifier(sddProductions);
        Console.WriteLine("\n=== SDD ===");
        foreach (var sdd in sddProductions)
        {
            sdd.Affichez();
        }
        var sdt = new SDT(sddProductions);
        Console.WriteLine("\n=== SDT ===");
        sdt.Affichez();
        (string lexeme, Dictionary<string, object> attrs) TermAttrs(string tokenType)
        {
            var attrs = new Dictionary<string, object>();
            if (tokenType == "a") attrs["z"] = 2;
            if (tokenType == "b") attrs["z"] = 3;
            return (tokenType, attrs);
        }
        var analyseur = new AnalyseurLL1(terminals, nonTerminals, productions, tableAnalyse.Table, "S");
        Console.WriteLine("\n=== NPP ===");
        bool ok = analyseur.AnalysezNPP(testTokens, sdt, TermAttrs, out var root);
        Console.WriteLine($"\nParse result: {ok}");
        if (ok)
        {
            Console.WriteLine("\n=== Arbre ===");
            root.Affichez(classifier);
        }
    }
}