# 🎮 Démineur - Projet IHM (Interface Homme-Machine)

## 📋 Description du Projet

Ce projet est une implémentation complète du célèbre jeu du **Démineur** (Minesweeper) développé en **C#** avec **WPF** (Windows Presentation Foundation). Il a été réalisé dans le cadre de travaux pratiques d'Interface Homme-Machine à l'IUT d'Orsay, visant à approfondir la maîtrise de la création dynamique de contrôles et des algorithmes récursifs.

Le Démineur est un jeu de logique où le joueur doit révéler toutes les cases d'une grille qui ne contiennent pas de bombes, en utilisant des indices numériques pour déduire l'emplacement des mines.

---

## 🎯 Objectifs Pédagogiques

Ce projet permet de mettre en pratique plusieurs concepts fondamentaux de la programmation et du développement d'interfaces :

### 1. **Création Dynamique de Contrôles**
- Génération programmatique d'une grille de boutons
- Manipulation de l'arborescence visuelle WPF
- Gestion dynamique des événements (handlers) sur les contrôles créés

### 2. **Algorithmes Implémentés**

#### **Algorithme de Placement des Bombes**
- Placement aléatoire des bombes sur la grille avec une probabilité configurable (10% par défaut)
- Utilisation de la classe `Random` pour générer des positions aléatoires

#### **Algorithme de Calcul des Voisins**
- Pour chaque case non minée, calcul du nombre de bombes dans son voisinage immédiat (8 cases adjacentes)
- Parcours des cases adjacentes avec gestion des bordures de la grille

#### **Algorithme Récursif de Propagation**
- **Concept clé** : Lorsqu'une case vide (0 bombe autour) est révélée, toutes ses cases voisines sont automatiquement vérifiées
- **Récursivité** : La fonction `VerifieCellule()` s'appelle elle-même sur les cases adjacentes
- **Condition d'arrêt** : 
  - Case déjà ouverte
  - Case contenant une bombe
  - Case ayant des bombes voisines (>0)
- Cet algorithme permet de révéler rapidement de grandes zones de la grille en un seul clic

### 3. **Gestion d'État**
- Suivi du nombre de cases ouvertes vs. cases totales
- Détection des conditions de victoire et de défaite
- Réinitialisation de l'état du jeu

### 4. **Interface Utilisateur Dynamique**
- Utilisation de `Grid Layout` pour le positionnement automatique
- Utilisation de `Border` et `Button` pour créer les cases de la grille
- Changement dynamique des contrôles (Button → Label) lors de la révélation
- Code couleur selon la valeur des cases (style Démineur classique)

---

## 🛠️ Technologies Utilisées

- **Langage** : C# (.NET 8.0)
- **Framework** : WPF (Windows Presentation Foundation)
- **IDE** : Visual Studio
- **Architecture** : MVVM partiel (code-behind pour la logique de jeu)

---

## 🎮 Fonctionnalités

- ✅ Grille de jeu 10x10 (configurable)
- ✅ Placement aléatoire des bombes (probabilité de 10%)
- ✅ Affichage du nombre de bombes adjacentes
- ✅ Propagation automatique des cases vides
- ✅ Détection de victoire (toutes les cases sans bombes révélées)
- ✅ Détection de défaite (clic sur une bombe)
- ✅ Possibilité de rejouer après victoire/défaite
- ✅ Interface visuelle avec code couleur (bleu, vert, orange, violet selon le nombre)

---

## 🚀 Installation et Exécution

### Prérequis
- Windows 10/11
- .NET 8.0 SDK ou supérieur
- Visual Studio 2022 (ou JetBrains Rider)

### Étapes
1. Cloner ou télécharger le projet
2. Ouvrir le fichier `MinesweeperWPF.sln` dans Visual Studio
3. Compiler le projet (Build > Build Solution)
4. Exécuter l'application (F5 ou Debug > Start Debugging)

---

## 📐 Architecture du Code

### Structure Principale

\`\`\`
MinesweeperWPF/
├── MainWindow.xaml      # Interface utilisateur (grille de jeu)
├── MainWindow.xaml.cs   # Logique du jeu
├── App.xaml             # Configuration de l'application
└── App.xaml.cs
\`\`\`

### Variables Clés

```csharp
private int gridSize = 10;          // Taille de la grille (10x10)
private int nbMine = 10;            // Nombre de bombes théorique
private int nbCaseLibres = 0;       // Nombre de cases sans bombes
private int nbCellOpen = 0;         // Nombre de cases ouvertes
private int[,] matrix;              // Matrice de jeu
