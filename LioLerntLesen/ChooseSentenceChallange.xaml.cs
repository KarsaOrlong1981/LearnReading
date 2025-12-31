namespace LioLerntLesen;

public partial class ChooseSentenceChallange : ContentPage
{
	public ChooseSentenceChallange()
	{
		InitializeComponent();
		BindingContext = new ViewModels.ChooseChallangeViewModel(
			Constants.ChooseSentenceChallangePageRoute);
    }
}