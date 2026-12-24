using System.Media;
using System.Windows.Input;
using Othello.Core;
using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.SourceGenerators;

namespace Othello.App.ViewModels;

public partial class MainViewModel : ReactiveObject, IDisposable
{
    private readonly Func<IGame> _createGame;
    private readonly IMoveAdvisor? _advisor;
    private readonly IDisposable _thinkingSubscription;
    private IGame _game;
    private CancellationTokenSource? _calculation;
    private bool _againstComputer;
    private bool _disposed;

    [Reactive] private string _status = "";
    [Reactive] private int _blackScore;
    [Reactive] private int _whiteScore;
    [Reactive] private bool _isGameOver;
    [Reactive] private string _passMessage = "";
    [Reactive] private string _gameResult = "";
    [Reactive] private string _adviceMessage = "";
    [Reactive] private bool _isThinking;
    [Reactive] private bool _isComputerTurn;

    public bool HasAdvisor => _advisor != null;

    public bool AgainstComputer
    {
        get => _againstComputer;
        set
        {
            if (_disposed || !HasAdvisor || value == _againstComputer)
                return;

            this.RaiseAndSetIfChanged(ref _againstComputer, value);
            NewGame();
        }
    }

    // 64 клетки по строкам: индекс = Row * Size + Col. Набор клеток постоянный,
    // меняются только их свойства, поэтому ObservableCollection не нужна.
    public IReadOnlyList<CellViewModel> Cells { get; }

    public ICommand NewGameCommand { get; }
    public ICommand GameOverClickCommand { get; } = ReactiveCommand.Create(SystemSounds.Beep.Play);
    public ReactiveCommand<CellViewModel, RxVoid> CellClickCommand { get; }
    public ReactiveCommand<RxVoid, RxVoid> AdviceCommand { get; }

    public MainViewModel(Func<IGame> createGame, IMoveAdvisor? advisor = null)
    {
        _createGame = createGame;
        _advisor = advisor;
        _game = _createGame();
        Cells =
        [
            .. from r in Enumerable.Range(0, IGame.Size)
               from c in Enumerable.Range(0, IGame.Size)
               select new CellViewModel(r, c)
        ];

        NewGameCommand = ReactiveCommand.Create(NewGame);
        CellClickCommand = ReactiveCommand.Create<CellViewModel>(MakeMove);
        AdviceCommand = ReactiveCommand.CreateFromTask(AdviseAsync);
        _thinkingSubscription = AdviceCommand.IsExecuting.Subscribe(value => IsThinking = value);

        Refresh();
    }

    public void Dispose()
    {
        _disposed = true;
        CancelCalculation();
        _thinkingSubscription.Dispose();
    }

    private void CancelCalculation()
    {
        var pending = _calculation;
        _calculation = null;
        pending?.Cancel();
    }

    private void NewGame()
    {
        CancelCalculation();
        _game = _createGame();
        Refresh();
    }

    private void MakeMove(CellViewModel cell)
    {
        if (_disposed || IsGameOver)
            return;

        if (IsComputerTurn || _calculation != null || !TryMove(new Position(cell.Row, cell.Col)))
        {
            SystemSounds.Beep.Play();
            return;
        }

        if (IsComputerTurn)
            ((ICommand)AdviceCommand).Execute(null);
    }

    private bool TryMove(Position position)
    {
        var result = _game.TryMove(position);
        if (!result.Success)
            return false;

        Refresh(result.NextPlayerPassed);
        return true;
    }

    private async Task AdviseAsync()
    {
        if (_disposed || _advisor == null || IsGameOver || _calculation != null)
            return;

        using var request = new CancellationTokenSource();
        _calculation = request;
        var token = request.Token;
        AdviceMessage = "";
        foreach (var cell in Cells)
            cell.IsHint = false;

        try
        {
            do
            {
                var snapshot = _game.Clone();
                var move = await Task.Run(() => _advisor.SuggestAsync(snapshot, token), token)
                    .WaitAsync(token);
                token.ThrowIfCancellationRequested();

                if (move is not Position position || !_game.ValidMoves().Contains(position))
                {
                    AdviceMessage = "Нет подходящего хода. Повторите расчёт.";
                    return;
                }

                if (!IsComputerTurn)
                {
                    Cells[position.Row * IGame.Size + position.Col].IsHint = true;
                    return;
                }

                if (!TryMove(position))
                {
                    AdviceMessage = "Ход отклонён. Повторите расчёт.";
                    return;
                }
            }
            while (IsComputerTurn);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (Exception)
        {
            if (!token.IsCancellationRequested)
                AdviceMessage = "Не удалось рассчитать ход. Попробуйте ещё раз.";
        }
        finally
        {
            if (_calculation == request)
                _calculation = null;
        }
    }

    private void Refresh(bool nextPlayerPassed = false)
    {
        IsGameOver = _game.IsOver;
        IsComputerTurn = !IsGameOver && AgainstComputer && _game.CurrentPlayer == Cell.White;
        AdviceMessage = "";
        UpdateCells();
        UpdateStatus(nextPlayerPassed);
    }

    private void UpdateCells()
    {
        HashSet<Position> valid = IsGameOver ? [] : _game.ValidMoves().ToHashSet();
        foreach (var cell in Cells)
        {
            cell.IsHint = false;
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
