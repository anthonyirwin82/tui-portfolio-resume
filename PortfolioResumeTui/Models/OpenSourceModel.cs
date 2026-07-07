using System.Text.Json;
using PortfolioResumeTui.Entity;

namespace PortfolioResumeTui.Models;

public static class OpenSourceModel
{
    public static List<OpenSourceEntry> Load()
    {
        var data = GetData.GetText("OpenSource.json");
        var entries = JsonSerializer.Deserialize<List<OpenSourceEntry>>(data) ?? [];
        foreach (var entry in entries)
            entry.Description = GetData.GetText(entry.DescriptionFilename);
        return entries;
    }
}
