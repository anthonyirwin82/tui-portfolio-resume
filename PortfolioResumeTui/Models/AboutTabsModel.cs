using System.Text.Json;
using PortfolioResumeTui.Entity;

namespace PortfolioResumeTui.Models;

public static class AboutTabsModel
{
    public static List<Tab> Load()
    {
        var data = GetData.GetText("AboutTabs.json");
        var tabs = JsonSerializer.Deserialize<List<Tab>>(data) ?? [];
        foreach (var tab in tabs)
            tab.Content = GetData.GetText(tab.ContentFilename);
        return tabs;
    }
}