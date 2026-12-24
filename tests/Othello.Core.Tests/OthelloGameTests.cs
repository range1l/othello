using Othello.Core;
using Xunit;

namespace Othello.Core.Tests;

public class OthelloGameTests
{
    [Fact]
    public void NewGame_HasCorrectInitialState()
    {
        IGame game = new OthelloGame();

        Assert.Equal(Cell.Black, game.CurrentPlayer);
        Assert.False(game.IsOver);
        Assert.Equal(Cell.Empty, game.Winner);
        Assert.Equal((2, 2), game.Score);

        Assert.Equal(Cell.White, game[3, 3]);
        Assert.Equal(Cell.White, game[4, 4]);
        Assert.Equal(Cell.Black, game[3, 4]);
        Assert.Equal(Cell.Black, game[4, 3]);

        var moves = game.ValidMoves();
        Assert.Equal(4, moves.Count);
        Assert.Contains(new Position(2, 3), moves);
        Assert.Contains(new Position(3, 2), moves);
        Assert.Contains(new Position(4, 5), moves);
        Assert.Contains(new Position(5, 4), moves);
    }

    [Fact]
    public void TryMove_ValidMove_FlipsDiscUpdatesScoreAndSwitchesPlayer()
    {
        IGame game = new OthelloGame();

        var result = game.TryMove(new Position(2, 3));

        Assert.True(result.Success);
        Assert.False(result.NextPlayerPassed);
        Assert.Single(result.Flipped);
        Assert.Equal(new Position(3, 3), result.Flipped[0]);

        Assert.Equal(Cell.Black, game[2, 3]);
        Assert.Equal(Cell.Black, game[3, 3]);
        Assert.Equal((4, 1), game.Score);
        Assert.Equal(Cell.White, game.CurrentPlayer);
    }

    [Fact]
    public void TryMove_InvalidMove_ReturnsInvalidAndDoesNotChangeState()
    {
        IGame game = new OthelloGame();

        var result = game.TryMove(new Position(0, 0));

        Assert.False(result.Success);
        Assert.Empty(result.Flipped);
        Assert.Equal((2, 2), game.Score);
        Assert.Equal(Cell.Black, game.CurrentPlayer);
    }

    [Fact]
    public void Clone_CreatesIndependentCopy()
    {
        IGame original = new OthelloGame();
        IGame clone = original.Clone();

        clone.TryMove(new Position(2, 3));

        Assert.Equal(Cell.Empty, original[2, 3]);
        Assert.Equal((2, 2), original.Score);
        Assert.Equal(Cell.Black, original.CurrentPlayer);

        Assert.Equal(Cell.Black, clone[2, 3]);
        Assert.Equal((4, 1), clone.Score);
        Assert.Equal(Cell.White, clone.CurrentPlayer);
    }

    [Fact]
    public void FullRandomGame_FinishesCorrectlyWithoutErrors()
    {
        IGame game = new OthelloGame();
        var rng = new Random(42);
        int turns = 0;

        while (!game.IsOver)
        {
            var moves = game.ValidMoves();
            Assert.NotEmpty(moves);

            var move = moves[rng.Next(moves.Count)];
            var result = game.TryMove(move);

            Assert.True(result.Success);
            Assert.NotEmpty(result.Flipped);

            turns++;
            Assert.True(turns <= 60, "Партия не может длиться больше 60 ходов.");
        }

        Assert.Empty(game.ValidMoves());

        var (black, white) = game.Score;
        var expectedWinner = black > white ? Cell.Black
                           : white > black ? Cell.White
                           : Cell.Empty;
        Assert.Equal(expectedWinner, game.Winner);
    }
}