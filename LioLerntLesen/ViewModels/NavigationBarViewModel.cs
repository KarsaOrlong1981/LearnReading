using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LioLerntLesen.Base;
using LioLerntLesen.Interfaces;

namespace LioLerntLesen.ViewModels
{
    public partial class NavigationBarViewModel : BaseViewModel
    {
        [ObservableProperty] private string title;

        [ObservableProperty]
        private bool canGoBack = true;

        private IShellNavigationService shellNavigationService;

        public NavigationBarViewModel()
        {
            this.shellNavigationService = IPlatformApplication.Current?.Services.GetService<IShellNavigationService>()!;
            this.shellNavigationService?.NavigationChanged += ShellNavigationService_NavigationChanged;
        }

        private void ShellNavigationService_NavigationChanged(object? sender, ShellNavigatedEventArgs e)
        {
            var tempTitle = GetPageTitle(e.Current.Location.OriginalString);
            Title = tempTitle;
        }

        private string GetPageTitle(string locationUri)
        {
            CanGoBack = true;
            var result = string.Empty;
            var location = locationUri.Split('/').Last();
            if (location == "MainPage")
            {
                result = "Optionen";
                CanGoBack = false;
            }
            else if (location == Constants.WordChallengePageRoute)
            {
                result = "Wort Herausforderung";
            }
            else if (location == Constants.SentenceChallengePageRoute)
            {
                result = "Satz Herausforderung";
            }
            else if (location == Constants.ChooseWordChallangePageRoute)
            {
                result = "Wörter Auswahl";
            }
            else if (location == Constants.ChooseSentenceChallangePageRoute)
            {
                result = "Satz Auswahl";
            }
            else if (location == Constants.RonaldoPageRoute)
            {
                result = "Ronaldo SUIIIIIIIIIIIII";
            }

            return result;
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await shellNavigationService.GoBack();
        }
    }

}
