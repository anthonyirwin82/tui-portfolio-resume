using System.Text.Json;
using PortfolioResumeTui.Entity;

namespace PortfolioResumeTui.Models;

public static class EmploymentModel
{
    public static List<EmploymentEntry> Load()
    {
        var data = GetData.GetText("Employment.json");
        var entries = JsonSerializer.Deserialize<List<EmploymentEntry>>(data) ?? [];
        foreach (var entry in entries)
            entry.Description = GetData.GetText(entry.DescriptionFilename);
        return entries;
    }
}