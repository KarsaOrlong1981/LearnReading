using Android.Views;
using AndroidX.Activity;
using AndroidX.Fragment.App;
using Microsoft.Maui.LifecycleEvents;
using Microsoft.Maui.Platform;

namespace LioLerntLesen.Droid.Extensions
{
    public static class MauiProgramExtensions
    {
        public static MauiAppBuilder ConfigureStatusBarAndNavigationBarColorsForModalPages(this MauiAppBuilder builder)
        {
            builder.ConfigureLifecycleEvents(a =>
            {
                a.AddAndroid(builder =>
                {
                    builder.OnCreate((activity, bundle) =>
                    {
                        if (activity is not ComponentActivity componentActivity)
                        {
                            return;
                        }
                        componentActivity.GetFragmentManager()?.RegisterFragmentLifecycleCallbacks(new MyFragmentLifecycleCallbacks((fm, f) =>
                        {
                            if (f is AndroidX.Fragment.App.DialogFragment dialogFragment)
                            {
                                var activity = Platform.CurrentActivity;

                                if (activity is null)
                                {
                                    return;
                                }

                                var statusBarColor = Microsoft.Maui.Graphics.Color.FromArgb(Constants.MinecraftGreen).ToPlatform();
                                var navigationBarColor = Microsoft.Maui.Graphics.Color.FromArgb(Constants.MinecraftGreen).ToPlatform();
                                var platformStatusBarColor = new Android.Graphics.Color(statusBarColor);
                                var platformNavigationBarColor = new Android.Graphics.Color(navigationBarColor);

                                var dialog = dialogFragment.Dialog;
                                if (dialog is null)
                                {
                                    return;
                                }

                                var window = dialog.Window;
                                if (window is null)
                                {
                                    return;
                                }
                                dialog.Window.SetStatusBarColor(platformStatusBarColor);
                                dialog.Window.SetNavigationBarColor(platformNavigationBarColor);

                                bool isColorTransparent = platformStatusBarColor == Android.Graphics.Color.Transparent;
                                if (isColorTransparent)
                                {
                                    window.ClearFlags(WindowManagerFlags.DrawsSystemBarBackgrounds);
                                    window.SetFlags(WindowManagerFlags.LayoutNoLimits, WindowManagerFlags.LayoutNoLimits);
                                }
                                else
                                {
                                    window.ClearFlags(WindowManagerFlags.LayoutNoLimits);
                                    window.SetFlags(WindowManagerFlags.DrawsSystemBarBackgrounds, WindowManagerFlags.DrawsSystemBarBackgrounds);
                                }

#if ANDROID30_0_OR_GREATER
                                window.SetDecorFitsSystemWindows(!isColorTransparent);
#endif
                            }

                        }), false);
                    });
                });
            });

            return builder;
        }

        public class MyFragmentLifecycleCallbacks(Action<AndroidX.Fragment.App.FragmentManager, AndroidX.Fragment.App.Fragment> onFragmentStarted) : FragmentManager.FragmentLifecycleCallbacks
        {
            public override void OnFragmentStarted(FragmentManager fm, AndroidX.Fragment.App.Fragment f)
            {
                onFragmentStarted?.Invoke(fm, f);
                base.OnFragmentStarted(fm, f);
            }
        }
    }
}
