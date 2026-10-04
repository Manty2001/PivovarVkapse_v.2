using PivovarVkapse.Models;
namespace PivovarVkapse;
    public partial class ScannerPage : ContentPage
{
    private FileResult _photoFile;
    
    // databáze piv v aplikaci pro porovnání s naskenovaným - vyfoceným pivem
    private readonly List<Pivo> _databazePiv = new List<Pivo>
    {
        new Pivo
        {
            Nazev = " Fiesta 12°",
            Styl = "Sour IPA",
            Stupnovost = "12°",
            Alkohol = "5,1%",
            Chmel = "Mouteka, Citra",
            Povidani = "Společně s Kubou Veselým a jeho pivovarem Pivo Falkon jsme uvařili pivo na oslavu čtrnáctého výročí jeho vzniku. A protože pořádná oslava si žádá pořádně svěží drink, inspirovali jsme se jedním z nejslavnějších koktejlů vůbec – Margaritou.",
            Obrazek = "Fiesta 12°",
        },
        new Pivo
        {
            Nazev = "Cloud Dealer 17°",
            Styl = "NEIPA",
            Stupnovost = "17°",
            Alkohol = "7%",
            Chmel = "Citra, Mouteka, CIP 076",
            Povidani ="Cloud Dealer je šťavnatá New England IPA postavená na trojici chmelů Citra, Motueka a CIP 076. Čekejte intenzivní chuť citrusů a tropického ovoce, ve které vystupuje zralý pomeranč, broskve, nektarinky a mango.",
            Obrazek = "Cloud Dealer 17°",
        },
        new Pivo
        {
            Nazev = " Flip Flop 12°",
            Styl = "GOSE",
            Stupnovost = "11°",
            Alkohol = "4,6%",
            Chmel = "Cascade",
            Povidani = "Zapínejte pásy a připravte se na chorvatskou jízdu. S kamarády z pivovaru Nova Runda jsme místo řízku navařili lehké kyselé pivo s citronem a granátovým jablkem. Je svěží, ovocné, jemně slané a chutná přesně jako něco, co chcete pít ve vedru u Jadranu.",
            Obrazek = "Flip Flop academi 11°",
        },
        new Pivo
        {
            Nazev = "Like a Pickle Schot 12°",
            Styl = "GOSE",
            Stupnovost = "12°",
            Alkohol = "5,1%",
            Chmel = "Ceres",
            Povidani = "Like a Pickle Shot vychází z oblíbené kombinace bourbonu a kyselé okurky. Chtěli jsme tenhle známý barový zážitek převést do piva, proto jsme jako základ zvolili gose, tedy lehce kyselý a jemně slaný styl, který se s okurkovým lákem přirozeně potkává.",
            Obrazek = "Like a Pickle shot 12°",
        },
        new Pivo
        {
            Nazev = "Orange Tide 12°",
            Styl = "GOSE",
            Stupnovost = "12°",
            Alkohol = "5,1%",
            Chmel = "Hull Melon",
            Povidani = "Limitovaná várka uvařená na podporu organizace Sea Shepherd Conservation Society, která chrání mořské ekosystémy ve Středozemním moři.",
            Obrazek = "Orange tide 12°",
        },
        new Pivo
        {
            Nazev = "Mango Sticky rice 17°",
            Styl = "NEIPA",
            Stupnovost = "17°",
            Alkohol = "7%",
            Chmel = "Summit, Galaxy, Mosaic, Azacca, Citra",
            Povidani = "Dezertní New England IPA, uvařená v kooperaci s pivovarem Raven, s mangem, kokosem, rýží a laktózou. Jestli jste si někdy přáli tekutou alkoholickou verzi stejnojmenného asijského dezertu, vaše přání bylo vyslyšeno. Pohladí extrémní ovocností a krémovým tělem. ",
            Obrazek ="Mango sticky rice 17°",
        },
        new Pivo
        {
            Nazev = "Drink and Swim 0°",
            Styl = "Nealko",
            Stupnovost = "0°",
            Alkohol = "<0,5%",
            Chmel =" Magnum",
            Povidani = "Naše nové nealko pro letní měsíce právě přichází. Drink and Swim je vlastně taková nealko verze našeho klasického marakujového souru a vy se tak můžete těšit na neúprosně intenzivní chuť a kyselost marakuji. A pak si jít s čistým svědomím třeba zaplavat.",
            Obrazek ="Drink and swim 0°",
        },
        new Pivo
        {
            Nazev = "Lavender 12°",
            Styl = "GOSE",
            Stupnovost = "12°",
            Alkohol = "5,1%",
            Chmel = "Rubín, Vitual",
            Povidani = "Gose je německý historický styl, který se vyznačuje lehkou kyselostí a slaností. Díky tomu je to velmi vhodný základ pro přidávání nejrůznějších přísad. V tomto pivu ochutnáte levanduli z malé severočeské farmy Levandule pod Řípem.",
            Obrazek = "°Lavender 12°",
        },
        new Pivo
        {
            Nazev = "Petit Gris 10°",
            Styl = "MODERN GRISETTE",
            Stupnovost = "10°",
            Alkohol = "4,8%",
            Chmel = " Nelson, Sauvin",
            Povidani = "Moderně střižený grisette inspirovaný pivem horníků, posunutý dál výrazným chmelem Nelsonem Sauvin. Lehký, suchý a krásně aromatický s vinnou linkou.",
            Obrazek = "Petit Gris 10°",
        },
        new Pivo
        {
            Nazev = "Open Air 10°",
            Styl = "ALE",
            Stupnovost = "10°",
            Alkohol = "4,1%",
            Chmel = "Angus, Citra, Galaxy, Ceres",
            Povidani = "K létu patří lehké, nekonečné popíjení, které vás udrží v dobré náladě od prvního do posledního doušku. Open Air je přesně takové pivo – session ale s příjemným chmelením a lehkým tělem, od kterého se jen těžko odtrhnete.",
            Obrazek = "Open Air 10°",
        },
        new Pivo
        {
            Nazev = "Nothing but Strata 17°",
            Styl = "NEIPA",
            Stupnovost = "17°",
            Alkohol = "7%",
            Chmel = "Strata",
            Povidani = "Single hop NEIPA narvaná Stratou ve dvou formách – klasické i cryo. Jahody, šťavnatá marakuja, citrusy a tropika doplněné o lehce “dank” rostlinnou linku.",
            Obrazek = "Nothing but Strata 17°",
        },
        new Pivo
        {
            Nazev = "Guilty Banana 18°",
            Styl = "SOUR",
            Stupnovost = "18°",
            Alkohol = "5%",
            Chmel = "Nechmelené",
            Povidani = "Ups, we did it again! Přinášíme guilty pleasure v podobě pivního dezertu. Ice cream sour s neodolatelnou chutí banánu a skořice. A pozor, bez laktózy, takže si tuhle tekutou “zmrzku” může dát opravdu každý.",
            Obrazek = "Guilty banana 18°",
        },
        new Pivo
        {
            Nazev = "Pšenice 12°",
            Styl = "Pšeničné pivo",
            Stupnovost = "12°",
            Alkohol = "5,1%",
            Chmel = "Sládek, Žatecký poloraný červeňák",
            Povidani = "Ochutnejte naší interpretaci klasického německého pšeničného piva. Zajeli jsme si do slavného bavorského pivovaru Weihenstephaner pro kvasinky, které zapůjčují našemu pivu opravdu autentický fermentační profil plný tónů banánu a hřebíčku. ",
            Obrazek = "Psenice 12°",
        },
        new Pivo
        {
            Nazev = "NEO 12°",
            Styl = "Ležák",
            Stupnovost = "12°",
            Alkohol = "5,1%",
            Chmel = "Loral, Idaho 7",
            Povidani = "Voňavý ležák s moderními americkými chmely Loral a Idaho 7. Chmelová pecka v čistém ležákovém těle. Citrusy, lehká bylinnost a suchý, extrémně pitelný profil.",
            Obrazek ="NEO 12°",
        },
        new Pivo
        {
            Nazev = "Veni Vidi Peacharine 10°",
            Styl = "NEIPA",
            Stupnovost = "10°",
            Alkohol = "4,1%",
            Chmel = "Agnus",
            Povidani = "Novozélandský Peacharine v hlavní roli. Další kousek do série lehkých single hop NEIPA, broskve, nektarinky a tropy v šťavnatém, skvěle pitelném těle.",
            Obrazek = "Veni Vidi Peacharine 10°",
        },
        new Pivo
        {
            Nazev = " The future is now HBC 638 14°",
            Styl = "IPA",
            Stupnovost = "14°",
            Alkohol = "6,5%",
            Chmel = "HBC 638",
            Povidani = "Single hop West Coast IPA s experimentálním chmelem HBC 638. Výrazná ovocnost, citrusy a moderní chmelovej punch.",
            Obrazek = "The future is now 14°",
        },
        new Pivo
        {
            Nazev = "Drink and Razz 0°",
            Styl = "Nealko",
            Stupnovost = "0°",
            Alkohol = "<0,5%",
            Chmel = "Nechmelené",
            Povidani = "Malinové pohlazení v nealkoholické verzi. Šťavnaté, kyselé a krásně osvěžující.",
            Obrazek = "Drink and Razz 0°",
        },
        new Pivo
        {
            Nazev = "Hop Tonic",
            Styl = "Nealko",
            Stupnovost = "/",
            Alkohol = "0.0%",
            Chmel = "Nechmelené",
            Povidani = "Po Hop Water přichází další nealko experiment – Hop Tonic. Citrusová bomba nachmelená Citrou, se slušnou dávkou chininu, který tvoří základ každého pořádného tonicu. Příjemná hořkost, minimum cukru, ale plná chuť. Nealko, co má koule. ",
            Obrazek = "Hop Tonic 0°",
        },
        new Pivo
        {
            Nazev = "Hop Water",
            Styl = "Nealko",
            Stupnovost = "/",
            Alkohol = "0.0%",
            Chmel = "Citra, Sabro",
            Povidani = "Druhá verze naší Hop Water posouvá chmelový zážitek ještě dál! Spojili jsme chmely Citra a Sabro a vyladili kyselost tak, aby tvořila parádně osvěžující tělo tohoto nealko nápoje. Výsledkem je lehký, perlivý drink s tóny citrusů, kokosu a tropického ovoce, bez zbytečné hořkosti.",
            Obrazek = "Hop Water Citra Sabro 0°",
        },
        new Pivo
        {
            Nazev = "Drink and Drive 0°",
            Styl = "Nealko",
            Stupnovost = "0°",
            Alkohol = "<0,5%",
            Chmel = "Citra, Cryo Pop, Riwaka",
            Povidani = "Pro naše druhé nealko jsme vyslechli vaše prosby a našli způsob jak pasterovat plechovky, můžete se tak těšit na naše první plechovkové nealko. Pro tuto verzi jsme si vybrali styl, který je nám nejblíž, kalnou voňavou IPA s chmely Cryo Pop a Citra a Riwaka. Tak ochutnejte a buďte zodpovědní! ",
            Obrazek = "Drink and Drive 0°",
        },
        new Pivo
        {
            Nazev = "Nectar of happiness 17°",
            Styl = "NEIPA",
            Stupnovost = "17°",
            Alkohol = "7%",
            Chmel = "Citra",
            Povidani = "Vlajková loď naší snahy o nejvoňavější piva stylu IPA. Nectar je jedno-chmelová IPA s jasným cílem: Ztělesnění aroma a chuti oblíbeného chmelu Citra a to s minimální hořkostí a hutným tělem. Získá si vás neuvěřitelně ovocnou, citrusovou a tropickou vůní a chutí. ",
            Obrazek = "Nectar of Happiness 17°",
        },
        new Pivo
        {
            Nazev = "Juicy Lucy 15°",
            Styl = "NEIPA",
            Stupnovost = "15°",
            Alkohol = "6,5%",
            Chmel = "Sládek, Citra, Mosaic",
            Povidani = "Jedna z našich prvních IPA stylu New England.  Díky bohatému chmelení za studena americkými odrůdami chmelu vás okouzlí svojí vysokou ovocností a nízkou hořkostí. Podíl ovesných vloček a pšenice pak utváří příjemné krémové tělo, které dokonale schová patnáctistupňovou sílu.",
            Obrazek = "Juicy Lucy 15°",
        },
        new Pivo
        {
            Nazev = "Krahulík 11°",
            Styl = "Ležák",
            Stupnovost = "11°",
            Alkohol = "4,6%",
            Chmel = "Harmonie, Saaz, Mosaic",
            Povidani = "Spojení pitelnosti desítky a chuťové plnosti dvanáctky, to je Krahulík 11 – náš ležák pro nerozhodné. Díky kombinaci moderních českých odrůd chmele Saaz Shine a Harmonie je i při vysoké aromatičnosti velmi elegantní. Čekejte hořkost, bylinné aroma a suché, perlivé tělo.",
            Obrazek = "Krahulik 11°",
        },
        new Pivo
        {
            Nazev = "Mosaic ALE 12°",
            Styl = "ALE",
            Stupnovost = "12°",
            Alkohol = "5,1%",
            Chmel = "Mosaic, Sládek",
            Povidani = "Zasloužený veterán naší základní řady Mosaic Ale je óda na stejnojmenný chmel Mosaic. Ten je doslova miláčkem celého pivního světa pro jeho příjemnou citrusovou vůni a chuť. Lehká sladovost doplňuje rafinovaný charakter tohoto American Pale Ale. ",
            Obrazek = "Mosaic ALE 12°",
        }, 
        new Pivo 
        {
            Nazev = "Robin ALE 12°",
            Styl = "ALE",
            Stupnovost = "12°", 
            Alkohol = "5,1%",
            Chmel = "Sládek, Citra, Simcoe",
            Povidani = "Svěží ALE z naší základní řady přináší kombinaci lehkého těla, příjemně ovocného chmelení a přátelské hořkosti. Bude vám příjemnou společností pro každou příležitost.",
            Obrazek = "Robin ALE 12°",
        },
        new Pivo 
        {
            Nazev = "Sour Passion fruit 12°",
            Styl = "SOUR",
            Stupnovost = "12°",
            Alkohol = "5,1%",
            Chmel = "Premiant",
            Povidani = "První a jediný celoroční kyseláč z naší produkce. Díky kombinaci mléčného kvašení a bohaté dávky mučenkového pyré vás tento Sour Ale udeří opravdu výraznou kyselostí a intenzivní marakujovou chutí. Skvělé osvěžení nejen během letních měsíců.",
            Obrazek = "Sour passion Fruit 12°",
        },
        new Pivo 
        {
            Nazev = "Hotline 15°",
            Styl = "IPA",
            Stupnovost = "15°",
            Alkohol = "7%",
            Chmel = "Columbus, Mosaic, Citra, Cascade, Simcoe",
            Povidani = "Hotline je představitel stylu West Coast IPA, tento moderní americký styl je kombinací citrusových a pryskyřičných chutí amerických chmelů s vyšší hořkostí a více prokvašeným sladovým tělem. ",
            Obrazek = "Hotline 15°",
        }
    };

public ScannerPage()
    {
        InitializeComponent();
    }
    private async void OnTakePhotoClicked(object sender, EventArgs e)
    {
        PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
        }

        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Oprávnění zamítnuto", "Pro pořizování fotek plechovek je potřeba povolit přístup k fotoaparátu.", "OK");
            return;
        }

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

        // Simulace analýzy barevné palety a textu z fotky
        await Task.Delay(1500);

        // Hledání shody v databázi (zde pro ukázku vybere pivo podle názvu souboru nebo první shodu)
        var nalezenePivo = _databazePiv.FirstOrDefault(p => p.Nazev.Contains("Nectar", StringComparison.OrdinalIgnoreCase)) 
                          ?? _databazePiv.First();

        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;

        ResultTitleLabel.Text = $"{nalezenePivo.Nazev} ({nalezenePivo.Styl})";
        ResultDescriptionLabel.Text = $"{nalezenePivo.Povidani}\n\nEPM: {nalezenePivo.Stupnovost} | Alk: {nalezenePivo.Alkohol} | Chmely: {nalezenePivo.Chmel}";
        ResultBorder.IsVisible = true;
        AnalyzeButton.IsEnabled = true;
    }
}