using System.Text.Json;
using PortfolioResumeTui.Entity;

namespace PortfolioResumeTui.Models;

public static class EducationModel
{
    public static List<EducationEntry> Load()
    {
        var data = GetData.GetText("Education.json");
        return JsonSerializer.Deserialize<List<EducationEntry>>(data) ?? [];
    }
}