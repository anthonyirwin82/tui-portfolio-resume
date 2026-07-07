using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PortfolioResumeTui.Entity;
using PortfolioResumeTui.Models;

namespace PortfolioResumeTui.ViewModels;

public partial class EmploymentViewModel : ViewModelBase
{
    private static SettingsModel settings = SettingsModel.Load();
    [ObservableProperty] private String employmentTitle = $"{settings.FirstName}'s Employment";
    [ObservableProperty] private ObservableCollection<EmploymentEntry> employmentEntries;

    public EmploymentViewModel()
    {
        EmploymentEntries = new ObservableCollection<EmploymentEntry>(EmploymentModel.Load());
    }
}