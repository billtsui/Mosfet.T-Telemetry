using Avalonia.Controls;
namespace Mosfet.T_Telemetry.Token;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void WebView_NavigationCompleted(object? sender, WebViewNavigationCompletedEventArgs args)
    {
        if (args.IsSuccess)
        {

        }
    }
}
