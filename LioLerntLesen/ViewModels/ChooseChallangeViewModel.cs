using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LioLerntLesen.Base;
using LioLerntLesen.Helpers;
using LioLerntLesen.Interfaces;
using LioLerntLesen.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace LioLerntLesen.ViewModels
{
    public partial class ChooseChallangeViewModel : BaseViewModel
    {
        private readonly IShellNavigationService navigationService;
        [ObservableProperty] private ObservableCollection<Options> options;
        [ObservableProperty] private Options? selectedOption = new();
        private readonly string optionsPage;
        public ChooseChallangeViewModel(string optionsPage)
        {
            this.optionsPage = optionsPage;
            navigationService = IPlatformApplication.Current?.Services.GetService<IShellNavigationService>()!;
            if (optionsPage == Constants.ChooseSentenceChallangePageRoute)
                LoadSentenceOptions();
            else
                LoadWordOptions();
        }

        private void LoadSentenceOptions()
        {
            var list = AlphabetOptionsManager.CreateSentenceOptions();
            Options = new ObservableCollection<Options>(list);
        }

        private void LoadWordOptions()
        {
            var list = AlphabetOptionsManager.CreateWordOptions();
            Options = new ObservableCollection<Options>(list);
        }

        [RelayCommand]
        private async Task HandleSelectionChanged()
        {
            if (SelectedOption is null)
                return;
            try
            {
                string letter = SelectedOption.Option.Last().ToString();
                bool isSentence = optionsPage == Constants.ChooseSentenceChallangePageRoute;

                Debug.WriteLine($"Selected: {letter}, Mode: {(isSentence ? "Satz" : "Wort")}");
                if (isSentence)
                    await navigationService.NavigateTo($"{Constants.SentenceChallengePageRoute}?letter={letter}&mode=sentence");
                else
                    await navigationService.NavigateTo($"{Constants.WordChallengePageRoute}?letter={letter}&mode=word");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in HandleSelectionChanged: {ex.Message}");
            }
        }
    }
}
