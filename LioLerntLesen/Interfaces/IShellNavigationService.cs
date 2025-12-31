
namespace LioLerntLesen.Interfaces
{
    public interface IShellNavigationService
    {
        event EventHandler<ShellNavigatedEventArgs> NavigationChanged;
        Task NavigateTo(string url);
        Task GoBack();
    }
}
