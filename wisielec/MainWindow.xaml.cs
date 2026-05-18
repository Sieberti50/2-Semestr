using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace wisielec
{
    public partial class MainWindow : Window
    {
        private HangmanGame _currentGame;
        private readonly char[] _polishAlphabet = "AĄBCĆDEĘFGHIJKLŁMNŃOÓPRSŚTUVWXYZŻŹ".ToCharArray();

        public MainWindow()
        {
            InitializeComponent();
            NewGameButton.Click += OnNewGameClicked;
            RevealButton.Click += OnRevealWordClicked;
            
            CreateLetterButtons();
            StartNewGame();
        }

        private void CreateLetterButtons()
        {
            LettersPanel.Children.Clear();

            foreach (char letter in _polishAlphabet)
            {
                var button = new Button
                {
                    Content = letter.ToString(),
                    Width = 42,
                    Height = 42,
                    Margin = new Thickness(3),
                    FontSize = 16,
                    FontWeight = FontWeights.Medium
                };

                button.Click += OnLetterClicked;
                LettersPanel.Children.Add(button);
            }
        }

        private void StartNewGame()
        {
            _currentGame = new HangmanGame();
            
            EnableAllLetterButtons(true);
            HangmanCanvas.Children.Clear();
            
            DrawGallows();
            UpdateUI();
        }

        private void OnNewGameClicked(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }

        private void OnRevealWordClicked(object sender, RoutedEventArgs e)
        {
            if (_currentGame?.SecretWord != null)
            {
                MessageBox.Show($"Słowo: {_currentGame.SecretWord}", 
                              "Pokaż słowo", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
        }

        private void OnLetterClicked(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Content is not string letterText)
                return;

            button.IsEnabled = false;

            char guessedLetter = char.ToUpperInvariant(letterText[0]);
            _currentGame.Guess(guessedLetter);

            UpdateUI();
            RedrawHangman();

            if (_currentGame.IsWon)
            {
                EndGame(true);
            }
            else if (_currentGame.IsLost)
            {
                EndGame(false);
            }
        }

        private void UpdateUI()
        {
            WordTextBlock.Text = _currentGame.DisplayWord;
            AttemptsTextBlock.Text = $"Błędy: {_currentGame.WrongGuesses}/{_currentGame.MaxWrongGuesses}";
            
            StatusTextBlock.Text = _currentGame.IsGameOver
                ? (_currentGame.IsWon ? "Wygrałeś! 🎉" : "Przegrałeś...")
                : "Powodzenia!";
        }

        private void RedrawHangman()
        {
            var elementsToRemove = HangmanCanvas.Children
                .OfType<Shape>()
                .Where(s => s.Stroke != Brushes.SaddleBrown)
                .ToList();

            foreach (var element in elementsToRemove)
            {
                HangmanCanvas.Children.Remove(element);
            }

            DrawHangmanFigure(_currentGame.WrongGuesses);
        }

        private void DrawGallows()
        {
            var brown = Brushes.SaddleBrown;
            const double thickness = 7;

            HangmanCanvas.Children.Add(new Line 
            { 
                X1 = 30, Y1 = 340, X2 = 180, Y2 = 340, 
                Stroke = brown, StrokeThickness = thickness 
            });

            HangmanCanvas.Children.Add(new Line 
            { 
                X1 = 85, Y1 = 340, X2 = 85, Y2 = 40, 
                Stroke = brown, StrokeThickness = thickness 
            });

            HangmanCanvas.Children.Add(new Line 
            { 
                X1 = 85, Y1 = 40, X2 = 235, Y2 = 40, 
                Stroke = brown, StrokeThickness = thickness 
            });

            HangmanCanvas.Children.Add(new Line 
            { 
                X1 = 235, Y1 = 40, X2 = 235, Y2 = 105, 
                Stroke = Brushes.Black, StrokeThickness = 4 
            });
        }

        private void DrawHangmanFigure(int wrongGuesses)
        {
            if (wrongGuesses >= 1) DrawHead();
            if (wrongGuesses >= 2) DrawBody();
            if (wrongGuesses >= 3) DrawLeftArm();
            if (wrongGuesses >= 4) DrawRightArm();
            if (wrongGuesses >= 5) DrawLeftLeg();
            if (wrongGuesses >= 6) DrawRightLeg();
        }

        private void DrawHead()
        {
            var head = new Ellipse
            {
                Width = 52,
                Height = 52,
                Stroke = Brushes.Black,
                StrokeThickness = 3.5
            };
            Canvas.SetLeft(head, 209);
            Canvas.SetTop(head, 105);
            HangmanCanvas.Children.Add(head);
        }

        private void DrawBody() => AddLine(235, 157, 235, 245);
        private void DrawLeftArm() => AddLine(235, 175, 195, 205);
        private void DrawRightArm() => AddLine(235, 175, 275, 205);
        private void DrawLeftLeg() => AddLine(235, 245, 200, 295);
        private void DrawRightLeg() => AddLine(235, 245, 270, 295);

        private void AddLine(double x1, double y1, double x2, double y2)
        {
            var line = new Line
            {
                X1 = x1, Y1 = y1,
                X2 = x2, Y2 = y2,
                Stroke = Brushes.Black,
                StrokeThickness = 3.5
            };
            HangmanCanvas.Children.Add(line);
        }

        private void EndGame(bool won)
        {
            EnableAllLetterButtons(false);

            string message = won 
                ? "Gratulacje! Wygrałeś!" 
                : $"Przegrałeś. Szukanym słowem było: {_currentGame.SecretWord}";

            MessageBox.Show(message, 
                          won ? "Zwycięstwo" : "Koniec gry", 
                          MessageBoxButton.OK,
                          won ? MessageBoxImage.Information : MessageBoxImage.Exclamation);
        }

        private void EnableAllLetterButtons(bool enable)
        {
            foreach (var button in LettersPanel.Children.OfType<Button>())
            {
                button.IsEnabled = enable;
            }
        }
    }
}