using Othello.Core;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Othello.App.ViewModels;

public partial class CellViewModel : ReactiveObject
{
    public int Row { get; }
    public int Col { get; }

    [Reactive] private Cell _state;
    [Reactive] private Cell _flipFrom;
    [Reactive] private bool _isValidMove;
    [Reactive] private bool _isHint;

    public CellViewModel(int row, int col)
    {
        Row = row;
        Col = col;
    }
}
