using Microsoft.Maui.ApplicationModel;

namespace MauiApp2.Services;

public static class NativeChrome
{
    public static void Apply(string statusHex, string navigationHex)
    {
        try
        {
#if ANDROID
            var window = Platform.CurrentActivity?.Window;
            if (window is null)
                return;

            window.SetStatusBarColor(Android.Graphics.Color.ParseColor(statusHex));
            window.SetNavigationBarColor(Android.Graphics.Color.ParseColor(navigationHex));
#endif
            HideTabBar();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    public static void HideTabBar()
    {
        try
        {
#if ANDROID
            var decor = Platform.CurrentActivity?.Window?.DecorView;
            if (decor is not null)
                HideBottomNavigation(decor);
#endif
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

#if ANDROID
    static void HideBottomNavigation(Android.Views.View view)
    {
        if (view.GetType().Name.Contains("BottomNavigation", StringComparison.Ordinal))
        {
            view.Visibility = Android.Views.ViewStates.Gone;
            if (view.LayoutParameters is not null)
            {
                view.LayoutParameters.Height = 0;
                view.RequestLayout();
            }
        }

        if (view is not Android.Views.ViewGroup group)
            return;

        for (var i = 0; i < group.ChildCount; i++)
        {
            var child = group.GetChildAt(i);
            if (child is not null)
                HideBottomNavigation(child);
        }
    }
#endif
}
