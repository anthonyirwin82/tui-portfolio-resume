using Avalonia.Controls;
using PortfolioResumeTui.ViewModels;
using PortfolioResumeTui.Views;

namespace PortfolioResumeTui.Models;

public class MenuOptionsModel
{
    public static List<String> MenuOptions = new()
    {
        "About",
        "Projects",
        "Open Source",
        "Online Learning",
        "Education",
        "Employment",
        "Quit"
    };

    public static ViewModelBase GetMenuOption(String option)
    {
        switch (option)
        {
            case "About":
                return new AboutViewModel();
            case "Projects":
                return new ProjectsViewModel();
            case "Open Source":
                return new OpenSourceViewModel();
            case "Online Learning":
                return new OnlineLearningViewModel();
            case "Education":
                return new EducationViewModel();
            case "Employment":
                return new EmploymentViewModel();
            case "Quit":
                return new QuitViewModel();
            default:
                return new AboutViewModel();
        }
    }
    
}