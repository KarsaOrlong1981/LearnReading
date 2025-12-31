using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Platform;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace LioLerntLesen
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override void OnStart()
        {
            base.OnStart();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var win = new Window(new AppShell());
            //Dispatcher.Dispatch(() =>
            //{
            //    var isDark = AppInfo.RequestedTheme == AppTheme.Dark;
            //    SetStatusBarContent(Color.FromArgb(Constants.MinecraftGreen),
            //        isDark ? StatusBarStyle.LightContent : StatusBarStyle.DarkContent);
            //});
            return win;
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