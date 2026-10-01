namespace PivovarVkapse;

public partial class ScannerPage : ContentPage
{
    private FileResult _photoFile;

    public ScannerPage()
    {
        InitializeComponent();
    }

    private async void OnTakePhotoClicked(object sender, EventArgs e)
    {
        // 1. Zkontrolovat a požádat o oprávnění k fotoaparátu
        PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
        }

        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Oprávnění zamítnuto", "Pro pořizování fotek piv je potřeba povolit přístup k fotoaparátu.", "OK");
            return;
        }

        // 2. Spustit fotoaparát
        if (MediaPicker.Default.IsCaptureSupported)
        {
            try
            {
                FileResult photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    _photoFile = photo;
                    var stream = await photo.OpenReadAsync();
                    SelectedImage.Source = ImageSource.FromStream(() => stream);
                    AnalyzeButton.IsEnabled = true;
                    ResultBorder.IsVisible = false;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Chyba", $"Nepodařilo se pořídit fotografii: {ex.Message}", "OK");
            }
        }
    }

    private async void OnPickPhotoClicked(object sender, EventArgs e)
    {
        // 1. Zkontrolovat a požádat o oprávnění k čtení fotek
        PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Photos>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Photos>();
        }

        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Oprávnění zamítnuto", "Pro výběr fotky je potřeba povolit přístup k fotogalerii.", "OK");
            return;
        }

        // 2. Otevřít galerii
        try
        {
            FileResult photo = await MediaPicker.Default.PickPhotoAsync();
            if (photo != null)
            {
                _photoFile = photo;
                var stream = await photo.OpenReadAsync();
                SelectedImage.Source = ImageSource.FromStream(() => stream);
                AnalyzeButton.IsEnabled = true;
                ResultBorder.IsVisible = false;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Chyba", $"Nepodařilo se vybrat fotografii: {ex.Message}", "OK");
        }
    }

    private async void OnAnalyzeClicked(object sender, EventArgs e)
    {
        if (_photoFile == null) return;

        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;
        AnalyzeButton.IsEnabled = false;

        // Simulace volání AI rozpoznávání
        await Task.Delay(2000);

        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;

        ResultTitleLabel.Text = "Nectar of Happiness 17°";
        ResultDescriptionLabel.Text = "Podle etikety se jedná o vlajkovou NEIPA ze Zichovce. Šťavnatá, chmelená odrůdou Citra s tóny tropického ovoce.";
        ResultBorder.IsVisible = true;
        AnalyzeButton.IsEnabled = true;
    }
}