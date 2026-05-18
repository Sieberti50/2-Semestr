namespace Szachy;

public partial class MainWindow : Window
{
    public static List<object> listOfPieces = new();
    public static Grid board = new();
    public static Piece wKing;
    public static Piece bKing;

    public static string move = string.Empty;

    Piece lastActivePiece = null;
    Image validMoveHighlight = new();
    Image currentPieceHighlight = new();
    BitmapImage validBitmapMove = new();
    BitmapImage currentBitmapPiece = new();

    private DispatcherTimer whiteTimer = new();
    private DispatcherTimer blackTimer = new();

    private TimeSpan whiteTimeRemaining = new();
    private TimeSpan blackTimeRemaining = new();

    private bool whitePromotion = false;
    private bool blackPromotion = false;

    private Canvas promotionPanel = new();

    int turn = 0;
    int promoID = 3;

    public MainWindow()
    {
        InitializeComponent();

        promotionPanel = PromotionPanel;
        
        listOfPieces = new()
        {
            new Piece("WhitePawn1", new Point(0,6)), new Piece("WhitePawn2", new Point(1,6)),
            new Piece("WhitePawn3", new Point(2,6)), new Piece("WhitePawn4", new Point(3,6)),
            new Piece("WhitePawn5", new Point(4,6)), new Piece("WhitePawn6", new Point(5,6)),
            new Piece("WhitePawn7", new Point(6,6)), new Piece("WhitePawn8", new Point(7,6)),

            new Piece("WhiteKnight1", new Point(1,7)), new Piece("WhiteKnight2", new Point(6,7)),
            new Piece("WhiteBishop1", new Point(2,7)), new Piece("WhiteBishop2", new Point(5,7)),
            new Piece("WhiteRook1", new Point(0,7)), new Piece("WhiteRook2", new Point(7,7)),
            new Piece("WhiteQueen1", new Point(3,7)), new Piece("WhiteKing1", new Point(4,7)),

            new Piece("BlackPawn1", new Point(0,1)), new Piece("BlackPawn2", new Point(1,1)),
            new Piece("BlackPawn3", new Point(2,1)), new Piece("BlackPawn4", new Point(3,1)),
            new Piece("BlackPawn5", new Point(4,1)), new Piece("BlackPawn6", new Point(5,1)),
            new Piece("BlackPawn7", new Point(6,1)), new Piece("BlackPawn8", new Point(7,1)),

            new Piece("BlackBishop1", new Point(2,0)), new Piece("BlackBishop2", new Point(5,0)),
            new Piece("BlackKnight1", new Point(1,0)), new Piece("BlackKnight2", new Point(6,0)),
            new Piece("BlackRook1", new Point(0,0)), new Piece("BlackRook2", new Point(7,0)),
            new Piece("BlackQueen1", new Point(3,0)), new Piece("BlackKing1", new Point(4,0))
        };
        
        PrepareTimers();
        PrepareImages();
        UpdateChessboard();
    }

    private void PrepareTimers()
    {
        whiteTimeRemaining = TimeSpan.FromMinutes(10);
        blackTimeRemaining = TimeSpan.FromMinutes(10);

        whiteTimer.Interval = TimeSpan.FromSeconds(1);
        blackTimer.Interval = TimeSpan.FromSeconds(1);

        whiteTimer.Tick += WhiteTimer_Tick;
        blackTimer.Tick += BlackTimer_Tick;
    }

    private void WhiteTimer_Tick(object sender, EventArgs e)
    {
        whiteTimeRemaining = whiteTimeRemaining.Subtract(TimeSpan.FromSeconds(1));
        WhiteTimer.Text = whiteTimeRemaining.ToString(@"mm\:ss");

        if (whiteTimeRemaining.TotalSeconds <= 0)
            whiteTimer.Stop();
    }

    private void BlackTimer_Tick(object sender, EventArgs e)
    {
        blackTimeRemaining = blackTimeRemaining.Subtract(TimeSpan.FromSeconds(1));
        BlackTimer.Text = blackTimeRemaining.ToString(@"mm\:ss");

        if (blackTimeRemaining.TotalSeconds <= 0)
            blackTimer.Stop();
    }

    private void PrepareImages()
    {
        validBitmapMove = new BitmapImage(new Uri(@"Assets/ValidMove.png", UriKind.Relative));
        validMoveHighlight = new Image { Tag = "ValidMoveHighlight", Source = validBitmapMove };

        currentBitmapPiece = new BitmapImage(new Uri(@"Assets/CurrentPiece.png", UriKind.Relative));
        currentPieceHighlight = new Image { Tag = "CurrentPieceHighlight", Source = currentBitmapPiece };
    }

    private void UpdateChessboard()
    {
        board = Chessboard;
        Chessboard.Children.Clear();

        bKing = listOfPieces.OfType<Piece>().FirstOrDefault(p => p.Tag == "BlackKing1");
        wKing = listOfPieces.OfType<Piece>().FirstOrDefault(p => p.Tag == "WhiteKing1");

        if (whitePromotion)
        {
            ShowPromotionPanel("White");
            Grid.SetRow(promotionPanel, 0);
            Chessboard.Children.Add(promotionPanel);
        }
        if (blackPromotion)
        {
            ShowPromotionPanel("Black");
            Grid.SetRow(promotionPanel, 7);
            Chessboard.Children.Add(promotionPanel);
        }

        if (turn == 0)
        {
            WhiteTurn.Visibility = Visibility.Visible;
            BlackTurn.Visibility = Visibility.Hidden;
            whiteTimer.Start();
            blackTimer.Stop();
        }
        else
        {
            WhiteTurn.Visibility = Visibility.Hidden;
            BlackTurn.Visibility = Visibility.Visible;
            whiteTimer.Stop();
            blackTimer.Start();
        }

        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                Border border = new Border
                {
                    Background = new SolidColorBrush(Colors.Transparent)
                };
                border.MouseDown += Chessboard_MouseDown;
                Grid.SetRow(border, i);
                Grid.SetColumn(border, j);
                Chessboard.Children.Add(border);
            }
        }

        foreach (Piece piece in listOfPieces.OfType<Piece>())
        {
            var bitmap = new BitmapImage(new Uri($"Assets/{piece.Color}{piece.Type}.png", UriKind.Relative));
            Image pieceImage = new Image
            {
                Tag = piece.Tag,
                Source = bitmap
            };
            Grid.SetRow(pieceImage, (int)piece.Current_pos.Y);
            Grid.SetColumn(pieceImage, (int)piece.Current_pos.X);
            Chessboard.Children.Add(pieceImage);
        }

        RotateGrid();

        if (lastActivePiece == null) return;

        Grid.SetRow(currentPieceHighlight, (int)lastActivePiece.Current_pos.Y);
        Grid.SetColumn(currentPieceHighlight, (int)lastActivePiece.Current_pos.X);
        Grid.SetZIndex(currentPieceHighlight, -1);
        Chessboard.Children.Add(currentPieceHighlight);

        lastActivePiece.SetValidMoves();

        if (lastActivePiece.Valid_moves == null) return;

        foreach (var validMove in lastActivePiece.Valid_moves)
        {
            var highlight = new Image
            {
                Tag = "ValidMoveHighlight",
                Source = validBitmapMove
            };
            Grid.SetRow(highlight, (int)validMove.Y);
            Grid.SetColumn(highlight, (int)validMove.X);
            Chessboard.Children.Add(highlight);
        }
    }

    private void Chessboard_MouseDown(object sender, MouseButtonEventArgs e)
    {
        var pos = e.GetPosition(Chessboard);
        var clicked = Chessboard.InputHitTest(pos);
        var piece = clicked as Image;

        bool isPromotion = turn == 0 ? whitePromotion : blackPromotion;

        if (!isPromotion)
        {
            if (piece == null || clicked is Border)
            {
                lastActivePiece = null;
                UpdateChessboard();
                return;
            }

            if ((string)piece.Tag == "ValidMoveHighlight")
            {
                var targetPos = new Point(Grid.GetColumn(piece), Grid.GetRow(piece));
                var target = listOfPieces.OfType<Piece>().FirstOrDefault(p => p.Current_pos == targetPos);

                move = Moves.MoveNotation(lastActivePiece, targetPos);

                if (target != null)
                    listOfPieces.Remove(target);

                lastActivePiece.MakeMove(targetPos);
                int index = listOfPieces.IndexOf(lastActivePiece);
                lastActivePiece.SetPieceMoved(true);

                if (lastActivePiece.Type == "Pawn" && (int)targetPos.Y == turn * 7)
                {
                    whitePromotion = lastActivePiece.Color == "White";
                    blackPromotion = !whitePromotion;
                    Grid.SetColumn(promotionPanel, (int)targetPos.X);
                }
                else
                {
                    if (lastActivePiece.Type == "King" && (lastActivePiece.Current_pos.X == 2 || lastActivePiece.Current_pos.X == 6))
                    {
                        HandleCastling(targetPos);
                    }
                    else
                    {
                        ScoreTextBlock.Text += turn == 0 
                            ? $"{(ScoreTextBlock.Text.Length) / 10 + 1}.\t {move}" 
                            : $"\t\t{move}";
                    }

                    listOfPieces[index] = lastActivePiece;
                    lastActivePiece = null;
                    turn = (turn + 1) % 2;
                    if (turn == 0) ScoreTextBlock.Text += Environment.NewLine;
                }
            }
            else if (piece.Tag.ToString().Contains(turn == 0 ? "White" : "Black"))
            {
                lastActivePiece = listOfPieces.OfType<Piece>().FirstOrDefault(p => p.Tag == piece.Tag);
            }
        }
        else
        {
            if (piece == null || !piece.Name.Contains("Promo")) return;

            listOfPieces.Remove(lastActivePiece);
            var newPiece = new Piece($"{lastActivePiece.Color}{piece.Tag}{promoID++}", lastActivePiece.Current_pos);
            listOfPieces.Add(newPiece);
            lastActivePiece = null;

            ScoreTextBlock.Text += turn == 0 
                ? $"{(ScoreTextBlock.Text.Length) / 10 + 1}.\t {move}={Moves.PieceSymbol(newPiece)}" 
                : $"\t\t{move}={Moves.PieceSymbol(newPiece)}";

            turn = (turn + 1) % 2;
            promotionPanel.Visibility = Visibility.Hidden;
            whitePromotion = blackPromotion = false;

            if (turn == 0) ScoreTextBlock.Text += Environment.NewLine;
        }

        UpdateChessboard();
    }

    private void HandleCastling(Point targetPos)
    {
        int dir = (int)targetPos.X;
        if (dir == 2)
        {
            var rook = listOfPieces.OfType<Piece>().FirstOrDefault(p => p.Current_pos == new Point(0, (int)targetPos.Y));
            if (rook != null)
            {
                int idx = listOfPieces.IndexOf(rook);
                rook.MakeMove(new Point(3, (int)targetPos.Y));
                listOfPieces[idx] = rook;
            }
            ScoreTextBlock.Text += turn == 0 ? $"{(ScoreTextBlock.Text.Length) / 10 + 1}.\t O-O-O" : $"\t\tO-O-O";
        }
        else if (dir == 6)
        {
            var rook = listOfPieces.OfType<Piece>().FirstOrDefault(p => p.Current_pos == new Point(7, (int)targetPos.Y));
            if (rook != null)
            {
                int idx = listOfPieces.IndexOf(rook);
                rook.MakeMove(new Point(5, (int)targetPos.Y));
                listOfPieces[idx] = rook;
            }
            ScoreTextBlock.Text += turn == 0 ? $"{(ScoreTextBlock.Text.Length) / 10 + 1}.\t O-O" : $"\t\tO-O";
        }
    }

    private void RotateGrid()
    {
        Chessboard.RenderTransform = new RotateTransform(turn == 0 ? 0 : 180, 256, 256);

        foreach (var child in Chessboard.Children.OfType<Image>())
        {
            child.RenderTransform = new RotateTransform(turn == 0 ? 0 : -180, 32, 32);
        }
    }

    private void ShowPromotionPanel(string color)
    {
        promotionPanel.RenderTransform = new RotateTransform(turn * 180, 0, 0);

        string[] paths = 
        {
            $"Assets/{color}Bishop.png",
            $"Assets/{color}Knight.png",
            $"Assets/{color}Rook.png",
            $"Assets/{color}Queen.png"
        };

        var images = PromotionGrid.Children.OfType<Image>().ToList();

        for (int i = 0; i < images.Count && i < paths.Length; i++)
        {
            images[i].Source = new BitmapImage(new Uri(paths[i], UriKind.Relative));
        }

        promotionPanel.Visibility = Visibility.Visible;
    }
}