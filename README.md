# Front-end de compilateur en C#

Ce projet implémente un **front-end de compilateur complet** écrit en **C# (.NET 9)**.

Il illustre les principales étapes de la compilation pour un petit langage :

- **Analyse lexicale**
- **Analyse syntaxique (analyseur LL(1))**
- **Analyse sémantique via une Syntax Directed Translation (SDT)**

Le projet démontre comment structurer un pipeline de compilation modulaire et comment les différentes phases du compilateur interagissent entre elles.

---

# Technologies

- **Langage :** C# 13  
- **Runtime :** .NET 9  
- **Paradigme :** Programmation orientée objet  

---

# Fonctionnalités

## Analyse lexicale

L'analyse lexicale comprend :

- Définition des **expressions régulières du langage**
- Construction d’**automates non déterministes (NFA)** avec l’algorithme  
  **McNaughton–Yamada–Thompson**
- Génération d’un flux de **tokens**

---

## Analyse syntaxique

L'analyse syntaxique comprend :

- Définition d’une **grammaire hors-contexte**
- Construction d’une **table d’analyse LL(1)**
- Implémentation d’un **analyseur prédictif basé sur une pile**
- Validation de séquences de tokens

---

## Analyse sémantique

L'analyse sémantique comprend :

- Implémentation d’une **Syntax Directed Translation (SDT)**
- Application de **règles sémantiques pendant l’analyse**
- Évaluation d’expressions arithmétiques simples
- Affectation de variables

---

# Pipeline du compilateur

Le projet illustre le pipeline complet d’un front-end de compilateur :

```
Programme source
       ↓
Analyse lexicale
       ↓
Flux de tokens
       ↓
Analyse syntaxique (LL(1))
       ↓
Analyse sémantique (SDT)
```

---

# Exécution du programme

L'application propose une **interface console** permettant d'explorer les différentes phases du compilateur.

Au lancement du programme, le menu principal suivant apparaît :

```
=================================================
 MENU PRINCIPAL DU FRONT-END
=================================================
1. Voir la sortie de l'analyse lexicale
2. Voir la sortie de l'analyse syntaxique
3. Voir la sortie de l'analyse sémantique
4. Bonus : Voir le front-end complet
5. Quitter
```

Chaque section permet d'exécuter des tests démontrant le fonctionnement de la phase correspondante du compilateur.

---

# Exemple de sortie (analyse syntaxique)

Exemple de trace produite par l’analyseur LL(1) :

```
Pile: $ O' id X id       Entrée: id==id$
Pile: $ O' id X          Entrée: ==id$
Pile: $ O' id ==         Entrée: ==id$
Pile: $ O' id            Entrée: id$
Pile: $ O'               Entrée: $
Accepter l'entrée
```

Cette trace montre l’évolution de la pile de l’analyseur pendant le traitement du flux de tokens.

---

# Démonstration du front-end complet

L’option **Front-end complet** exécute les trois phases du compilateur sur un programme exemple.

Le pipeline exécuté est le suivant :

1. Une chaîne représentant un **programme source** est fournie
2. L'analyse lexicale produit un **flux de tokens**
3. L'analyse syntaxique valide la structure avec la **grammaire LL(1)**
4. Les **règles sémantiques** sont appliquées via le **SDT**
5. Des **calculs arithmétiques** et **affectations de variables** sont effectués

Flux global :

```
Programme source
      ↓
Analyse lexicale
      ↓
Analyse syntaxique
      ↓
Analyse sémantique
```

---

# Structure du projet

Le projet est organisé de manière modulaire afin de séparer clairement les différentes phases du compilateur :

```
AnalyseLexicale
AnalyseSyntaxique
AnalyseSemantique
Tests
```

Chaque composant peut être exécuté indépendamment à partir de l’interface console.

---

# Objectif du projet

Ce projet vise à démontrer l’implémentation d’un **front-end de compilateur modulaire en C#**, en mettant en pratique :

- la théorie des langages formels
- les automates
- la construction d’analyseurs syntaxiques
- la traduction dirigée par la syntaxe
- l’architecture logicielle orientée objet