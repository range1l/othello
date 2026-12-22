using System.Media;
using System.Windows.Input;
using Othello.App.Fakes;
using Othello.Core;
using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.SourceGenerators;

namespace Othello.App.ViewModels;

public partial class MainViewModel : ReactiveObject
{
    private IGame _game = new StubGame(); // TODO: заменить на new Game(), когда будет готов Othello.Core.Game

    [Reactive] private string _status = "";
    [Reactive] private int _blackScore;
    [Reactive] private int _whiteScore;

    // 64 клетки по строкам: индекс = Row * Size + Col. Набор клеток постоянный,
    // меняются только их свойства, поэтому ObservableCollection не нужна.
    public IReadOnlyList<CellViewModel> Cells { get; }

    public ICommand NewGameCommand { get; }
    public ReactiveCommand<CellViewModel, RxVoid> CellClickCommand { get; }

    public MainViewModel()
    {
        Cells =
        [
            .. from r in Enumerable.Range(0, IGame.Size)
               from c in Enumerable.Range(0, IGame.Size)
               select new CellViewModel(r, c)
        ];

        NewGameCommand = ReactiveCommand.Create(NewGame);
        CellClickCommand = ReactiveCommand.Create<CellViewModel>(MakeMove);

        Refresh();
    }

    private void NewGame()
    {
        _game = new StubGame();
        Refresh();
    }

    private void MakeMove(CellViewModel cell)
    {
        var result = _game.TryMove(new Position(cell.Row, cell.Col));
        if (!result.Success)
        {
            SystemSounds.Beep.Play();
            return;
        }

        Refresh();
    }

    private void Refresh()
    {
        UpdateCells();
        UpdateStatus();
    }

    private void UpdateCells()
    {
        var valid = _game.ValidMoves().ToHashSet();
        foreach (var cell in Cells)
        {
            cell.State = _game[cell.Row, cell.Col];
            cell.IsValidMove = valid.Contains(new Position(cell.Row, cell.Col));
        }
    }

    private void UpdateStatus()
    {
        (BlackScore, WhiteScore) = _game.Score;
        var player = _game.CurrentPlayer == Cell.Black ? "чёрные" : "белые";
        Status = $"Ход: {player}";
    }
}
