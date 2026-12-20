namespace MauiApp2.Services;

public static class AppNavigation
{
    public static async Task Go(string route)
    {
        try
        {
            if (Shell.Current is not null)
                await Shell.Current.GoToAsync(route);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }
}
