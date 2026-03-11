namespace AnalyseSyntaxique;
internal static class ExercicesTopDownTests
{
    public static void Testez()
    {
        Separateur("example du cours");
        ExempleDuCours();
        Separateur("exercice 1(a)");
        Exercice1A();
        Separateur("exercice 1(b)");
        Exercice1B();
        Separateur("exercice 1(c)");
        Exercice1C();
        Separateur("exercice 1(d)");
        Exercice1D();
        Separateur("exercice 1(e)");
        Exercice1E();
        Separateur("exercice 2");
        TesterExercice2();
    }
    private static void ExempleDuCours()
    {
        // E → T E'
        // E' → + T E' | ϵ
        // T → F T'
        // T' → * F T' | ϵ
        // F → ( E ) | id
        var terminaux = new List<string>
        {
            "+", "*", "(", ")", "id", Grammaire.EOF, Grammaire.Epsilon
        };
        var nonTerminaux = new List<string>
        {
            "E", "E'", "T", "T'", "F"
        };
        var productions = new List<Production>
        {
            new Production("E",  "T", "E'"),
            new Production("E'", "+", "T", "E'"),
            new Production("E'", Grammaire.Epsilon),
            new Production("T",  "F", "T'"),
            new Production("T'", "*", "F", "T'"),
            new Production("T'", Grammaire.Epsilon),
            new Production("F",  "(", "E", ")"),
            new Production("F",  "id")
        };
        TestezGrammaire("Exemple du cours", "E", productions, nonTerminaux, terminaux);
    }
    private static void Exercice1A()
    {
        // S → A B C
        // A → a | ϵ
        // B → b | ϵ
        // C → c | ϵ
        var terminaux = new List<string>
        {
            "a", "b", "c", Grammaire.EOF, Grammaire.Epsilon
        };
        var nonTerminaux = new List<string>
        {
            "S", "A", "B", "C"
        };
        var productions = new List<Production>
        {
            new Production("S", "A", "B", "C"),
            new Production("A", "a"),
            new Production("A", Grammaire.Epsilon),
            new Production("B", "b"),
            new Production("B", Grammaire.Epsilon),
            new Production("C", "c"),
            new Production("C", Grammaire.Epsilon)
        };
        TestezGrammaire("Exercice 1(a)", "S", productions, nonTerminaux, terminaux);
    }
    private static void Exercice1B()
    {
        // S → A B C
        // A → a A | ϵ
        // B → b B | ϵ
        // C → c C | ϵ
        var terminaux = new List<string>
        {
            "a", "b", "c", Grammaire.EOF, Grammaire.Epsilon
        };
        var nonTerminaux = new List<string>
        {
            "S", "A", "B", "C"
        };
        var productions = new List<Production>
        {
            new Production("S", "A", "B", "C"),
            new Production("A", "a", "A"),
            new Production("A", Grammaire.Epsilon),
            new Production("B", "b", "B"),
            new Production("B", Grammaire.Epsilon),
            new Production("C", "c", "C"),
            new Production("C", Grammaire.Epsilon)
        };
        TestezGrammaire("Exercice 1(b)", "S", productions, nonTerminaux, terminaux);
    }
    private static void Exercice1C()
    {
        // S → A B C
        // A → a A | c
        // B → b B | ϵ
        // C → c C | a
        var terminaux = new List<string>
        {
            "a", "b", "c", Grammaire.EOF, Grammaire.Epsilon
        };
        var nonTerminaux = new List<string>
        {
            "S", "A", "B", "C"
        };
        var productions = new List<Production>
        {
            new Production("S", "A", "B", "C"),
            new Production("A", "a", "A"),
            new Production("A", "c"),
            new Production("B", "b", "B"),
            new Production("B", Grammaire.Epsilon),
            new Production("C", "c", "C"),
            new Production("C", "a")
        };
        TestezGrammaire("Exercice 1(c)", "S", productions, nonTerminaux, terminaux);
    }
    private static void Exercice1D()
    {
        // S → A B C
        // A → a A | b
        // B → b S B | ϵ
        // C → c C | a
        var terminaux = new List<string>
        {
            "a", "b", "c", Grammaire.EOF, Grammaire.Epsilon
        };
        var nonTerminaux = new List<string>
        {
            "S", "A", "B", "C"
        };
        var productions = new List<Production>
        {
            new Production("S", "A", "B", "C"),
            new Production("A", "a", "A"),
            new Production("A", "b"),
            new Production("B", "b", "S", "B"),
            new Production("B", Grammaire.Epsilon),
            new Production("C", "c", "C"),
            new Production("C", "a")
        };
        TestezGrammaire("Exercice 1(d)", "S", productions, nonTerminaux, terminaux);
    }
    private static void Exercice1E()
    {
        // S → B C
        // A → b A | d
        // B → A B | ϵ
        // C → a S c | ϵ
        var terminaux = new List<string>
        {
            "a", "b", "c", "d", Grammaire.EOF, Grammaire.Epsilon
        };
        var nonTerminaux = new List<string>
        {
            "S", "A", "B", "C"
        };
        var productions = new List<Production>
        {
            new Production("S", "B", "C"),
            new Production("A", "b", "A"),
            new Production("A", "d"),
            new Production("B", "A", "B"),
            new Production("B", Grammaire.Epsilon),
            new Production("C", "a", "S", "c"),
            new Production("C", Grammaire.Epsilon)
        };
        TestezGrammaire("Exercice 1(e)", "S", productions, nonTerminaux, terminaux);
    }
    private static void TesterExercice2()
    {
        var terminaux = new List<string>
        {
            "id", "==", "!=", "&&", "||", Grammaire.EOF, Grammaire.Epsilon
        };
        var nonTerminaux = new List<string>
        {
            "E", "E'", "A", "A'", "O", "O'", "C", "X"
        };
        var productions = new List<Production>
        {
            new Production("E",  "C", "E'"),
            new Production("E'", "A"),
            new Production("E'", "O"),
            new Production("E'", Grammaire.Epsilon),
            new Production("A",  "&&", "C", "A'"),
            new Production("A'", "A"),
            new Production("A'", Grammaire.Epsilon),
            new Production("O",  "||", "C", "O'"),
            new Production("O'", "O"),
            new Production("O'", Grammaire.Epsilon),
            new Production("C",  "id", "X", "id"),
            new Production("X",  "=="),
            new Production("X",  "!=")
        };
        var grammaire = new Grammaire("E", productions, nonTerminaux, terminaux);
        var firstSets = new FirstSets(grammaire);
        var followSets = new FollowSets(grammaire, firstSets);
        var tableAnalyse = new TableAnalyse(grammaire, firstSets, followSets);
        firstSets.Affichez();
        followSets.Affichez();
        tableAnalyse.Construisez();
        tableAnalyse.Affichez();
        var analyseur = new AnalyseurLL1(terminaux, nonTerminaux, productions, tableAnalyse.Table, "E");
        TestezAnalyse(analyseur,"Exercice 2(a) : id == id",new List<string> { "id", "==", "id" });
        TestezAnalyse(analyseur,"Exercice 2(b) : id && id != id",new List<string> { "id", "&&", "id", "!=", "id" });
        TestezAnalyse(analyseur,"Exercice 2(c) : id == id && id != id",new List<string> { "id", "==", "id", "&&", "id", "!=", "id" });
        TestezAnalyse(analyseur,"Exercice 2(d) : id != id || id == id && id != id",new List<string> { "id", "!=", "id", "||", "id", "==", "id", "&&", "id", "!=", "id" });
        TestezAnalyse(analyseur,"Exercice 2(e) : id == id || id != id || id == id",new List<string> { "id", "==", "id", "||", "id", "!=", "id", "||", "id", "==", "id" });
    }
    private static void TestezGrammaire(string titre, string symboleDepart, List<Production> productions, List<string> nonTerminaux, List<string> terminaux)
    {
        Console.WriteLine(titre);
        Console.WriteLine();
        var grammaire = new Grammaire(symboleDepart, productions, nonTerminaux, terminaux);
        var firstSets = new FirstSets(grammaire);
        var followSets = new FollowSets(grammaire, firstSets);
        var tableAnalyse = new TableAnalyse(grammaire, firstSets, followSets);
        firstSets.Affichez();
        followSets.Affichez();
        tableAnalyse.Construisez();
        tableAnalyse.Affichez();
        Console.WriteLine();
    }
    private static void TestezAnalyse(AnalyseurLL1 analyseur, string titre, List<string> entree)
    {
        Console.WriteLine(titre);
        Console.WriteLine("Entrée : " + string.Join(" ", entree));
        analyseur.AnalysezNPP(entree);
        Console.WriteLine();
    }
    private static void Separateur(string titre)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine(titre);
        Console.WriteLine(new string('=', 70));
        Console.WriteLine();
    }
}