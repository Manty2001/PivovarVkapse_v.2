using System.Linq;
using PivovarVkapse.Models;

namespace PivovarVkapse;

public partial class PermanentPage : ContentPage
{
    public List<Pivo> PermanentBeers { get; set; }

    public PermanentPage()
    {
        InitializeComponent();

        // Data stálé nabídky
        PermanentBeers = new List<Pivo>
        {
            new Pivo
            {
                Nazev = "Krahulík 11°",
                Styl = "Ležák",
                Stupnovost = "11°",
                Alkohol = "4,6%",
                Chmel = "Sládek, Mosaic",
                Povidani = "Spojení pitelnosti desítky a chuťové plnosti dvanáctky, to je Krahulík 11 – náš ležák pro nerozhodné. Díky kombinaci moderních českých odrůd chmele Saaz Shine a Harmonie je i při vysoké aromatičnosti velmi elegantní. Čekejte hořkost, bylinné aroma a suché, perlivé tělo. ",
                Obrazek = "krahulik",
            },
            new Pivo
            {
                Nazev = "Mosaic 12°",
                Styl = "APA",
                Stupnovost = "12°",
                Alkohol = "5,1%",
                Chmel = "Mosaic, Sládek",
                Povidani = "Zasloužený veterán naší základní řady Mosaic Ale je óda na stejnojmenný chmel Mosaic. Ten je doslova miláčkem celého pivního světa pro jeho příjemnou citrusovou vůni a chuť. Lehká sladovost doplňuje rafinovaný charakter tohoto American Pale Ale. ",
                Obrazek = "mosaicale",
            },
            new Pivo
            {
                Nazev = "Robin 12°",
                Styl = "APA",
                Stupnovost = "12°",
                Alkohol = "5,1%",
                Chmel = "Sládek, Citra, Simcoe",
                Povidani = "Svěží ALE z naší základní řady přináší kombinaci lehkého těla, příjemně ovocného chmelení a přátelské hořkosti. Bude vám příjemnou společností pro každou příležitost. ",
                Obrazek = "robinale",
            },
            new Pivo
            {
                Nazev = "Sour Passion Fruit 12°",
                Styl = "SOUR ALE",
                Stupnovost = "12°",
                Alkohol = "5,1%",
                Chmel = "Premiant",
                Povidani = "První a jediný celoroční kyseláč z naší produkce. Díky kombinaci mléčného kvašení a bohaté dávky mučenkového pyré vás tento Sour Ale udeří opravdu výraznou kyselostí a intenzivní marakujovou chutí. Skvělé osvěžení nejen během letních měsíců.",
                Obrazek = "sourpassionfruit",
            },
            new Pivo
            {
                Nazev = "Nectar of Happiness 17°",
                Styl = "NEIPA",
                Stupnovost = "17°",
                Alkohol = "7%",
                Chmel = "Citra",
                Povidani = "Vlajková loď naší snahy o nejvoňavější piva stylu IPA. Nectar je jedno-chmelová IPA s jasným cílem: Ztělesnění aroma a chuti oblíbeného chmelu Citra a to s minimální hořkostí a hutným tělem. Získá si vás neuvěřitelně ovocnou, citrusovou a tropickou vůní a chutí. ",
                Obrazek = "nectarofhappiness",
            },
            new Pivo
            {
                Nazev = "Juicy Lucy 15°",
                Styl = "NEIPA",
                Stupnovost = "15°",
                Alkohol = "6,5%",
                Chmel = "Sládek, Citra, Mosaic",
                Povidani = "Jedna z našich prvních IPA stylu New England.  Díky bohatému chmelení za studena americkými odrůdami chmelu vás okouzlí svojí vysokou ovocností a nízkou hořkostí. Podíl ovesných vloček a pšenice pak utváří příjemné krémové tělo, které dokonale schová patnáctistupňovou sílu. ",
                Obrazek = "juicylucy",
            }
        };

        BeersCollectionView.ItemsSource = PermanentBeers;
    }

   private async void OnBeerSelected(object sender, SelectionChangedEventArgs e)
{
    if (e.CurrentSelection.FirstOrDefault() is Pivo selectedBeer)
    {
        // Otevření detailní stránky piva
        await Navigation.PushAsync(new BeerDetailPage(selectedBeer));
        
        ((CollectionView)sender).SelectedItem = null;
    }
}
}
