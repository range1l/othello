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

    [Fact]
    public async Task MinimaxAdvisor_TakesAvailableCorner_H1()
    {
        IGame game = new OthelloGame();
        string[] opening = ["D3", "E3", "F4", "G5", "F2", "E2", "F3", "G2"];

        foreach (var move in opening)
        {
            var pos = new Position(move[1] - '1', move[0] - 'A');
            Assert.True(game.TryMove(pos).Success);
        }

        IMoveAdvisor ai = new MinimaxAdvisor(maxDepth: 4);
        var bestMove = await ai.SuggestAsync(game, CancellationToken.None);

        Assert.Equal(new Position(0, 7), bestMove); // H1
    }
}