namespace PivovarVkapse;

public class Zprava
{
    public string Datum { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
    public string Titulek { get; set; } = string.Empty;
    public string Obsah { get; set; } = string.Empty;
}

public partial class NewsroomPage : ContentPage
{
    public List<Zprava> ZpravyList { get; set; }

    public NewsroomPage()
    {
        InitializeComponent();

        ZpravyList = new List<Zprava>
        {
            new Zprava 
            { 
                Datum = "Dnes", 
                Tag = "NOVINKA", 
                Titulek = "Čerstvá várka Nectar of Happiness!", 
                Obsah = "Právě jsme stočili do plechovek novou várku naší ikonické NEIPA. Stavte se na čepované nebo si vezměte domů!" 
            },
            new Zprava 
            { 
                Datum = "Před 3 dny", 
                Tag = "PIVOVARSKSÁ HOSPODA", 
                Titulek = "Víkendový tatarák a speciály na čepu", 
                Obsah = "Tento víkend podáváme v pivovarské restauraci čerstvý hovězí tatarák a na čepu máme 12 druhů piv." 
            },
            new Zprava 
            { 
                Datum = "Minulý týden", 
                Tag = "LIMITKA", 
                Titulek = "Nové sour ale s malinami a vanilkou", 
                Obsah = "Představujeme náš nejnovější ovocný sour. Osvěžující kyselost vyvážená poctivou dávkou lesních malin." 
            }
        };

        BindingContext = this;
        NewsCollectionView.ItemsSource = ZpravyList;
    }
}