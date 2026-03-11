namespace AnalyseLexicale;

public static class State
{
    private static int counter = 0;
    public static int New() => ++counter;
    public static void Reset() => counter = 0;
}
public abstract class Arbre { }
public class Atomique : Arbre { public char Symbol; }
public class Epsilon : Arbre { }
public class Concatenation :Arbre { public Arbre Gauche, Droite; }
public class Union : Arbre { public Arbre Gauche, Droite; }
public class Star : Arbre { public Arbre Milieu; }
public class Plus : Arbre { public Arbre Milieu; }
public class PointInterrogation  : Arbre { public Arbre Milieu; }
public class ConsecutiveCharactere : Arbre { public char From; public char To; }
public class ClasseCaractere : Arbre { public List<Arbre> Elements; }
