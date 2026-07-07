using CommunityToolkit.Mvvm.ComponentModel;

namespace PortfolioResumeTui.ViewModels;

using PortfolioResumeTui.Models;

public partial class QuitViewModel : ViewModelBase
{
    [ObservableProperty] private String quitTitle = "Quit Application";
    [ObservableProperty] private String quitText = GetData.GetText("Quit.txt");
}