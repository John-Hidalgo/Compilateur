namespace AnalyseSemantique;
using AnalyseSyntaxique;
using static AnalyseSemantique.Expression;

public static class NotreProductions
{
    public static AnalyseurLL1 Creez()
    {
        var terminals = new List<string> { "<-", "id", "+", "inf", "infeg","sup","supeg", "nb", "#" };
        var nonTerminals = new List<string> { "S", "E", "E'", "T", "F", "A", "A'" };
        var productions  = new List<Production>
        {
            new Production("S",  "id", "<-", "A", "#"),
            new Production("E",  "T", "E'"),
            new Production("E'", "+", "T", "E'"),
            new Production("E'", "ϵ"),
            new Production("T",  "F"),
            new Production("F",  "nb"),
            new Production("F",  "id"),
            new Production("A", "E", "A'"),
            new Production("A'", "inf", "E"),
            new Production("A'", "infeg", "E"),
            new Production("A'", "sup", "E"),
            new Production("A'", "supeg", "E"),
            new Production("A'", "ϵ"),
        };
        var grammaire = new Grammaire("S", productions, nonTerminals, terminals);
        var firstSets = new FirstSets(grammaire);
        var followSets = new FollowSets(grammaire, firstSets);
        var tableAnalyse = new TableAnalyse(grammaire, firstSets, followSets);
        tableAnalyse.Construisez();
        tableAnalyse.Affichez();
        var analyseur = new AnalyseurLL1(terminals, nonTerminals, productions, tableAnalyse.Table, "S");
        return analyseur;
    }
    public static List<SDDProduction> CreezSDD()
    {
        var prod1 = new SDDConstructeur("S", "id", "<-", "A", "#")
            .Regle(0, "z", Attribute(3, "val"))
            .Construisez();
        var prod2 = new SDDConstructeur("E", "T", "E'")
            .Regle(2, "inh", Attribute(1, "val"))
            .Regle(0, "val", Attribute(2, "syn"))
            .Construisez();
        var prod3 = new SDDConstructeur("E'", "+", "T", "E'")
            .Regle(3, "inh", Add(Attribute(0, "inh"), Attribute(2, "val")))
            .Regle(0, "syn", Attribute(3, "syn"))
            .Construisez();
        var prod4 = new SDDConstructeur("E'", "ϵ")
            .Regle(0, "syn", Attribute(0, "inh"))
            .Construisez();
        var prod5 = new SDDConstructeur("T", "F")
            .Regle(0, "val", Attribute(1, "val"))
            .Construisez();
        var prod6 = new SDDConstructeur("F", "nb")
            .Regle(0, "val", Attribute(1, "d"))
            .Construisez();
        var prod7 = new SDDConstructeur("F", "id")
            .Regle(0, "val", Attribute(1, "val"))
            .Construisez();
        var prod8 = new SDDConstructeur("A", "E", "A'")
            .Regle(2, "inh", Attribute(1, "val"))
            .Regle(0, "val", Attribute(2, "syn"))
            .Construisez();
        var prod9 = new SDDConstructeur("A'", "inf", "E")
            .Regle(0, "syn", Ppetit(Attribute(0, "inh"), Attribute(2, "val")))
            .Construisez();
        var prod11 = new SDDConstructeur("A'", "infeg", "E")
            .Regle(0, "syn", PpetitEQ(Attribute(0, "inh"), Attribute(2, "val")))
            .Construisez();
        var prod12 = new SDDConstructeur("A'", "sup", "E")
            .Regle(0, "syn", Pgr(Attribute(0, "inh"), Attribute(2, "val")))
            .Construisez();
        var prod13 = new SDDConstructeur("A'", "supeg", "E")
            .Regle(0, "syn", PgrEQ(Attribute(0, "inh"), Attribute(2, "val")))
            .Construisez();
        var prod10 = new SDDConstructeur("A'", "ϵ")
            .Regle(0, "syn", Attribute(0, "inh"))
            .Construisez();


        return new List<SDDProduction> {
            prod1, prod2, prod3, prod4, prod5, prod6, prod7, prod8,
            prod9,
            prod11, prod12, prod13, prod10 };
    }
    
    
}