using LioLerntLesen.ViewModels;

namespace LioLerntLesen.Controls;

public partial class NavigationBar : ContentView
{
	public NavigationBar()
	{
		InitializeComponent();
		BindingContext = IPlatformApplication.Current?.Services?.GetService<NavigationBarViewModel>();
    }
}