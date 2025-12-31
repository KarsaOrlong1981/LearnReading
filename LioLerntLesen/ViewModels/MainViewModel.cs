using CommunityToolkit.Mvvm.Input;
using LioLerntLesen.Base;
using LioLerntLesen.Interfaces;

namespace LioLerntLesen.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private readonly IShellNavigationService shellNavigationService;
        public MainViewModel(IShellNavigationService shellNavigationService)
        {
            this.shellNavigationService = shellNavigationService;
        }

        [RelayCommand]
        private async Task NavigateTo(string url)
        {
            await shellNavigationService.NavigateTo(url);
        }
    }
}
