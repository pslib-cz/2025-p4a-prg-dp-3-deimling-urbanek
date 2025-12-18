namespace nocni_mura_ridice_bmw.Lokace;

/// <summary>
/// Zákeřný obrubník - zabiják spoilerů a prahů
/// </summary>
public class ObrubnikNepritele : INepritele
{
    public string Jmeno => "🪨 Zákeřný Obrubník";
    public int Sila => 15;
    public int FinancniDopad => 8000;
    public int PoskozeniAuta => 25;
    public bool LzeVyjednavat => false;
    public bool LzeUtect => true;
    
    private static readonly string[] _utoky = {
        "Obrubník se náhle objevil z ničeho nic! Tvůj spoiler křičí bolestí!",
        "Slyšíš děsivé ŠKRRRR... to tvůj práh políbil beton!",
        "Obrubník provedl kritický zásah na přední nárazník!",
        "Low profile pneumatika vs. obrubník. Obrubník vyhrál."
    };
    
    private static readonly Random _random = new();
    
    public string Setkani() =>
        "Před tebou se tyčí ZÁKEŘNÝ OBRUBNÍK! Je vyšší, než vypadal z dálky...";
    
    public string Utok() => _utoky[_random.Next(_utoky.Length)];
    
    public string Porazeni() =>
        "Úspěšně jsi přejel obrubník! Auto sice trochu drhne, ale ego je zachráněno!";
    
    public string Utek() =>
        "Couváš v panice. Za tebou troubí někdo v Octavii. Ostuda!";
    
    public string Vyjednavani() =>
        "S obrubníkem se nedá vyjednávat. Je to beton.";
}

/// <summary>
/// Parkoviště u Tesca - plné nástrah pro luxusní vozy
/// </summary>
public class ParkovisteTesco : ILokace
{
    public string Nazev => "🅿️ Parkoviště u Tesca";
    
    public string Popis =>
        "Vjíždíš na parkoviště u Tesca. Všude kolem Fabie a Octavie.\n" +
        "Jediné volné místo je... vedle nákupních vozíků. A toho obrubníku.";
    
    public string AsciiArt => @"
    ╔════════════════════════════════════╗
    ║  🚗  🚗  🛒🛒  🚗  🚗  🚗         ║
    ║  ═══════════════════════════════  ║
    ║  🚗  🚗  🚗   [  BMW  ]   🪨      ║
    ║  ═══════════════════════════════  ║
    ║  🚗  🚗  🚗  🚗  🚗  🚗          ║
    ╚════════════════════════════════════╝
    ";
    
    private static readonly string[] _udalosti = {
        "💥 Někdo otevřel dveře a práskl je do tvého laku!",
        "🛒 Nákupní vozík se sám od sebe rozjel směrem k tvému autu...",
        "👀 Pozoruje tě závist v očích majitele Dacie Duster.",
        null!,
        null!,
        null!
    };
    
    private static readonly Random _random = new();
    
    public ParkovisteTesco()
    {
        RegistrLokaci.Instance.Registruj(this);
    }
    
    public INepritele VytvorNepritele() => new ObrubnikNepritele();
    
    public string? NahodnaUdalost()
    {
        var udalost = _udalosti[_random.Next(_udalosti.Length)];
        return udalost;
    }
}
