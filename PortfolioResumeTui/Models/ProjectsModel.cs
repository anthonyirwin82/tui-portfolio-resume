using System.Text.Json;
using PortfolioResumeTui.Entity;

namespace PortfolioResumeTui.Models;

public static class ProjectsModel
{
    public static List<ProjectEntry> Load()
    {
        var data = GetData.GetText("Projects.json");
        var entries = JsonSerializer.Deserialize<List<ProjectEntry>>(data) ?? [];
        foreach (var entry in entries)
            entry.Description = GetData.GetText(entry.DescriptionFilename);
        return entries;
    }
}
