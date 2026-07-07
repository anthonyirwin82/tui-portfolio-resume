using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PortfolioResumeTui.Entity;
using PortfolioResumeTui.Models;

namespace PortfolioResumeTui.ViewModels;

public partial class OpenSourceViewModel : ViewModelBase
{
    private static SettingsModel settings = SettingsModel.Load();
    [ObservableProperty] private string openSourceTitle = $"{settings.FirstName}'s Open Source Contributions";
    [ObservableProperty] private ObservableCollection<OpenSourceEntry> openSourceEntries;

    public OpenSourceViewModel()
    {
        OpenSourceEntries = new ObservableCollection<OpenSourceEntry>(OpenSourceModel.Load());
    }
}
