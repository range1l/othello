using Othello.Core;

namespace Othello.App.Fakes;

public sealed class StubGame : IGame
{
    private readonly Cell[,] _board = new Cell[IGame.Size, IGame.Size];

    public StubGame()
    {
        _board[3, 3] = _board[4, 4] = Cell.White;
        _board[3, 4] = _board[4, 3] = Cell.Black;
    }

    public Cell this[int row, int col] => _board[row, col];
    public Cell CurrentPlayer { get; private set; } = Cell.Black;
    public bool IsOver => ValidMoves().Count == 0;
    public Cell Winner => Cell.Empty;

    public (int Black, int White) Score =>
        (_board.Cast<Cell>().Count(c => c == Cell.Black),
         _board.Cast<Cell>().Count(c => c == Cell.White));

    public IReadOnlyList<Position> ValidMoves() =>
    [
        .. from r in Enumerable.Range(0, IGame.Size)
           from c in Enumerable.Range(0, IGame.Size)
           where _board[r, c] == Cell.Empty
           select new Position(r, c)
    ];

    public MoveResult TryMove(Position pos)
    {
        if (_board[pos.Row, pos.Col] != Cell.Empty)
            return MoveResult.Invalid;

        _board[pos.Row, pos.Col] = CurrentPlayer;
        CurrentPlayer = CurrentPlayer == Cell.Black ? Cell.White : Cell.Black;
        return new MoveResult(true, [], false);
    }

    public IGame Clone() => throw new NotSupportedException();
}
