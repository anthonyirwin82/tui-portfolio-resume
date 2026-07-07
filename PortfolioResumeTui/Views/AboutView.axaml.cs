using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace PortfolioResumeTui.Views;

public partial class AboutView : UserControl
{
    public String GeneralTabText { get; set; } = string.Empty;
    public AboutView()
    {
        InitializeComponent();
    }
}