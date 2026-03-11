namespace FrontEnd;
using AnalyseLexicale;
using AnalyseSyntaxique;
using AnalyseSemantique;
using System.Globalization;

public class Bonus
{
    public static void FrontEnd()
    {
        //string programme = "monEntier <- 12 + 3 + 5 #";
        //string programme = "monEntier <- 12 + 3.4f + 5.3 #";
        //string programme = "bobi <- 6 infeg 5 #";
        //string programme = "bobi <- 60.0f sup 5.2 #";
        //string programme = "bobi <- 60.0f supeg 60 #";
        //string programme = "bobi <- 1.999 inf 2.2f #";
        //string programme = "bobi <- 22 inf 2.2f #";

        string programme = "bobi <- 0.4 + 2.8f infeg 2.2f + 1.0f #";
        Console.WriteLine($"=== Notre programme: {programme} ===\n");
        var tokenStream = TokenStream(programme);
        AffichezTokenStream(tokenStream);
        var tokens = AnalysezTokens(tokenStream);
        Console.WriteLine("\nTokens: " + string.Join(", ", tokens));
        var analyseur = AnalyseSemantique.NotreProductions.Creez();
        var sddProductions = AnalyseSemantique.NotreProductions.CreezSDD();
        var classifier = new AttributeClassifier(sddProductions);
        var sdt = new SDT(sddProductions);
        AffichezSDD(sddProductions);
        AffichezSDT(sdt);
        var termAttrs = DefinissezFeuillesAttributs(tokenStream);
        Console.WriteLine("\n=== NPP ===");
        analyseur.AnalysezNPP(tokens);
        bool ok = analyseur.AnalysezNPP(tokens, sdt, termAttrs, out var root);
        Console.WriteLine($"\nParse result: {ok}");
        if (ok)
        {
            Console.WriteLine("\n=== Arbre ===");
            root.Affichez(classifier);
        }
    }
    private static List<(string kind, string value)> TokenStream(string programme)
    {
        var regexs = new List<(string name, string pattern)>
        {
            ("op", "\\+=|-=|==|<-|~=|\\*|\\+|-|/|#|inf|sup|infeg|supeg"),
            ("id", "[A-Za-z_][A-Za-z_0-9]*"),
            ("nb", "[0-9]+(\\.[0-9]+)?f?")
        };
        Tokenizer tokenizer = AnalyseurLexicale.Construisez(regexs);
        return tokenizer.Tokenize(programme)
            .Select(t => (t.kind, t.value))
            .ToList();
    }
    private static void AffichezTokenStream(List<(string kind, string value)> tokenStream)
    {
        Console.WriteLine("Token stream");
        foreach (var token in tokenStream)
        {
            Console.Write($"({token.kind}, {token.value})");
        }
        Console.WriteLine();
    }
    private static List<string> AnalysezTokens(List<(string kind, string value)> tokenStream)
    {
        return tokenStream.Select(t => t.kind switch
        {
            "op" => t.value,
            "nb" => "nb",
            _ => t.kind
        }).ToList();
    }
    private static Func<string, (string lexeme, Dictionary<string, object> attrs)> DefinissezFeuillesAttributs(List<(string kind, string value)> tokenStream)
    {
        int pos = 0;
        return tokenType =>
        {
            string lexeme = tokenStream[pos].value;
            var attrs = new Dictionary<string, object>();
            if (tokenType == "nb")
            {
                attrs["d"] = float.Parse(lexeme.TrimEnd('f'), CultureInfo.InvariantCulture);
            }
            pos++;
            return (lexeme, attrs);
        };
    }
    private static void AffichezSDD(List<SDDProduction> sddProductions)
    {
        Console.WriteLine("\n=== SDD ===");
        foreach (var sdd in sddProductions)
        {
            sdd.Affichez();
        }
    }
    private static void AffichezSDT(SDT sdt)
    {
        Console.WriteLine("\n=== SDT ===");
        sdt.Affichez();
    }
}