using LioLerntLesen.Interfaces;

namespace LioLerntLesen.Services
{
    public class ShellNavigationService : IShellNavigationService
    {
        public ShellNavigationService()
        {
            RegisterRoutes();
            AppShell.Instance.Navigated += Instance_Navigated;
        }

        public event EventHandler<ShellNavigatedEventArgs> NavigationChanged;

        private void Instance_Navigated(object? sender, ShellNavigatedEventArgs e)
        {
            NavigationChanged?.Invoke(this, e);
        }

        private void RegisterRoutes()
        {
            Routing.RegisterRoute(Constants.ChooseWordChallangePageRoute, typeof(ChooseWordsChallange));
            Routing.RegisterRoute(Constants.ChooseSentenceChallangePageRoute, typeof(ChooseSentenceChallange));
            Routing.RegisterRoute(Constants.WordChallengePageRoute, typeof(WordsChallangePage));
            Routing.RegisterRoute(Constants.SentenceChallengePageRoute, typeof(SentenceChallangePage));
            Routing.RegisterRoute(Constants.RonaldoPageRoute, typeof(RonaldoPage));
        }
        public async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }

        public async Task NavigateTo(string url)
        {
            var stack = Shell.Current.Navigation.NavigationStack.ToArray();
            for (int i = stack.Length - 1; i > 0; i--)
            {
                Shell.Current.Navigation.RemovePage(stack[i]);
            }
            await Shell.Current.GoToAsync(url);
        }
    }
}
