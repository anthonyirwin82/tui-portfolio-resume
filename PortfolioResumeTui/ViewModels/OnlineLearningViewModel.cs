using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PortfolioResumeTui.Entity;
using PortfolioResumeTui.Models;

namespace PortfolioResumeTui.ViewModels;

public partial class OnlineLearningViewModel : ViewModelBase
{
    private static SettingsModel settings = SettingsModel.Load();
    [ObservableProperty] private string onlineLearningTitle = $"{settings.FirstName}'s Online Learning";
    [ObservableProperty] private string pageDescription;
    [ObservableProperty] private ObservableCollection<OnlineProviderEntry> providers;

    public OnlineLearningViewModel()
    {
        PageDescription = OnlineLearningModel.LoadDescription();
        Providers = new ObservableCollection<OnlineProviderEntry>(OnlineLearningModel.LoadProviders());
    }
}
