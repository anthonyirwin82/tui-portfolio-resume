using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PortfolioResumeTui.Entity;
using PortfolioResumeTui.Models;

namespace PortfolioResumeTui.ViewModels;

public partial class ProjectsViewModel : ViewModelBase
{
    private static SettingsModel settings = SettingsModel.Load();
    [ObservableProperty] private String projectsTitle = $"{settings.FirstName}'s Projects";
    [ObservableProperty] private ObservableCollection<ProjectEntry> projectEntries;

    public ProjectsViewModel()
    {
        ProjectEntries = new ObservableCollection<ProjectEntry>(ProjectsModel.Load());
    }
}
