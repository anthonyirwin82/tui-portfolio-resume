namespace PortfolioResumeTui;

using Avalonia.Platform;

public class GetData
{
    public static String GetText(String filename)
    {
        var uri = new Uri($"avares://{nameof(PortfolioResumeTui)}/Data/" + filename);
        using (var stream = AssetLoader.Open(uri))
        using (var reader = new StreamReader(stream))
        {
            return reader.ReadToEnd();
        }
    }
}