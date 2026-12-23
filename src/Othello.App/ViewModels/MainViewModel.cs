using System.Media;
using System.Windows.Input;
using Othello.Core;
using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.SourceGenerators;

namespace Othello.App.ViewModels;

public partial class MainViewModel : ReactiveObject
{
    private readonly Func<IGame> _createGame;
    private IGame _game;

    [Reactive] private string _status = "";
    [Reactive] private int _blackScore;
    [Reactive] private int _whiteScore;
    [Reactive] private bool _isGameOver;
    [Reactive] private string _passMessage = "";
    [Reactive] private string _gameResult = "";

    // 64 клетки по строкам: индекс = Row * Size + Col. Набор клеток постоянный,
    // меняются только их свойства, поэтому ObservableCollection не нужна.
    public IReadOnlyList<CellViewModel> Cells { get; }

    public ICommand NewGameCommand { get; }
    public ICommand GameOverClickCommand { get; } = ReactiveCommand.Create(SystemSounds.Beep.Play);
    public ReactiveCommand<CellViewModel, RxVoid> CellClickCommand { get; }

    public MainViewModel(Func<IGame> createGame)
    {
        _createGame = createGame;
        _game = _createGame();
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
        _game = _createGame();
        Refresh();
    }

    private void MakeMove(CellViewModel cell)
    {
        if (IsGameOver)
            return;

        var result = _game.TryMove(new Position(cell.Row, cell.Col));
        if (!result.Success)
        {
            SystemSounds.Beep.Play();
            return;
        }

        Refresh(result.NextPlayerPassed);
    }

    private void Refresh(bool nextPlayerPassed = false)
    {
        IsGameOver = _game.IsOver;
        UpdateCells();
        UpdateStatus(nextPlayerPassed);
    }

    private void UpdateCells()
    {
        HashSet<Position> valid = IsGameOver ? [] : _game.ValidMoves().ToHashSet();
        foreach (var cell in Cells)
        {
            cell.State = _game[cell.Row, cell.Col];
            cell.IsValidMove = valid.Contains(new Position(cell.Row, cell.Col));
        }
    }

    private void UpdateStatus(bool nextPlayerPassed)
    {
        (BlackScore, WhiteScore) = _game.Score;
        PassMessage = "";
        GameResult = "";

        if (IsGameOver)
        {
            Status = "Игра окончена";
            GameResult = _game.Winner switch
            {
                Cell.Black => "Победили чёрные",
                Cell.White => "Победили белые",
                _ => "Ничья"
            };
            return;
        }

        var blackToMove = _game.CurrentPlayer == Cell.Black;
        Status = blackToMove ? "Ход: чёрные" : "Ход: белые";
        if (nextPlayerPassed)
            PassMessage = blackToMove ? "Белые пропускают ход" : "Чёрные пропускают ход";
    }
}
