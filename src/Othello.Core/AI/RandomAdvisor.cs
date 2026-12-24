namespace Othello.Core.AI;

public sealed class RandomAdvisor : IMoveAdvisor
{
    private readonly Random _rng;

    public RandomAdvisor(int? seed = null)
    {
        _rng = seed.HasValue ? new Random(seed.Value) : Random.Shared;
    }

    public Task<Position?> SuggestAsync(IGame game, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var moves = game.ValidMoves();
        if (moves.Count == 0)
            return Task.FromResult<Position?>(null);

        Position chosen = moves[_rng.Next(moves.Count)];
        return Task.FromResult<Position?>(chosen);
    }
}