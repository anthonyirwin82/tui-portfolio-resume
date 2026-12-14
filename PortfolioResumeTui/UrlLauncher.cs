using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace PortfolioResumeTui;

/// <summary>
/// Opens URLs from a terminal (Consolonia) application.
///
/// Consolonia does not provide a working ILauncher, so this helper decides how
/// to open a URL based on the environment:
///
///  * Local desktop session - launch the native browser via the OS opener
///    (xdg-open / open / explorer / wslview) so a real browser window opens.
///
///  * SSH session - there is normally no browser on the machine running the app
///    (the remote server), so launching the OS opener would do nothing useful.
///    Instead we set the clipboard of the *local* terminal using an OSC 52
///    escape sequence. OSC 52 travels over the SSH stream and is honoured by
///    modern terminals (Windows Terminal, iTerm2, kitty, WezTerm, GNOME
///    Terminal, VS Code, ...), so the URL ends up on the user's own clipboard
///    ready to paste into a browser.
///
/// A short, human readable status message is raised via <see cref="StatusChanged"/>.
/// Note: escape sequences are only ever written to the terminal on SSH sessions.
/// On a local desktop they would corrupt Consolonia's rendering, so the local
/// path relies on the native opener (or, failing that, the local clipboard).
/// </summary>
public static class UrlLauncher
{
    /// <summary>Raised whenever a URL is activated so the UI can show feedback.</summary>
    public static event Action<string>? StatusChanged;

    /// <summary>True when the process appears to be running over an SSH session.</summary>
    public static bool IsSshSession =>
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SSH_CONNECTION")) ||
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SSH_CLIENT")) ||
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SSH_TTY"));

    /// <summary>True when the platform is Windows Subsystem for Linux.</summary>
    public static bool IsWsl =>
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WSL_DISTRO_NAME")) ||
        (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) &&
         Environment.GetEnvironmentVariable("WSL_INTEROP") is not null);

    /// <summary>
    /// Open the supplied URL.
    /// </summary>
    /// <returns>A short human readable status message describing what happened.</returns>
    public static string Open(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return "No URL to open.";

        url = url.Trim();

        var openedLocally = false;
        if (!IsSshSession)
            openedLocally = TryOpenNative(url);

        if (openedLocally)
        {
            StatusChanged?.Invoke($"Opened {url} in your browser.");
            return $"Opened {url} in your browser.";
        }

        // We did not open a browser window (SSH session, or no opener available).
        string message;
        if (IsSshSession)
        {
            // No browser on the remote host: push the URL to the *client* terminal
            // clipboard via OSC 52. This travels over the SSH stream and lands on
            // the user's local clipboard. Only ever emitted for SSH sessions, since
            // writing escape sequences to /dev/tty while Consolonia is drawing on a
            // local desktop corrupts the screen.
            TryCopyToTerminalClipboard(url);
            message = $"Copied {url} to your clipboard - paste it into a browser.";
        }
        else
        {
            // Local session but no opener worked: fall back to the local clipboard.
            var copied = TryCopyToClipboard(url);
            message = copied
                ? $"Copied {url} to your clipboard - paste it into a browser."
                : $"Could not open or copy {url}.";
        }

        StatusChanged?.Invoke(message);
        return message;
    }

    /// <summary>
    /// Attempt to open the URL using the native OS opener. Returns false when no
    /// opener is available (for example, on a headless SSH server).
    /// </summary>
    private static bool TryOpenNative(string url)
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                // UseShellExecute lets the shell launch the default browser. It
                // does not attach to our console, so it will not scribble over
                // Consolonia's rendering.
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                return true;
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return StartIfPresent("open", url);

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                if (IsWsl && StartIfPresent("wslview", url))
                    return true;
                if (StartIfPresent("xdg-open", url))
                    return true;
                if (StartIfPresent("gio", "open", url))
                    return true;
                if (StartIfPresent("sensible-browser", url))
                    return true;
            }
        }
        catch
        {
            // Ignore and fall through to the clipboard fallback.
        }

        return false;
    }

    private static bool StartIfPresent(string fileName, params string[] args)
    {
        try
        {
            var psi = new ProcessStartInfo(fileName)
            {
                UseShellExecute = false,
                // Fully detach stdio from our console: redirect all three streams
                // so neither the opener nor the browser it spawns can write to the
                // terminal that Consolonia is drawing on.
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            foreach (var arg in args)
                psi.ArgumentList.Add(arg);

            using var process = Process.Start(psi);
            return process is not null;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Set the terminal clipboard using OSC 52. Written to /dev/tty (not stdout)
    /// so it does not interfere with Consolonia's screen buffer, and so it works
    /// through an SSH connection by targeting the client terminal.
    /// </summary>
    private static void TryCopyToTerminalClipboard(string text)
    {
        try
        {
            var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
            // ESC ] 52 ; c ; <base64> BEL
            var sequence = $"\u001b]52;c;{payload}\u0007";

            // /dev/tty is the controlling terminal; available on Linux/macOS.
            // On Windows there is no /dev/tty, so skip (native open is used there).
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;

            const string ttyPath = "/dev/tty";
            if (!File.Exists(ttyPath))
                return;

            using var tty = new FileStream(ttyPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
            var bytes = Encoding.ASCII.GetBytes(sequence);
            tty.Write(bytes, 0, bytes.Length);
            tty.Flush();
        }
        catch
        {
            // No terminal / unsupported; ignore.
        }
    }

    private static bool TryCopyToClipboard(string text)
    {
        try
        {
            TextCopy.ClipboardService.SetText(text);
            return true;
        }
        catch
        {
            // No clipboard available (common over SSH); ignore.
            return false;
        }
    }
}
