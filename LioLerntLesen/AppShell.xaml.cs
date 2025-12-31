using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Platform;

namespace LioLerntLesen
{
    public partial class AppShell : Shell
    {
        public static AppShell? Instance { get; private set; }
        public AppShell()
        {
            InitializeComponent();
            Instance = this;
            //var isDark = AppInfo.RequestedTheme == AppTheme.Dark;
            //SetStatusBarContent(Color.FromArgb(Constants.MinecraftGreen),
            //    isDark ? StatusBarStyle.LightContent : StatusBarStyle.DarkContent);
        }

//        private void SetStatusBarContent(Color color, StatusBarStyle style)
//        {
//#pragma warning disable CA1416 // Validate platform compatibility
//            StatusBar.SetColor(color);
//            StatusBar.SetStyle(style);
//#pragma warning restore CA1416 
//        }
    }
}
