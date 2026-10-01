namespace PivovarVkapse.Models;

public class Pivo
{
    public string Nazev { get; set; } //název pivka/jméno výrobku
    public string Styl { get; set; } //styl - IPA, NEIPA, Ležák, ...
    public string Stupnovost { get; set; } // stupňovost - 11°, 12°, 15°, ...
    public string Alkohol { get; set; } // obsah alkoholu 
    public string Chmel { get; set; } // použité chmely 
    public string  Povidani { get; set; } // Popis piva, vlastním textem/ z webu.
    public string Obrazek { get; set; } // obrázek piva/plech/sklo/... 
}
