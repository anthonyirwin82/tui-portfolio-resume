using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using PortfolioResumeTui.Models;
using PortfolioResumeTui.ViewModels;
using PortfolioResumeTui.Views;

namespace PortfolioResumeTui
{
    public partial class MainView : Window
    {
        public MainView()
        {
            InitializeComponent();

            UrlLauncher.StatusChanged += message =>
            {
                StatusText.Text = message;
                StatusBar.IsVisible = true;
            };
        }

        private void OnExit(object sender, RoutedEventArgs e)
        {
            var lifetime = Application.Current!.ApplicationLifetime as IControlledApplicationLifetime;
            lifetime!.Shutdown();
        }
        
        private void OnThemeVariantLightMenuClick(object sender, RoutedEventArgs e)
        {
            RequestedThemeVariant = ThemeVariant.Light;
            LightMenuItem.IsChecked = true;
            DarkMenuItem.IsChecked = false;
        }

        private void OnThemeVariantDarkMenuClick(object sender, RoutedEventArgs e)
        {
            RequestedThemeVariant = ThemeVariant.Dark;
            LightMenuItem.IsChecked = false;
            DarkMenuItem.IsChecked = true;
        }
    }
}