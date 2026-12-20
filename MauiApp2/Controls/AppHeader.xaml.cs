using MauiApp2.Models;
using MauiApp2.Services;

namespace MauiApp2.Controls;

public partial class AppHeader : ContentView
{
    public static readonly BindableProperty ShowBackProperty =
        BindableProperty.Create(nameof(ShowBack), typeof(bool), typeof(AppHeader), false);

    public AppHeader()
    {
        InitializeComponent();
        Loaded += (_, _) => NativeChrome.Apply("#C5D2EC", "#AEC0E6");
    }

    public bool ShowBack
    {
        get => (bool)GetValue(ShowBackProperty);
        set => SetValue(ShowBackProperty, value);
    }

    async void OnBackTapped(object? sender, TappedEventArgs e) => await AppNavigation.Go("..");

    async void OnMenuTapped(object? sender, TappedEventArgs e)
    {
        var page = Shell.Current?.CurrentPage;
        if (page is null)
            return;

        var choice = await page.DisplayActionSheet(
            "Woof's Map",
            "Закрыть",
            null,
            "Создать новый маршрут",
            "Показать маршруты",
            "Пустой список",
            "Ошибка загрузки",
            "Ошибка поиска",
            "Выйти");

        var data = MockDataService.Current;
        switch (choice)
        {
            case "Создать новый маршрут":
                await AppNavigation.Go("create-route");
                break;
            case "Показать маршруты":
                data.ForceSearchError = false;
                data.RoutesMode = ListMode.Data;
                await AppNavigation.Go("//routes");
                break;
            case "Пустой список":
                data.RoutesMode = ListMode.Empty;
                await AppNavigation.Go("//routes");
                break;
            case "Ошибка загрузки":
                data.RoutesMode = ListMode.Error;
                await AppNavigation.Go("//routes");
                break;
            case "Ошибка поиска":
                data.ForceSearchError = true;
                await AppNavigation.Go("//search");
                break;
            case "Выйти":
                await AppNavigation.Go("//login");
                break;
        }
    }
}
