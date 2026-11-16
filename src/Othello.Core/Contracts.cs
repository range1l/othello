namespace Othello.Core;

// Изменения в этом файле — только по договорённости обоих участников.

public enum Cell { Empty, Black, White }

public readonly record struct Position(int Row, int Col);

// Flipped — перевёрнутые фишки, UI использует их для анимации.
// NextPlayerPassed — соперник пропускает ход, ход остаётся у текущего игрока.
public sealed record MoveResult(bool Success, IReadOnlyList<Position> Flipped, bool NextPlayerPassed)
{
    public static readonly MoveResult Invalid = new(false, [], false);
}

public interface IGame
{
    const int Size = 8;

    Cell this[int row, int col] { get; }
    Cell CurrentPlayer { get; }
    bool IsOver { get; }
    Cell Winner { get; } // Empty — ничья или игра не окончена
    (int Black, int White) Score { get; }

    IReadOnlyList<Position> ValidMoves();
    MoveResult TryMove(Position pos);
    IGame Clone(); // независимая копия для перебора в ИИ
}

public interface IMoveAdvisor
{
    // null — ходов нет. Обязательно проверять ct: UI отменяет расчёт при новой игре.
    Task<Position?> SuggestAsync(IGame game, CancellationToken ct);
}
