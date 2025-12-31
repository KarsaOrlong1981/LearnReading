using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.Core.View;
using CommunityToolkit.Maui.Core.Extensions;
using Microsoft.Maui.Platform;

namespace LioLerntLesen
{
    [Activity(
        Theme = "@style/Maui.SplashTheme", 
        MainLauncher = true, 
        LaunchMode = LaunchMode.SingleTop,
        ScreenOrientation = ScreenOrientation.Portrait,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        public static MainActivity? CurrentMainActivity { get; private set; }
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            CurrentMainActivity = this;
        }

        protected override void OnPostCreate(Bundle? savedInstanceState)
        {
            base.OnPostCreate(savedInstanceState);
            SetSystemBarsAppearance(Constants.MinecraftGreen, AppInfo.Current.RequestedTheme == AppTheme.Dark);
        }

        protected override void OnResume()
        {
            base.OnResume();
            SetSystemBarsAppearance(Constants.MinecraftGreen, AppInfo.Current.RequestedTheme == AppTheme.Dark);
        }

        private static void SetSystemBarsAppearance(string navigationBarHexColor, bool isDarkMode)
        {
            try
            {
                var activity = MainActivity.CurrentMainActivity;
                if (activity?.Window == null)
                    return;

                var window = activity.Window;
                var windowInsetsController = new WindowInsetsControllerCompat(window, window.DecorView);
                var navBarColor = Color.FromArgb(navigationBarHexColor).ToPlatform();

                bool isDark = isDarkMode;

                if (OperatingSystem.IsAndroidVersionAtLeast(35))
                {
                    windowInsetsController.AppearanceLightNavigationBars = !isDark;
                    windowInsetsController.AppearanceLightStatusBars = !isDark;
                    window.DecorView.SetBackgroundColor(navBarColor);
                    bool flag = navBarColor == Android.Graphics.Color.Transparent;
                    if (flag)
                    {
                        window.ClearFlags(WindowManagerFlags.DrawsSystemBarBackgrounds);
                        window.SetFlags(WindowManagerFlags.LayoutNoLimits, WindowManagerFlags.LayoutNoLimits);
                    }
                    else
                    {
                        window.ClearFlags(WindowManagerFlags.LayoutNoLimits);
                        window.SetFlags(WindowManagerFlags.DrawsSystemBarBackgrounds, WindowManagerFlags.DrawsSystemBarBackgrounds);
                    }

                    WindowCompat.SetDecorFitsSystemWindows(window, !flag);
                }
                else
                {
                    if (Build.VERSION.SdkInt >= BuildVersionCodes.M)
                    {
                        window.SetNavigationBarColor(navBarColor);
                    }
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
