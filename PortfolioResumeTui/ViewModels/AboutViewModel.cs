using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PortfolioResumeTui.Entity;
using PortfolioResumeTui.Models;

namespace PortfolioResumeTui.ViewModels;

public partial class AboutViewModel : ViewModelBase
{
    private static SettingsModel settings = SettingsModel.Load();
    [ObservableProperty] private String aboutTitle = $"About {settings.FirstName}";
    [ObservableProperty] private String location = settings.Location;
    [ObservableProperty] private String website = settings.Website;
    [ObservableProperty] private String email = settings.Email;
    [ObservableProperty] private String phone = settings.Phone;
    [ObservableProperty] private String gitRepo = settings.GitRepository;
    [ObservableProperty] private bool showEmail = settings.ShowEmail;
    [ObservableProperty] private bool showPhone = settings.ShowPhone;
    [ObservableProperty] private ObservableCollection<Tab> tabs;

    public AboutViewModel()
    {
        Tabs = new ObservableCollection<Tab>(AboutTabsModel.Load());
    }

}