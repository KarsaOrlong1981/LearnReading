namespace LioLerntLesen;

public partial class ChooseWordsChallange : ContentPage
{
	public ChooseWordsChallange()
	{
		InitializeComponent();
		BindingContext = new ViewModels.ChooseChallangeViewModel(
			Constants.ChooseWordChallangePageRoute);
    }
}