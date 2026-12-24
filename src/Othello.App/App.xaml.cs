using System.Windows;
using ReactiveUI.Builder;

namespace Othello.App;

public partial class App : Application
{
    public App()
    {
        RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
    }
}
