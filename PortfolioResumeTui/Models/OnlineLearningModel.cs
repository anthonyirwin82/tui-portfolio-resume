using System.Text.Json;
using PortfolioResumeTui.Entity;

namespace PortfolioResumeTui.Models;

public static class OnlineLearningModel
{
    public static string LoadDescription()
    {
        return GetData.GetText("OnlineLearning.txt");
    }

    public static List<OnlineProviderEntry> LoadProviders()
    {
        var data = GetData.GetText("OnlineProviders.json");
        return JsonSerializer.Deserialize<List<OnlineProviderEntry>>(data) ?? [];
    }
}
