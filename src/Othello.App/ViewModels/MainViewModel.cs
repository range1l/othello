using System.Windows.Input;
using Othello.App.Fakes;
using Othello.Core;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Othello.App.ViewModels;

public partial class MainViewModel : ReactiveObject
{
    private IGame _game = new StubGame(); // TODO: заменить на new Game(), когда будет готов Othello.Core.Game

    [Reactive] private string _status = "";

    public ICommand NewGameCommand { get; }

    public MainViewModel()
    {
        NewGameCommand = ReactiveCommand.Create(NewGame);
        UpdateStatus();
    }

    private void NewGame()
    {
        _game = new StubGame();
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        var (black, white) = _game.Score;
        var player = _game.CurrentPlayer == Cell.Black ? "чёрные" : "белые";
        Status = $"Ход: {player}    Счёт {black} : {white}";
    }
}
