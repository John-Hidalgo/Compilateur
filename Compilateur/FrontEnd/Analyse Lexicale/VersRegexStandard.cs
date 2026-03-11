namespace AnalyseLexicale;
public static class VersRegexStandard
{
    private static Arbre TransformezConsecutive(char from, char to)
    {
        Arbre node = new Atomique { Symbol = from };
        for (char c = (char)(from + 1); c <= to; c++)
            node = new Union { Gauche = node, Droite = new Atomique { Symbol = c } };
        return node;
    }
    private static Arbre TransformezClasseCaractere(List<Arbre> elements)
    {
        Arbre result = Transformez(elements[0]);
        for (int i = 1; i < elements.Count; i++)
            result = new Union { Gauche = result, Droite = Transformez(elements[i]) };
        return result;
    }
    public static Arbre Transformez(Arbre node) => node switch
    {
        Atomique n => n,
        Epsilon n => n,
        Concatenation n => new Concatenation { Gauche = Transformez(n.Gauche), Droite = Transformez(n.Droite) },
        Union n => new Union { Gauche = Transformez(n.Gauche), Droite = Transformez(n.Droite) },
        Star n => new Star { Milieu = Transformez(n.Milieu) },
        Plus n => new Concatenation { Gauche = Transformez(n.Milieu), Droite = new Star { Milieu = Transformez(n.Milieu) } },
        PointInterrogation n => new Union { Gauche = Transformez(n.Milieu), Droite = new Epsilon() },
        ConsecutiveCharactere n => TransformezConsecutive(n.From, n.To),
        ClasseCaractere n => TransformezClasseCaractere(n.Elements),
        _ => throw new InvalidOperationException($"Unknown regex: {node.GetType()}")
    };
}