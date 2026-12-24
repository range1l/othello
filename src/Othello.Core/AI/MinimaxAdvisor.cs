namespace Othello.Core.AI;

public sealed class MinimaxAdvisor : IMoveAdvisor
{
    private readonly int _maxDepth;

    // Классическая матрица позиционных весов для Отелло 8x8
    private static readonly int[,] Weights =
    {
        { 100, -20,  10,   5,   5,  10, -20, 100 },
        { -20, -50,  -2,  -2,  -2,  -2, -50, -20 },
        {  10,  -2,   1,   1,   1,   1,  -2,  10 },
        {   5,  -2,   1,   0,   0,   1,  -2,   5 },
        {   5,  -2,   1,   0,   0,   1,  -2,   5 },
        {  10,  -2,   1,   1,   1,   1,  -2,  10 },
        { -20, -50,  -2,  -2,  -2,  -2, -50, -20 },
        { 100, -20,  10,   5,   5,  10, -20, 100 }
    };

    public MinimaxAdvisor(int maxDepth = 4)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxDepth, 1);
        _maxDepth = maxDepth;
    }

    public Task<Position?> SuggestAsync(IGame game, CancellationToken ct)
    {
        // Клонируем состояние до запуска в фоновом потоке, чтобы UI не мог его изменить во время расчёта
        var snapshot = game.Clone();

        return Task.Run<Position?>(() =>
        {
            ct.ThrowIfCancellationRequested();

            var moves = snapshot.ValidMoves();
            if (moves.Count == 0)
                return null;

            if (moves.Count == 1)
                return moves[0];

            var aiPlayer = snapshot.CurrentPlayer;
            Position bestMove = moves[0];
            int bestScore = int.MinValue;
            int alpha = int.MinValue;
            int beta = int.MaxValue;

            foreach (var move in moves)
            {
                ct.ThrowIfCancellationRequested();

                var next = snapshot.Clone();
                next.TryMove(move);

                int score = Minimax(next, _maxDepth - 1, alpha, beta, aiPlayer, ct);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }

                alpha = Math.Max(alpha, bestScore);
            }

            return bestMove;
        }, ct);
    }

    private static int Minimax(IGame game, int depth, int alpha, int beta, Cell aiPlayer, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (depth == 0 || game.IsOver)
            return Evaluate(game, aiPlayer);

        var moves = game.ValidMoves();
        bool isMaximizing = game.CurrentPlayer == aiPlayer;

        if (isMaximizing)
        {
            int maxEval = int.MinValue;
            foreach (var move in moves)
            {
                var next = game.Clone();
                next.TryMove(move);

                int eval = Minimax(next, depth - 1, alpha, beta, aiPlayer, ct);
                maxEval = Math.Max(maxEval, eval);
                alpha = Math.Max(alpha, eval);

                if (beta <= alpha)
                    break;
            }
            return maxEval;
        }
        else
        {
            int minEval = int.MaxValue;
            foreach (var move in moves)
            {
                var next = game.Clone();
                next.TryMove(move);

                int eval = Minimax(next, depth - 1, alpha, beta, aiPlayer, ct);
                minEval = Math.Min(minEval, eval);
                beta = Math.Min(beta, eval);

                if (beta <= alpha)
                    break;
            }
            return minEval;
        }
    }

    private static readonly ((int r, int c) Corner, (int r, int c)[] Adjacent)[] CornerRegions =
[
    ((0, 0), [(0, 1), (1, 0), (1, 1)]),
    ((0, 7), [(0, 6), (1, 7), (1, 6)]),
    ((7, 0), [(7, 1), (6, 0), (6, 1)]),
    ((7, 7), [(7, 6), (6, 7), (6, 6)])
];

    private static int Evaluate(IGame game, Cell aiPlayer)
    {
        if (game.IsOver)
        {
            if (game.Winner == aiPlayer) return 10_000;
            if (game.Winner == Cell.Empty) return 0;
            return -10_000;
        }

    Span<bool> neutralized = stackalloc bool[64];
    foreach (var (corner, adjacent) in CornerRegions)
    {
        if (game[corner.r, corner.c] != Cell.Empty)
        {
            foreach (var (ar, ac) in adjacent)
                neutralized[ar * IGame.Size + ac] = true;
        }
    }

        int score = 0;
    for (int r = 0; r < IGame.Size; r++)
    {
        for (int c = 0; c < IGame.Size; c++)
        {
            var cell = game[r, c];
            if (cell == Cell.Empty)
                continue;

            int weight = neutralized[r * IGame.Size + c] ? 0 : Weights[r, c];
            score += cell == aiPlayer ? weight : -weight;
        }
    }

    int mobility = game.ValidMoves().Count;
    score += game.CurrentPlayer == aiPlayer ? mobility * 5 : -mobility * 5;

    return score;
    }
}