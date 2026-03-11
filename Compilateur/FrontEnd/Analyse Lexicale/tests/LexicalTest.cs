using AnalyseLexicale;
public static class LexicalTest
{
    public static void TestNotreLangage()
    {
        var nosRegexs = new List<(string name, string pattern)>
        {
            ("op", "\\+=|-=|==|<-|~=|\\*|\\+|-|/|#|inf|sup|infeg|supeg"),
            ("id", "[A-Za-z_][A-Za-z_0-9]*"),
            ("nb", "[0-9]+(\\.[0-9]+)?f?")
        };
        Tokenizer tokenizer = AnalyseurLexicale.Construisez(nosRegexs);
        var accepted = new List<string>
        {
            "_monEntier <- 1 + 8 #",
            "aBc123 <- 9 - 7 #",
            "monRoger <- 0.4 + 0.4f infeg 0 + 1f #",
            "123.45",
            "foo + bar - yadiyada",
            "result <- x1 * y2 + 99",
            "0 ~= 1",
            "0 == 1",
        };

        var refused = new List<string>
        {
            "9monEntier",
            "45_xyz",
            "3.14radius",
            "@",
            "abc$",
            "12..3",
            ".",
            "1.2.3"
        };

        Console.WriteLine("====================================");
        Console.WriteLine("Séquences acceptées");
        Console.WriteLine("====================================");
        Console.WriteLine();

        foreach (string input in accepted)
        {
            var tokens = tokenizer.Tokenize(input);
            bool hasError = tokens.Any(t => t.kind == "error");

            Console.WriteLine($"Entrée: {input}");
            Console.WriteLine($"Tokens: {FormatTokens(tokens)}");

            if (hasError)
            {
                Console.WriteLine("Résultat : La séquence a été rejetée, mais n'aurait pas dû l'être.");
            }
            else
            {
                Console.WriteLine("Résultat : La séquence a été acceptée comme appartenant à l'une de nos expressions régulières");
            }

            Console.WriteLine();
        }

        Console.WriteLine("====================================");
        Console.WriteLine("Séquences rejetées");
        Console.WriteLine("====================================");
        Console.WriteLine();

        foreach (string input in refused)
        {
            var tokens = tokenizer.Tokenize(input);
            bool hasError = tokens.Any(t => t.kind == "error");

            Console.WriteLine($"Input: {input}");
            Console.WriteLine($"Tokens: {FormatTokens(tokens)}");

            if (hasError)
            {
                Console.WriteLine("Résultat : La séquence a été rejetée.");
            }
            else
            {
                Console.WriteLine("Résultat : La séquence a été acceptée, mais n'aurait pas dû l'être.");
            }

            Console.WriteLine();
        }
    }
    private static string FormatTokens(List<(string kind, string value)> tokens)
    {
        return string.Concat(tokens.Select(t => $"({t.kind}, {t.value})"));
    }
}






