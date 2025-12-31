using LioLerntLesen.ViewModels;

namespace LioLerntLesen;

public partial class WordsChallangePage : ContentPage
{
    private readonly WordChallangeViewModel _vm;

    public WordsChallangePage()
	{
		InitializeComponent();
        _vm = new WordChallangeViewModel();
        BindingContext = _vm;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Asynchrones Aufräumen sicher auf dem Dispatcher starten
        if (_vm is IAsyncDisposable asyncDisposable)
        {
            // Fire-and-forget, aber Dispatcher stellt sicher, dass der Kontext richtig ist
            Dispatcher.Dispatch(async () =>
            {
                try
                {
                    await asyncDisposable.DisposeAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error disposing VM: {ex}");
                }
            });
        }
    }
}