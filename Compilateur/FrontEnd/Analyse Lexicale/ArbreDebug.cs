namespace AnalyseLexicale;
public static class ArbreDebug
{
    public static string Affichez(Arbre node)
    {
        return Affichez(node, 0);
    }
    private static string Affichez(Arbre node, int indent)
    {
        string pad = new string(' ', indent);
        if (node is Atomique atomique)
        {
            return $"{pad}Atomique('{atomique.Symbol}')";
        }
        if (node is Epsilon)
        {
            return $"{pad}Epsilon";
        }
        if (node is Concatenation concatenation)
        {
            return
                $"{pad}Concatenation\n" +
                $"{Affichez(concatenation.Gauche, indent + 2)}\n" +
                $"{Affichez(concatenation.Droite, indent + 2)}";
        }
        if (node is Union union)
        {
            return
                $"{pad}Union\n" +
                $"{Affichez(union.Gauche, indent + 2)}\n" +
                $"{Affichez(union.Droite, indent + 2)}";
        }
        if (node is Star star)
        {
            return
                $"{pad}Star\n" +
                $"{Affichez(star.Milieu, indent + 2)}";
        }
        if (node is Plus plus)
        {
            return
                $"{pad}Plus\n" +
                $"{Affichez(plus.Milieu, indent + 2)}";
        }
        if (node is PointInterrogation pointInterrogation)
        {
            return
                $"{pad}PointInterrogation\n" +
                $"{Affichez(pointInterrogation.Milieu, indent + 2)}";
        }
        if (node is ConsecutiveCharactere consecutiveCharactere)
        {
            return $"{pad}ConsecutiveCharactere('{consecutiveCharactere.From}'-'{consecutiveCharactere.To}')";
        }
        if (node is ClasseCaractere classeCaractere)
        {
            string result = $"{pad}ClasseCaractere";
            foreach (Arbre element in classeCaractere.Elements)
            {
                result += "\n" + Affichez(element, indent + 2);
            }
            return result;
        }
        return $"{pad}{node.GetType().Name}";
    }
}