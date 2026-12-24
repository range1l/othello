namespace Othello.Core;

public sealed class OthelloGame : IGame
{
    private const int Size = IGame.Size;

    private static readonly (int dRow, int dCol)[] Directions =
    [
        (-1, -1), (-1, 0), (-1, 1),
        ( 0, -1),          ( 0, 1),
        ( 1, -1), ( 1, 0), ( 1, 1)
    ];

    private readonly Cell[] _board;
    private int _blackScore;
    private int _whiteScore;

    public Cell CurrentPlayer { get; private set; }
    public bool IsOver { get; private set; }
    public Cell Winner { get; private set; }
    public (int Black, int White) Score => (_blackScore, _whiteScore);

    public Cell this[int row, int col] => _board[row * Size + col];

    public OthelloGame()
    {
        _board = new Cell[Size * Size];

        // Стартовая расстановка Отелло в центре поля
        SetCell(3, 3, Cell.White);
        SetCell(4, 4, Cell.White);
        SetCell(3, 4, Cell.Black);
        SetCell(4, 3, Cell.Black);

        _blackScore = 2;
        _whiteScore = 2;
        CurrentPlayer = Cell.Black;
        IsOver = false;
        Winner = Cell.Empty;
    }

    // Приватный конструктор для быстрого Clone()
    private OthelloGame(Cell[] board, int blackScore, int whiteScore, Cell currentPlayer, bool isOver, Cell winner)
    {
        _board = board;
        _blackScore = blackScore;
        _whiteScore = whiteScore;
        CurrentPlayer = currentPlayer;
        IsOver = isOver;
        Winner = winner;
    }

    public IReadOnlyList<Position> ValidMoves()
    {
        if (IsOver)
            return [];

        var moves = new List<Position>();
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                var pos = new Position(r, c);
                if (this[r, c] == Cell.Empty && HasFlips(pos, CurrentPlayer))
                {
                    moves.Add(pos);
                }
            }
        }

        return moves;
    }

    public MoveResult TryMove(Position pos)
    {
        if (IsOver || !IsInside(pos.Row, pos.Col) || this[pos.Row, pos.Col] != Cell.Empty)
            return MoveResult.Invalid;

        var flipped = GetFlipped(pos, CurrentPlayer);
        if (flipped.Count == 0)
            return MoveResult.Invalid;

        // Ставим фишку и переворачиваем захваченные
        SetCell(pos.Row, pos.Col, CurrentPlayer);
        foreach (var f in flipped)
        {
            SetCell(f.Row, f.Col, CurrentPlayer);
        }

        // Обновляем счёт за O(1)
        if (CurrentPlayer == Cell.Black)
        {
            _blackScore += 1 + flipped.Count;
            _whiteScore -= flipped.Count;
        }
        else
        {
            _whiteScore += 1 + flipped.Count;
            _blackScore -= flipped.Count;
        }

        // Определяем, чей следующий ход
        var opponent = OpponentOf(CurrentPlayer);
        if (HasAnyValidMove(opponent))
        {
            CurrentPlayer = opponent;
            return new MoveResult(true, flipped, NextPlayerPassed: false);
        }

        // У соперника нет ходов — проверяем текущего игрока
        if (HasAnyValidMove(CurrentPlayer))
        {
            return new MoveResult(true, flipped, NextPlayerPassed: true);
        }

        // Ходов нет ни у кого — партия окончена
        IsOver = true;
        Winner = _blackScore > _whiteScore ? Cell.Black
               : _whiteScore > _blackScore ? Cell.White
               : Cell.Empty;

        return new MoveResult(true, flipped, NextPlayerPassed: false);
    }

    public IGame Clone()
    {
        return new OthelloGame(
            (Cell[])_board.Clone(),
            _blackScore,
            _whiteScore,
            CurrentPlayer,
            IsOver,
            Winner
        );
    }

    private void SetCell(int row, int col, Cell cell) => _board[row * Size + col] = cell;

    private static bool IsInside(int row, int col) => row is >= 0 and < Size && col is >= 0 and < Size;

    private static Cell OpponentOf(Cell player) => player == Cell.Black ? Cell.White : Cell.Black;

    private bool HasAnyValidMove(Cell player)
    {
        for (int r = 0; r < Size; r++)
        {
            for (int c = 0; c < Size; c++)
            {
                if (this[r, c] == Cell.Empty && HasFlips(new Position(r, c), player))
                    return true;
            }
        }

        return false;
    }

    // Быстрая проверка без выделения списков в памяти (ускоряет ValidMoves и ИИ)
    private bool HasFlips(Position pos, Cell player)
    {
        var opponent = OpponentOf(player);

        foreach (var (dRow, dCol) in Directions)
        {
            int r = pos.Row + dRow;
            int c = pos.Col + dCol;
            bool sawOpponent = false;

            while (IsInside(r, c))
            {
                var cell = this[r, c];
                if (cell == opponent)
                {
                    sawOpponent = true;
                }
                else if (cell == player)
                {
                    if (sawOpponent) return true;
                    break;
                }
                else
                {
                    break;
                }

                r += dRow;
                c += dCol;
            }
        }

        return false;
    }

    private List<Position> GetFlipped(Position pos, Cell player)
    {
        var opponent = OpponentOf(player);
        var allFlipped = new List<Position>();
        var line = new List<Position>(Size);

        foreach (var (dRow, dCol) in Directions)
        {
            line.Clear();
            int r = pos.Row + dRow;
            int c = pos.Col + dCol;

            while (IsInside(r, c))
            {
                var cell = this[r, c];
                if (cell == opponent)
                {
                    line.Add(new Position(r, c));
                }
                else if (cell == player)
                {
                    if (line.Count > 0)
                        allFlipped.AddRange(line);
                    break;
                }
                else
                {
                    break;
                }

                r += dRow;
                c += dCol;
            }
        }

        return allFlipped;
    }
}