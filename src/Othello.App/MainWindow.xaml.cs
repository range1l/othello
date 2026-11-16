using System.Windows;
using Othello.App.ViewModels;

namespace Othello.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
