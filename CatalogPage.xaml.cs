namespace PivovarVkapse;

public class PivniStyl
{
    public string Nazev { get; set; } = string.Empty;
    public string Popis { get; set; } = string.Empty;
}

public partial class CatalogPage : ContentPage
{
    public List<PivniStyl> StyleList { get; set; }

    public CatalogPage()
    {
        InitializeComponent();

        StyleList = new List<PivniStyl>
        {
            new PivniStyl { Nazev = "Ležáky a Desítky", Popis = "Tradiční česká spodně kvašená piva s plným tělem a jemnou hořkostí." },
            new PivniStyl { Nazev = "IPA & NEIPA", Popis = "Svrchně kvašená piva plná tropického ovoce, citrusů a výrazného chmelení." },
            new PivniStyl { Nazev = "Sour / Kyseláče", Popis = "Osvěžující ovocné kyseláče s výrazným podílem poctivého ovoce." },
            new PivniStyl { Nazev = "Stout & Porter", Popis = "Tmavá, krémová piva s tóny čokolády, kávy a pražených sladů." }
        };

        BindingContext = this;
        CategoriesCollectionView.ItemsSource = StyleList;
    }

    private async void OnCategorySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is PivniStyl vybranyStyl)
        {
            await DisplayAlert("Kategorie", $"Vybral jsi styl: {vybranyStyl.Nazev}", "OK");
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}