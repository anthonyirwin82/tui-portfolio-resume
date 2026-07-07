namespace PortfolioResumeTui.Entity;

public class OpenSourceEntry
{
    public string Name { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string GitRepo { get; set; } = string.Empty;
    public string[] TechUsed { get; set; } = [];
    public string DescriptionFilename { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool HasWebsite => !string.IsNullOrEmpty(Website);
    public bool HasGitRepo => !string.IsNullOrEmpty(GitRepo);
}
