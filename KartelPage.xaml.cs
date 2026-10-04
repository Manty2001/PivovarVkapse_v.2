using System.Net.Http;
using System.Text.RegularExpressions;

namespace PivovarVkapse;

public partial class KartelPage : ContentPage
{
    private const string KartelUrl = "https://kartel.pivovarzichovec.cz/";

    public KartelPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await NacistAktualniKartelPivoAsync();
    }

    private async Task NacistAktualniKartelPivoAsync()
    {
        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;

        try
        {
            using HttpClient client = new HttpClient();
            // Nastavíme běžné User-Agent záhlaví, aby web odpověděl správně
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            
            string html = await client.GetStringAsync(KartelUrl);

            // Získání aktuálního měsíce
            DateTime ted = DateTime.Now;
            string cisloMesice = ted.ToString("MM");
            string nazevMesice = ted.ToString("MMMM", new System.Globalization.CultureInfo("cs-CZ"));
            nazevMesice = char.ToUpper(nazevMesice[0]) + nazevMesice.Substring(1);

            MonthNumberLabel.Text = cisloMesice;
            MonthNameLabel.Text = nazevMesice;

            // Jednoduchý regex pro vytažení textu piva pro aktuální měsíc
            // Pokud na webu najde text měsíce, vytáhne k němu popis
            var match = Regex.Match(html, @"V\s+" + nazevMesice.ToLower() + @"\s+ochutnáte\s+([^<]+)", RegexOptions.IgnoreCase);

            if (match.Success)
            {
                BeerDescriptionLabel.Text = $"V {nazevMesice.ToLower()} ochutnáte {match.Groups[1].Value.Trim()}";
            }
            else
            {
                // Záložní zobrazení, pokud je struktura webu jiná
                BeerDescriptionLabel.Text = $"V tomto měsíci ({nazevMesice}) ochutnáte speciál z řady Kartel Zichovec přímo na pípě partnerů!";
            }
        }
        catch (Exception)
        {
            // Pokud není připojení k internetu, zobrazíme aktuální nastavený měsíc
            DateTime ted = DateTime.Now;
            MonthNumberLabel.Text = ted.ToString("MM");
            MonthNameLabel.Text = ted.ToString("MMMM", new System.Globalization.CultureInfo("cs-CZ"));
            BeerDescriptionLabel.Text = "Pro aktualizaci nabídky Kartelu se připojte k internetu.";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private async void OnNotifyClicked(object sender, EventArgs e)
    {
        // Otevře oficiální web Kartelu pro přihlášení odběru/notifikací
        await Launcher.Default.OpenAsync(new Uri(KartelUrl));
    }
}