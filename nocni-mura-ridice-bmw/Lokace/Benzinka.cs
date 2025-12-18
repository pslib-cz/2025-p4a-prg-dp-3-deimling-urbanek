namespace nocni_mura_ridice_bmw.Lokace;

/// <summary>
/// Palivový stojan - pije benzín i peníze
/// </summary>
public class PalivovyStojanNepritele : INepritele
{
    public string Jmeno => "⛽ Palivový Stojan";
    public int Sila => 10;
    public int FinancniDopad => 3500;
    public int PoskozeniAuta => 0;
    public bool LzeVyjednavat => false;
    public bool LzeUtect => true;
    
    private readonly int _cenaZaLitr;
    private static readonly Random _random = new();
    
    public PalivovyStojanNepritele()
    {
        _cenaZaLitr = _random.Next(42, 52);
    }
    
    public string Setkani() =>
        $"PALIVOVÝ STOJAN před tebou zobrazuje cenu: {_cenaZaLitr} Kč/litr!\n" +
        $"Tvůj 70l nádrž se děsivě směje... To bude {_cenaZaLitr * 70} Kč za plnou!";
    
    public string Utok() =>
        "Čísla na displeji se točí rychleji než tvé naděje na levný benzín!";
    
    public string Porazeni() =>
        "Natankováno! Tvá peněženka je lehčí, ale aspoň ujedeš dalších 400 km.";
    
    public string Utek() =>
        "Odjíždíš s červenou kontrolkou paliva. Risk it!";
    
    public string Vyjednavani() =>
        "Stojan neumí vyjednávat. ČEZ a MOL mají své ceny.";
}

/// <summary>
/// Benzínová pumpa - drahý pitstop
/// </summary>
public class Benzinka : ILokace
{
    public string Nazev => "⛽ Benzínová Pumpa";
    
    public string Popis =>
        "Zastavuješ u benzínky. Kontrolka paliva už 50 km svítí.\n" +
        "U vedlejšího stojanu někdo tankuje do Fabie za 800 Kč. Závidíš mu.";
    
    public string AsciiArt => @"
    ╔════════════════════════════════════╗
    ║           ⛽ BENZINKA ⛽           ║
    ║        ┌─────┐ ┌─────┐           ║
    ║        │ 48  │ │ 52  │           ║
    ║        │Kč/L │ │Kč/L │           ║
    ║        └──┬──┘ └──┬──┘           ║
    ║    🚗    🚗[BMW]🚗    🚗        ║
    ╚════════════════════════════════════╝
    ";
    
    private static readonly string[] _udalosti = {
        "🚬 Někdo kouří u pumpy. Cítíš existenční hrůzu.",
        "💳 Terminál nefunguje. Musíš jít dovnitř jako nějaký plebs.",
        "🍫 Koupil jsi si Snickers za 45 Kč. Hospodská krize.",
        null!,
        null!
    };
    
    private static readonly Random _random = new();
    
    public Benzinka()
    {
        RegistrLokaci.Instance.Registruj(this);
    }
    
    public INepritele VytvorNepritele() => new PalivovyStojanNepritele();
    
    public string? NahodnaUdalost()
    {
        return _udalosti[_random.Next(_udalosti.Length)];
    }
}
