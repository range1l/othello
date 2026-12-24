using System.Windows;
using Othello.App.ViewModels;
using Othello.Core;
using Othello.Core.AI;

namespace Othello.App;

public partial class MainWindow : Window
{
    public MainWindow() : this(new MainViewModel(() => new OthelloGame(), new MinimaxAdvisor()))
    {
    }

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Closed += (_, _) => viewModel.Dispose();
    }

    private void OnFlipCompleted(object? sender, EventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
            viewModel.FinishFlip();
    }
}
