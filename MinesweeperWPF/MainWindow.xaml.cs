using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MinesweeperWPF
{
    /// <summary>
    /// Fenêtre principale du Super Démineur.
    /// Gère la grille, les bombes et les interactions utilisateur.
    /// </summary>
    public partial class MainWindow : Window
    {
        // Taille de la grille (gridSize x gridSize)
        private int gridSize = 10;

        // Nombre de bombes théorique (non utilisé directement, on utilise ici une probabilité)
        private int nbMine = 10;

        // Nombre de cellules sans bombes
        private int nbCaseLibres = 0;

        // Nombre de cellules réellement ouvertes
        private int nbCellOpen = 0;

        // Matrice du jeu : -1 = bombe, 0 = vide, >0 = nombre de bombes autour
        private int[,] matrix;

        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Récupère l'UIElement qui se trouve à la position (col, row) dans une Grid.
        /// </summary>
        private UIElement GetUIElementFromPosition(Grid g, int col, int row)
        {
            return g.Children.Cast<UIElement>().First(e => Grid.GetRow(e) == row && Grid.GetColumn(e) == col);
        }

        /// <summary>
        /// Chargement de la grille de jeu.
        /// </summary>
        private void GRDGame_Loaded(object sender, RoutedEventArgs e)
        {
            Initialisation();
        }

        /// <summary>
        /// Initialise une nouvelle partie :
        /// - Génère les bombes
        /// - Calcule les nombres autour
        /// - Crée les boutons dans la grille
        /// </summary>
        private void Initialisation()
        {
            MessageBox.Show("Joue en plein écran pour une expérience explosive 💥", "Le Super Démineur");

            matrix = new int[gridSize, gridSize];
            Random rnd = new Random();
            nbCellOpen = 0;
            nbCaseLibres = 0;

            // Reset visuel
            GRDGame.Children.Clear();
            GRDGame.ColumnDefinitions.Clear();
            GRDGame.RowDefinitions.Clear();

            // Colonnes / lignes
            for (int i = 0; i < gridSize; i++)
            {
                GRDGame.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });
                GRDGame.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Star) });
            }

            // 1) Placement des bombes (10% de probabilité par case)
            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    matrix[i, j] = (rnd.NextDouble() < 0.10) ? -1 : 0;
                }
            }

            // 2) Calcul des nombres autour des bombes
            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    if (matrix[i, j] == -1)
                        continue;

                    int bombesAutour = 0;

                    for (int x = Math.Max(0, i - 1); x <= Math.Min(gridSize - 1, i + 1); x++)
                    {
                        for (int y = Math.Max(0, j - 1); y <= Math.Min(gridSize - 1, j + 1); y++)
                        {
                            if (matrix[x, y] == -1)
                                bombesAutour++;
                        }
                    }

                    matrix[i, j] = bombesAutour;
                }
            }

            // 3) Comptage des cases libres (non bombes)
            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    if (matrix[i, j] != -1)
                        nbCaseLibres++;
                }
            }

            // 4) Création des boutons visuels
            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    Label label = new Label();
                    Border b = new Border();
                    Button BTNButton = new Button();

                    BTNButton.FontSize = 32;
                    BTNButton.Tag = new Point(i, j);
                    label.Tag = new Point(i, j);
                    BTNButton.Click += Button_Click;

                    BTNButton.FontWeight = FontWeights.Bold;
                    BTNButton.Width = 200;
                    BTNButton.Height = 125;

                    // CASE FERMÉE : fond très sombre
                    BTNButton.Background = new SolidColorBrush(Color.FromRgb(10, 12, 26));
                    BTNButton.Foreground = Brushes.White;

                    BTNButton.Margin = new Thickness(1, 1, 0, 0);

                    // Bordure bleu clair
                    b.BorderThickness = new Thickness(1);
                    b.BorderBrush = new SolidColorBrush(Color.FromRgb(80, 180, 255));

                    b.SetValue(Grid.RowProperty, j);
                    b.SetValue(Grid.ColumnProperty, i);
                    GRDGame.Children.Add(b);
                    b.Child = BTNButton;
                }
            }
        }

        /// <summary>
        /// Clic utilisateur sur une case.
        /// </summary>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            Point coords = (Point)clickedButton.Tag;
            int i = (int)coords.X;
            int j = (int)coords.Y;

            VerifieCellule(i, j);
        }

        /// <summary>
        /// Ouvre une cellule de la grille :
        /// - Affiche le bon contenu (nombre, bombe 💣, vide)
        /// - Propagation automatique si la case vaut 0
        /// - Teste victoire / défaite, propose de rejouer
        /// </summary>
        public bool VerifieCellule(int column, int row)
        {
            // On récupère le Border à cette position
            Border border = (Border)GetUIElementFromPosition(GRDGame, column, row);
            if (border == null)
                return false;

            // Son enfant est soit un Button (case fermée), soit déjà un Label (case ouverte)
            Button button = border.Child as Button;

            // Si ce n'est plus un bouton ou déjà masqué, la case est déjà traitée
            if (button == null || button.Visibility == Visibility.Collapsed)
                return false;

            // On ouvre réellement cette case
            button.Visibility = Visibility.Collapsed;
            nbCellOpen++;

            // Détermine le texte à afficher
            string displayContent;
            if (matrix[column, row] == -1)
            {
                displayContent = "💣";
            }
            else if (matrix[column, row] == 0)
            {
                displayContent = "";
            }
            else
            {
                displayContent = matrix[column, row].ToString();
            }

            // Couleur du texte selon la valeur (style Démineur)
            Brush textBrush;
            if (matrix[column, row] == -1)
            {
                textBrush = new SolidColorBrush(Color.FromRgb(255, 90, 90)); // bombe rouge
            }
            else
            {
                switch (matrix[column, row])
                {
                    case 1:
                        textBrush = new SolidColorBrush(Color.FromRgb(80, 170, 255)); // bleu
                        break;
                    case 2:
                        textBrush = new SolidColorBrush(Color.FromRgb(80, 220, 140)); // vert
                        break;
                    case 3:
                        textBrush = new SolidColorBrush(Color.FromRgb(255, 170, 80)); // orange
                        break;
                    case 4:
                        textBrush = new SolidColorBrush(Color.FromRgb(200, 140, 255)); // violet
                        break;
                    default:
                        textBrush = Brushes.White;
                        break;
                }
            }

            // CASE OUVERTE : on met le Label à la place du Button DANS LE MÊME BORDER
            Label label = new Label
            {
                Content = displayContent,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                FontWeight = FontWeights.Bold,
                FontSize = 28,
                Foreground = textBrush,
                Background = new SolidColorBrush(Color.FromRgb(40, 48, 80)),
                Padding = new Thickness(0)
            };

            // Remplace le bouton par le label dans le Border
            border.Child = label;

            // --- Gestion fin de partie ---

            // Bombe : défaite
            if (matrix[column, row] == -1)
            {
                MessageBoxResult result = MessageBox.Show(
                    "💥 BOOOMMM !\nTu as marché sur une mine...\n\nRejouer une partie ?",
                    "Défaite",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Exclamation);

                if (result == MessageBoxResult.Yes)
                {
                    Initialisation();
                }

                return true;
            }

            // Victoire : toutes les cases libres ouvertes
            if (nbCellOpen == nbCaseLibres)
            {
                MessageBoxResult result = MessageBox.Show(
                    "🎉 Bien joué !\nTu as déminé tout le champ !\n\nRejouer une partie ?",
                    "Victoire",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                {
                    Initialisation();
                }

                return true;
            }

            // --- Propagation automatique si case vide (0) ---
            if (matrix[column, row] == 0)
            {
                for (int i = Math.Max(0, column - 1); i <= Math.Min(gridSize - 1, column + 1); i++)
                {
                    for (int j = Math.Max(0, row - 1); j <= Math.Min(gridSize - 1, row + 1); j++)
                    {
                        VerifieCellule(i, j);
                    }
                }
            }

            return false;
        }
    }
}
