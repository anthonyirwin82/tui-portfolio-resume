using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace PortfolioResumeTui.Views;

public partial class QuitView : UserControl
{
    public QuitView()
    {
        InitializeComponent();
    }
    
    private void OnQuit(object sender, RoutedEventArgs e)
    {
        var lifetime = Application.Current!.ApplicationLifetime as IControlledApplicationLifetime;
        lifetime!.Shutdown();
    }
}