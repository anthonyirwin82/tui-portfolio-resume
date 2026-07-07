using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PortfolioResumeTui.Models;

namespace PortfolioResumeTui.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private static SettingsModel settings = SettingsModel.Load();
    
    [ObservableProperty] private ViewModelBase currentPage = null!;
    
    [ObservableProperty] private String appTitle = $"{settings.FullName}'s TUI Portfolio and Resume App";
    [ObservableProperty] private List<String> menuOptions = MenuOptionsModel.MenuOptions;
    
    [ObservableProperty] private string? selectedMenuItem;

    // This method automatically runs whenever SelectedMenuItem changes
    partial void OnSelectedMenuItemChanged(string? value)
    {
        if (value != null)
        {
            CurrentPage = MenuOptionsModel.GetMenuOption(value);
        }
    }

    public MainViewModel()
    {
        OnSelectedMenuItemChanged("About");
    }
}