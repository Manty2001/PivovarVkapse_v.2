using PivovarVkapse.Models;

namespace PivovarVkapse;

public partial class BeerDetailPage : ContentPage
{
    public BeerDetailPage(Pivo pivo)
    {
        InitializeComponent();

        BeerNameLabel.Text = pivo.Nazev;
        BeerStyleLabel.Text = pivo.Styl;
        BeerAlcoholLabel.Text = pivo.Alkohol;
        BeerDegreesLabel.Text = pivo.Stupnovost;
        BeerHopsLabel.Text = pivo.Chmel;
        BeerDescriptionLabel.Text = pivo.Povidani;
    }
}