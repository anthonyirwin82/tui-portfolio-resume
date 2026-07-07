using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PortfolioResumeTui.Entity;
using PortfolioResumeTui.Models;

namespace PortfolioResumeTui.ViewModels;

public partial class EducationViewModel : ViewModelBase
{
    private static SettingsModel settings = SettingsModel.Load();
    [ObservableProperty] private String educationTitle = $"{settings.FirstName}'s Education";
    [ObservableProperty] private ObservableCollection<EducationEntry> educationEntries;

    public EducationViewModel()
    {
        EducationEntries = new ObservableCollection<EducationEntry>(EducationModel.Load());
    }

}