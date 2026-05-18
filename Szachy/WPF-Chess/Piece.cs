namespace Szachy;

public class Piece : IPiece
{
    public string Tag { get; private set; } = string.Empty;
    public string Type { get; private set; } = string.Empty;
    public string Color { get; private set; } = string.Empty;
    public Point Current_pos { get; private set; }
    public List<Point>? Valid_moves { get; private set; }
    public bool Moved { get; private set; }

    public Piece(string tag, Point position)
    {
        Tag = tag;
        Current_pos = position;
        Valid_moves = new List<Point>();

        ParseTag(tag);
    }

    private void ParseTag(string tag)
    {
        if (string.IsNullOrEmpty(tag))
            return;

        Color = tag.StartsWith("White") ? "White" : "Black";

        string typePart = tag.Substring(Color.Length);
        Type = typePart.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
    }

    public void SetValidMoves()
    {
        var method = typeof(Moves).GetMethod(Type);
        if (method == null)
            return;

        Valid_moves = method.Invoke(null, new object[] { this, true }) as List<Point>;
    }

    public void MakeMove(Point targetPos)
    {
        Current_pos = targetPos;
    }

    public void SetPieceMoved(bool moved)
    {
        Moved = moved;
    }
}