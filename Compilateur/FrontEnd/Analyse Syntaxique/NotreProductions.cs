namespace AnalyseSyntaxique;

public static class NotreProductions
{
    public static AnalyseurLL1 Creez()
    {
        var terminals = new List<string> { "<-", "id", "+", "inf", "infeg","sup","supeg", "nb", "#" };
        var nonTerminals = new List<string> { "S", "E", "E'", "T", "F", "A", "A'" };
        var productions = new List<Production>
        {
            new Production("S", "id", "<-", "A", "#"),
            // E → T E'
            new Production("E", "T", "E'"),
            // E' → + T E' | ε
            new Production("E'", "+", "T", "E'"),
            new Production("E'", "ϵ"),

            // T → F
            new Production("T", "F"),
            // F → nb
            new Production("F", "nb"),
            new Production("F",  "id"),

            // A -> E A'
            new Production("A", "E", "A'"),
            // A' -> inf E
            new Production("A'", "inf", "E"),
            
            // A' -> infeg E
            new Production("A'", "infeg", "E"),
            // A' -> sup E
            new Production("A'", "sup", "E"),
            // A' -> supeg E
            new Production("A'", "supeg", "E"),
            // A' -> ϵ
            new Production("A'", "ϵ"),


        };
        Grammaire grammaire = new Grammaire("S", productions, nonTerminals, terminals);
        var firstSets  = new FirstSets(grammaire);
        var followSets = new FollowSets(grammaire,firstSets);
        var tableAnalyse = new TableAnalyse(grammaire, firstSets, followSets); 
        tableAnalyse.Construisez();
        tableAnalyse.Affichez();
        var analyseur = new AnalyseurLL1(terminals, nonTerminals, productions, tableAnalyse.Table, "S");
        return analyseur;
    }
    
    
}