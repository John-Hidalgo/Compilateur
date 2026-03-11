namespace AnalyseSemantique;
using AnalyseSyntaxique;
public abstract class Expression
{
    public static Expression Attribute(int pos, string attr) => new AttributeExpression(pos, attr);
    public static Expression Const(int value) => new ConstantExpression(value);
    public static Expression Add(Expression left, Expression right) => new BinaryExpression("+", left, right);
    public static Expression Sub(Expression left, Expression right) => new BinaryExpression("-", left, right);
    public static Expression Mul(Expression left, Expression right) => new BinaryExpression("*", left, right);
    public static Expression Ppetit(Expression left, Expression right) => new BinaryExpression("<", left, right);
    public static Expression PpetitEQ(Expression left, Expression right) => new BinaryExpression("<=", left, right);
    public static Expression Pgr(Expression left, Expression right) => new BinaryExpression(">", left, right);
    public static Expression PgrEQ(Expression left, Expression right) => new BinaryExpression(">=", left, right);

    public abstract IEnumerable<(int pos, string attr)> References();
    public abstract object Calculez(Arbre lhs, Arbre[] rhs);
    public abstract string Affichez(string lhsSymbol, List<string> rhsSymbols);
}
public class AttributeExpression : Expression
{
    public int Position { get; }
    public string Attribute { get; }
    public AttributeExpression(int position, string attribute) { Position = position; Attribute = attribute; }
    public override IEnumerable<(int, string)> References() => new[] { (Pos: Position, Attr: Attribute) };
    public override object Calculez(Arbre lhs, Arbre[] rhs)
        => Position == 0 ? lhs[Attribute] : rhs[Position - 1][Attribute];
    public override string Affichez(string lhsSymbol, List<string> rhsSymbols)
    {
        string sym = Position == 0 ? lhsSymbol : rhsSymbols[Position - 1];
        return $"{sym}.{Attribute}";
    }
}
public class ConstantExpression : Expression
{
    public int Value { get; }
    public ConstantExpression(int value) { Value = value; }
    public override IEnumerable<(int, string)> References() => Enumerable.Empty<(int, string)>();
    public override object Calculez(Arbre lhs, Arbre[] rhs) => Value;
    public override string Affichez(string lhsSymbol, List<string> rhsSymbols) => Value.ToString();
}

public class BinaryExpression : Expression
{
    public string Op { get; }
    public Expression Left { get; }
    public Expression Right { get; }
    public BinaryExpression(string op, Expression left, Expression right) { Op = op; Left = left; Right = right; }
    public override IEnumerable<(int, string)> References()
        => Left.References().Concat(Right.References());

    public override object Calculez(Arbre lhs, Arbre[] rhs)
    {
        object leftVal = Left.Calculez(lhs, rhs);
        object rightVal = Right.Calculez(lhs, rhs);
        if (leftVal is int lInt && rightVal is int rInt)
        {
            return Op switch
            {
                "+" => lInt + rInt,
                "-" => lInt - rInt,
                "*" => lInt * rInt,
                "<" => lInt < rInt,
                "<=" => lInt <= rInt,
                ">" => lInt > rInt,
                ">=" => lInt >= rInt,
                _ => throw new Exception($"Unknown operator '{Op}'")
            };
        }
        float l = Convert.ToSingle(leftVal);
        float r = Convert.ToSingle(rightVal);
        return Op switch
        {
            "+" => l + r,
            "-" => l - r,
            "*" => l * r,
            "<" => l < r,
            "<=" => l <= r,
            ">" => l > r,
            ">=" => l >= r,
            _ => throw new Exception($"Unknown operator '{Op}'")
        };
    }
    public override string Affichez(string lhsSymbol, List<string> rhsSymbols)
        => $"{Left.Affichez(lhsSymbol, rhsSymbols)} {Op} {Right.Affichez(lhsSymbol, rhsSymbols)}";
}

public class SDDRegle
{
    public int TargetPos { get; }
    public string TargetAttr { get; }
    public Expression Expression { get; }
    public SDDRegle(int targetPos, string targetAttr, Expression expression)
    {
        TargetPos = targetPos;
        TargetAttr = targetAttr;
        Expression = expression;
    }
    public string Display(string lhsSymbol, List<string> rhsSymbols)
    {
        string target = TargetPos == 0
            ? $"{lhsSymbol}.{TargetAttr}"
            : $"{rhsSymbols[TargetPos - 1]}.{TargetAttr}";
        return $"{target} = {Expression.Affichez(lhsSymbol, rhsSymbols)}";
    }
}
public class SDDProduction
{
    public Production Production { get; }
    public List<SDDRegle> Rules { get; } = new();
    public List<string> RhsSymbols => Production.Rhs;
    public SDDProduction(Production production) { Production = production; }
    public void Affichez()
    {
        Console.WriteLine($"  {Production.Lhs} → {string.Join(" ", RhsSymbols)}");
        if (!Rules.Any()) { Console.WriteLine("    (no rules)"); return; }
        foreach (var rule in Rules)
            Console.WriteLine($"    {rule.Display(Production.Lhs, RhsSymbols)}");
    }
}

public class SDDConstructeur
{
    private readonly string lhs;
    private readonly List<string> rhsSymbols;
    private readonly List<SDDRegle> regles = new();
    public SDDConstructeur(string p_lhs, params string[] p_rhs)
    {
        lhs = p_lhs;
        rhsSymbols = p_rhs.ToList();
    }
    public SDDConstructeur Regle(int pos, string attr, Expression expression)
    {
        if (pos < 0 || pos > rhsSymbols.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(pos),
                $"Position {pos} out of range for '{lhs} → {string.Join(" ", rhsSymbols)}'");
        }
        regles.Add(new SDDRegle(pos, attr, expression));
        return this;
    }
    public SDDProduction Construisez()
    {
        var prod = new SDDProduction(new Production(lhs, rhsSymbols.ToArray()));
        prod.Rules.AddRange(regles);
        return prod;
    }
}