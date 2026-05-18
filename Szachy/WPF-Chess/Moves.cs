namespace Szachy;

public static class Moves
{
    private static Piece blackKing = MainWindow.wKing;
    private static Piece whiteKing = MainWindow.bKing;

    private static int MoveValidation(Point move, Piece piece, bool checkCheck)
    {
        Point oldPos = piece.Current_pos;
        Point newPos = new Point(piece.Current_pos.X + move.X, piece.Current_pos.Y + move.Y);

        Piece? targetPiece = MainWindow.listOfPieces.OfType<Piece>()
            .FirstOrDefault(p => p.Current_pos == newPos);

        Piece? king = MainWindow.listOfPieces.OfType<Piece>()
            .FirstOrDefault(p => p.Tag.Contains($"{piece.Color}King"));

        if (king == null)
            king = piece.Color == "White" ? whiteKing : blackKing;

        Point kingPos = king.Current_pos;
        bool inCheck = false;

        if (newPos == kingPos)
            return 0;

        if (checkCheck)
        {
            if (targetPiece != null)
                MainWindow.listOfPieces.Remove(targetPiece);

            int index = MainWindow.listOfPieces.IndexOf(piece);
            piece.MakeMove(newPos);
            MainWindow.listOfPieces[index] = piece;

            if (oldPos == kingPos)
                kingPos = MainWindow.listOfPieces.OfType<Piece>()
                    .FirstOrDefault(p => p.Tag.Contains($"{piece.Color}King"))?.Current_pos ?? kingPos;

            inCheck = CheckForCheck(piece.Color, kingPos);

            if (targetPiece != null)
                MainWindow.listOfPieces.Add(targetPiece);

            piece.MakeMove(oldPos);
            MainWindow.listOfPieces[index] = piece;
        }

        if (canMove == -1)
            return -1;
        else if (targetPiece == null)
            return 1;
        else if (targetPiece.Color != piece.Color)
            return 2;

        return 0;
    }

    private static bool CheckForCheck(string color, Point kingPos)
    {
        foreach (var pieceObj in MainWindow.listOfPieces.ToList())
        {
            if (pieceObj is not Piece piece || piece.Color == color)
                continue;

            var method = typeof(Moves).GetMethod(piece.Type);
            if (method == null) continue;

            var moves = (List<Point>)method.Invoke(null, new object[] { piece, false })!;

            if (moves.Contains(kingPos))
                return true;
        }

        return false;
    }

    public static List<Point> Pawn(Piece piece, bool checkCheck)
    {
        List<Point> validMoves = new();
        int direction = piece.Color == "White" ? -1 : 1;

        if (piece.Current_pos.Y is > 0 and < 7)
        {
            if (MoveValidation(new Point(0, direction), piece, checkCheck) == 1)
            {
                validMoves.Add(new Point(piece.Current_pos.X, piece.Current_pos.Y + direction));

                if (MoveValidation(new Point(0, 2 * direction), piece, checkCheck) == 1 &&
                    piece.Current_pos.Y == (piece.Color == "White" ? 6 : 1))
                {
                    validMoves.Add(new Point(piece.Current_pos.X, piece.Current_pos.Y + 2 * direction));
                }
            }

            if (piece.Current_pos.X > 0 && MoveValidation(new Point(-1, direction), piece, checkCheck) == 2)
                validMoves.Add(new Point(piece.Current_pos.X - 1, piece.Current_pos.Y + direction));

            if (piece.Current_pos.X < 7 && MoveValidation(new Point(1, direction), piece, checkCheck) == 2)
                validMoves.Add(new Point(piece.Current_pos.X + 1, piece.Current_pos.Y + direction));
        }

        return validMoves;
    }

    public static List<Point> Bishop(Piece piece, bool checkCheck)
    {
        List<Point> validMoves = new();
        Point[] directions = { new(-1, -1), new(-1, 1), new(1, -1), new(1, 1) };

        foreach (var dir in directions)
        {
            for (int i = 1; i < 8; i++)
            {
                Point newPos = new Point(piece.Current_pos.X + i * dir.X, piece.Current_pos.Y + i * dir.Y);

                if (newPos.X is < 0 or > 7 || newPos.Y is < 0 or > 7)
                    break;

                int result = MoveValidation(new Point(i * dir.X, i * dir.Y), piece, checkCheck);

                if (result > 0)
                    validMoves.Add(newPos);

                if (result != 1)
                    break;
            }
        }
        return validMoves;
    }

    public static List<Point> Knight(Piece piece, bool checkCheck)
    {
        List<Point> validMoves = new();
        Point[] directions =
        {
            new(-1, 2), new(-1, -2), new(-2, 1), new(-2, -1),
            new(1, 2),  new(1, -2),  new(2, 1),  new(2, -1)
        };

        foreach (var dir in directions)
        {
            Point newPos = new Point(piece.Current_pos.X + dir.X, piece.Current_pos.Y + dir.Y);

            if (newPos.X is >= 0 and <= 7 && newPos.Y is >= 0 and <= 7)
            {
                if (MoveValidation(dir, piece, checkCheck) > 0)
                    validMoves.Add(newPos);
            }
        }

        return validMoves;
    }

    public static List<Point> Rook(Piece piece, bool checkCheck)
    {
        List<Point> validMoves = new();
        Point[] directions = { new(-1, 0), new(1, 0), new(0, -1), new(0, 1) };

        foreach (var dir in directions)
        {
            for (int i = 1; i < 8; i++)
            {
                Point newPos = new Point(piece.Current_pos.X + i * dir.X, piece.Current_pos.Y + i * dir.Y);

                if (newPos.X is < 0 or > 7 || newPos.Y is < 0 or > 7)
                    break;

                int result = MoveValidation(new Point(i * dir.X, i * dir.Y), piece, checkCheck);

                if (result > 0)
                    validMoves.Add(newPos);

                if (result != 1)
                    break;
            }
        }
        return validMoves;
    }

    public static List<Point> Queen(Piece piece, bool checkCheck)
    {
        List<Point> validMoves = new();
        Point[] directions =
        {
            new(-1,-1), new(-1,1), new(1,-1), new(1,1),
            new(-1,0),  new(1,0),  new(0,-1), new(0,1)
        };

        foreach (var dir in directions)
        {
            for (int i = 1; i < 8; i++)
            {
                Point newPos = new Point(piece.Current_pos.X + i * dir.X, piece.Current_pos.Y + i * dir.Y);

                if (newPos.X is < 0 or > 7 || newPos.Y is < 0 or > 7)
                    break;

                int result = MoveValidation(new Point(i * dir.X, i * dir.Y), piece, checkCheck);

                if (result > 0)
                    validMoves.Add(newPos);

                if (result != 1)
                    break;
            }
        }
        return validMoves;
    }

    public static List<Point> King(Piece piece, bool checkCheck)
    {
        List<Point> validMoves = new();
        Point[] directions =
        {
            new(-1,-1), new(-1,1), new(1,-1), new(1,1),
            new(-1,0),  new(1,0),  new(0,-1), new(0,1)
        };

        foreach (var dir in directions)
        {
            Point newPos = new Point(piece.Current_pos.X + dir.X, piece.Current_pos.Y + dir.Y);

            if (newPos.X is >= 0 and <= 7 && newPos.Y is >= 0 and <= 7)
            {
                if (MoveValidation(dir, piece, checkCheck) > 0)
                    validMoves.Add(newPos);
            }
        }

        if (!piece.Moved && checkCheck)
        {
            var longRook = MainWindow.listOfPieces.OfType<Piece>()
                .FirstOrDefault(p => p.Current_pos == new Point(0, piece.Current_pos.Y));

            var shortRook = MainWindow.listOfPieces.OfType<Piece>()
                .FirstOrDefault(p => p.Current_pos == new Point(7, piece.Current_pos.Y));

            bool canLong = longRook != null && !longRook.Moved &&
                MoveValidation(new Point(-1, 0), piece, checkCheck) == 1 &&
                MoveValidation(new Point(-2, 0), piece, checkCheck) == 1 &&
                MoveValidation(new Point(-3, 0), piece, checkCheck) == 1;

            bool canShort = shortRook != null && !shortRook.Moved &&
                MoveValidation(new Point(1, 0), piece, checkCheck) == 1 &&
                MoveValidation(new Point(2, 0), piece, checkCheck) == 1;

            if (canLong) validMoves.Add(new Point(2, piece.Current_pos.Y));
            if (canShort) validMoves.Add(new Point(6, piece.Current_pos.Y));
        }

        return validMoves;
    }

    public static string MoveNotation(Piece piece, Point target)
    {
        if (piece == null) return "";

        var captured = MainWindow.listOfPieces.OfType<Piece>()
            .FirstOrDefault(p => p.Current_pos == target);

        string pos = $"{GetX((int)target.X)}{GetY((int)target.Y)}";

        if (captured == null)
        {
            return piece.Type == "Pawn" 
                ? pos 
                : $"{PieceSymbol(piece)}{pos}";
        }

        return $"{PieceSymbol(piece)}x{GetX((int)captured.Current_pos.X)}{GetY((int)captured.Current_pos.Y)}";
    }

    public static char PieceSymbol(Piece piece)
    {
        return piece.Type switch
        {
            "Knight" => 'N',
            "Bishop" => 'B',
            "Rook"   => 'R',
            "Queen"  => 'Q',
            "King"   => 'K',
            _        => GetX((int)piece.Current_pos.X)
        };
    }

    private static char GetX(int x) => (char)(x + 97);
    private static char GetY(int y) => (char)(y + 49);
}