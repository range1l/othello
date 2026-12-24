using Othello.Core;
using Othello.Core.AI;
using Xunit;

namespace Othello.Core.Tests;

public class AdvisorTests
{
    [Fact]
    public async Task MinimaxAdvisor_ReturnsValidMove()
    {
        IGame game = new OthelloGame();
        IMoveAdvisor ai = new MinimaxAdvisor(maxDepth: 3);

        var move = await ai.SuggestAsync(game, CancellationToken.None);

        Assert.NotNull(move);
        Assert.Contains(move.Value, game.ValidMoves());
    }

    [Fact]
    public async Task MinimaxAdvisor_RespectsCancellationToken()
    {
        IGame game = new OthelloGame();
        IMoveAdvisor ai = new MinimaxAdvisor(maxDepth: 5);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => ai.SuggestAsync(game, cts.Token));
    }

    [Fact]
    public async Task MinimaxVsRandom_CompletesFullGame()
    {
        IGame game = new OthelloGame();
        IMoveAdvisor blackAi = new MinimaxAdvisor(maxDepth: 3);
        IMoveAdvisor whiteAi = new RandomAdvisor(seed: 123);

        while (!game.IsOver)
        {
            var advisor = game.CurrentPlayer == Cell.Black ? blackAi : whiteAi;
            var move = await advisor.SuggestAsync(game, CancellationToken.None);

            Assert.NotNull(move);
            var result = game.TryMove(move.Value);
            Assert.True(result.Success);
        }

        Assert.True(game.IsOver);
    }
}