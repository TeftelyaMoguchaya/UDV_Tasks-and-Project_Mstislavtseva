using MauiApp2.Services;

namespace MauiApp2.Controls;

public partial class BottomNavBar : ContentView
{
    public static readonly BindableProperty ActiveTabProperty =
        BindableProperty.Create(nameof(ActiveTab), typeof(string), typeof(BottomNavBar), "");

    public BottomNavBar()
    {
        InitializeComponent();
        Loaded += (_, _) => NativeChrome.Apply("#C5D2EC", "#AEC0E6");
    }

    public string ActiveTab
    {
        get => (string)GetValue(ActiveTabProperty);
        set => SetValue(ActiveTabProperty, value);
    }

    void OnRoutesTapped(object? sender, TappedEventArgs e) => Open("routes");
    void OnWalksTapped(object? sender, TappedEventArgs e) => Open("walks");
    void OnMapTapped(object? sender, TappedEventArgs e) => Open("map");
    void OnSearchTapped(object? sender, TappedEventArgs e) => Open("search");
    void OnProfileTapped(object? sender, TappedEventArgs e) => Open("profile");

    void Open(string route)
    {
        if (string.Equals(ActiveTab, route, StringComparison.Ordinal))
            return;

        _ = AppNavigation.Go($"//{route}");
    }
}
