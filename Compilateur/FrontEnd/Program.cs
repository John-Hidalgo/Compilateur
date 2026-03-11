using AnalyseLexicale;
using AnalyseSemantique;
using AnalyseSyntaxique;
using FrontEnd;
using System;
using System.Linq;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        MenuPrincipal();
    }
    static void MenuPrincipal()
    {
        Menu("MENU PRINCIPAL DU FRONT-END",
        [
            ("Voir la sortie de l'analyse lexicale", MenuLexical),
            ("Voir la sortie de l'analyse syntaxique", MenuSyntaxique),
            ("Voir la sortie de l'analyse sémantique", MenuSemantique),
            ("Bonus : Voir le front-end complet", () =>
            {
                Console.Clear();
                RunAndPause(Bonus.FrontEnd);
            }),
            ("Quitter", () => Environment.Exit(0))
        ], main:true);
    }
    static void MenuLexical()
    {
        Menu("SORTIE DE L'ANALYSE LEXICALE",
        [
            ("Voir différentes séquences acceptées et rejetées par nos expressions régulières", () =>
            {
                Console.Clear();
                RunAndPause(LexicalTest.TestNotreLangage);
            })
        ],
        [
            ("Voir les arbres d’opérateurs des exercices du cours", () =>
            {
                Console.Clear();
                RunAndPause(AstMytExercisesTests.Testez);
            }),
            ("Voir l’algorithme MYT pour les exercices du cours", () =>
            {
                Console.Clear();
                RunAndPause(NfaMytExercisesTests.Testez);
            }),
            ("Voir l’algorithme de minimisation pour les exercices du cours", () =>
            {
                Console.Clear();
                RunAndPause(MinimisationExercisesTests.Testez);
            }),
        ]);
    }
    static void MenuSyntaxique()
    {
        Menu("SORTIE DE L'ANALYSE SYNTAXIQUE",
        [
            ("Voir différentes séquences acceptées et rejetées par notre table LL(1)", () =>
            {
                Console.Clear();
                RunAndPause(SyntaxicTest.TestNotreLangage);
            }),
        ],
        [
            ("Voir les exercices top-down du cours résolus par notre code", () =>
            {
                Console.Clear();
                RunAndPause(ExercicesTopDownTests.Testez);
            }),
        ]);
    }

    static void MenuSemantique()
    {
        Menu("SORTIE DE L'ANALYSE SÉMANTIQUE",
        [
            ("Voir différentes séquences acceptées et rejetées par notre SDT", () =>
            {
                Console.Clear();
                RunAndPause(SemantiqueTest.TestNotreLangage);
            }),
        ],
        [
            ("Voir les exercices de traduction du cours résolus par notre code", () =>
            {
                Console.Clear();
                RunAndPause(Exercice3SDTTests.Test);
            }),
        ]);
    }

    static void Menu(string titre,
        (string texte, Action action)[] options,
        (string texte, Action action)[]? validations = null,
        bool main = false)
    {
        var MenuOptions = options.ToList();

        if (validations != null)
        {
            MenuOptions.Add(
                ("Voir les options de validations", () => Menu( "Validations", validations))
                );
        }
        if (!main) { MenuOptions.Add(("Retour au menu précédent", () => { })); }
        

        while (true)
        {
            Console.Clear();

            Console.WriteLine("=================================================");
            Console.WriteLine($" {titre}");
            Console.WriteLine("=================================================");

            for (int i = 0; i < MenuOptions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {MenuOptions[i].texte}");
            }

            Console.WriteLine();
            Console.Write("Choisissez une option : ");

            char touche = Console.ReadKey(true).KeyChar;

            int index = touche - '1';

            if (index >= 0 && index < MenuOptions.Count)
            {
                if (MenuOptions[index].texte.Contains("Retour"))
                {
                    Console.Clear();
                    return;
                }

                MenuOptions[index].action();
            }
        }
    }

    static void RunAndPause(Action action)
    {
        action();
        Console.WriteLine();
        Console.WriteLine("Appuyez sur une touche pour continuer...");
        Console.ReadKey(true);
    }
}