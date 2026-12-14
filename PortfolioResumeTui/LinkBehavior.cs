using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace PortfolioResumeTui;

/// <summary>
/// Attached behaviour that turns a <see cref="TextBlock"/> into an activatable
/// hyperlink. Set it from XAML like:
///
///     &lt;TextBlock local:LinkBehavior.Url="{Binding Website}" /&gt;
///
/// The element becomes focusable and underlined, and the URL is opened when the
/// user clicks it with the mouse or presses Enter/Space while it is focused.
/// Because mouse support is not guaranteed in every terminal (and is off by
/// default in many Consolonia setups), the keyboard path is the reliable one
/// and also works over SSH.
/// </summary>
public static class LinkBehavior
{
    public static readonly AttachedProperty<string?> UrlProperty =
        AvaloniaProperty.RegisterAttached<TextBlock, string?>("Url", typeof(LinkBehavior));

    static LinkBehavior()
    {
        UrlProperty.Changed.AddClassHandler<TextBlock>(OnUrlChanged);
    }

    public static string? GetUrl(TextBlock element) => element.GetValue(UrlProperty);

    public static void SetUrl(TextBlock element, string? value) => element.SetValue(UrlProperty, value);

    private static void OnUrlChanged(TextBlock textBlock, AvaloniaPropertyChangedEventArgs args)
    {
        // Avoid double-subscribing if the URL changes more than once.
        textBlock.PointerPressed -= OnPointerPressed;
        textBlock.KeyDown -= OnKeyDown;

        var url = args.NewValue as string;
        if (string.IsNullOrWhiteSpace(url))
            return;

        textBlock.Focusable = true;
        textBlock.Cursor = new Cursor(StandardCursorType.Hand);
        textBlock.TextDecorations = Avalonia.Media.TextDecorations.Underline;

        textBlock.PointerPressed += OnPointerPressed;
        textBlock.KeyDown += OnKeyDown;
    }

    private static void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is TextBlock { } textBlock)
            Activate(textBlock);

        e.Handled = true;
    }

    private static void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Enter or Key.Space))
            return;

        if (sender is TextBlock textBlock)
            Activate(textBlock);

        e.Handled = true;
    }

    private static void Activate(TextBlock textBlock)
    {
        var url = GetUrl(textBlock);
        if (!string.IsNullOrWhiteSpace(url))
            UrlLauncher.Open(url);
    }
}
