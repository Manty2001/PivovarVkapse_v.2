namespace PivovarVkapse;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}
	private void OnExploreClicked(object sender, EventArgs e)
	{
		if (Shell.Current != null)
		{
			Shell.Current.CurrentItem = Shell.Current.Items[1];
		}
	}
}