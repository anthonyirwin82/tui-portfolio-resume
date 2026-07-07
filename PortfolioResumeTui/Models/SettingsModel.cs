using System.Text.Json;

namespace PortfolioResumeTui.Models;

public class SettingsModel
{
    public String FirstName { get; set; } = string.Empty;
    public String FullName { get; set; } = string.Empty;
    public String Location { get; set; } = string.Empty;
    public String Email { get; set; } = string.Empty;
    public String Phone { get; set; } = string.Empty;
    public String Website { get; set; } = string.Empty;
    public String GitRepository { get; set; } = string.Empty;
    public bool ShowEmail { get; set; }
    public bool ShowPhone { get; set; }

    public static SettingsModel Load()
    {
        var data = GetData.GetText("Settings.json");
        return JsonSerializer.Deserialize<SettingsModel>(data) ?? new SettingsModel();
    }

}
