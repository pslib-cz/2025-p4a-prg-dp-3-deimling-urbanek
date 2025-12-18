namespace nocni_mura_ridice_bmw.Lokace;

/// <summary>
/// Účet za servis - finanční boss
/// </summary>
public class UcetZaServisNepritele : INepritele
{
    public string Jmeno => "📄 Účet Za Servis";
    public int Sila => 25;
    public int FinancniDopad => 45000;
    public int PoskozeniAuta => 0; // Naopak opraví!
    public bool LzeVyjednavat => true;
    public bool LzeUtect => false;
    
    private static readonly string[] _polozky = {
        "výměna brzdových destiček (originál BMW)",
        "dolití kapaliny do ostřikovačů (prémiová)",
        "diagnostika závady (2 hodiny práce)",
        "výměna oleje (BMW Longlife-04)",
        "reset servisního intervalu",
        "kontrola geometrie",
        "aktualizace software"
    };
    
    private static readonly Random _random = new();
    
    public string Setkani()
    {
        var polozka1 = _polozky[_random.Next(_polozky.Length)];
        var polozka2 = _polozky[_random.Next(_polozky.Length)];
        return $"Servisní technik ti s úsměvem podává ÚČET ZA SERVIS!\n" +
               $"   Obsahuje: {polozka1}, {polozka2}...\n" +
               $"   Celková částka má více číslic, než bys chtěl.";
    }
    
    public string Utok() =>
        "Účet ti probodává peněženku! Cítíš, jak ti slábne bankovní účet!";
    
    public string Porazeni() =>
        "Zaplatil jsi. Bolí to. Ale aspoň máš razítko o servisu pro STK.";
    
    public string Utek() =>
        "Nelze utéct! Mají tvoje klíčky od auta jako rukojmí!";
    
    public string Vyjednavani() =>
        "\"Pane, tohle je autorizovaný servis BMW. Ceny jsou fixní.\" *úsměv*\n" +
        "Podařilo se ti vyjednat slevu 5%! Ušetřil jsi na kafe.";
}

/// <summary>
/// Autorizovaný BMW Servis - kde peníze jdou umřít
/// </summary>
public class Autoservis : ILokace
{
    public string Nazev => "🔧 Autorizovaný BMW Servis";
    
    public string Popis =>
        "Vjíždíš do prosklené budovy autorizovaného servisu.\n" +
        "Vše je bílé, čisté a voní to kávou za 80 Kč.\n" +
        "Technici v bílých kombinézách na tebe hledí s dravým úsměvem.";
    
    public string AsciiArt => @"
    ╔════════════════════════════════════╗
    ║      🏢 BMW SERVIS 🏢             ║
    ║   ┌──────────────────────┐        ║
    ║   │  💰💰💰💰💰💰💰  │        ║
    ║   │   [YOUR BMW HERE]    │        ║
    ║   │  🔧👨‍🔧    👨‍🔧🔧  │        ║
    ║   └──────────────────────┘        ║
    ╚════════════════════════════════════╝
    ";
    
    private static readonly string[] _udalosti = {
        "☕ Nabízí ti prémiovou kávu. Když se podíváš na účet, zjistíš, že stála 150 Kč.",
        "🔍 Technik \"náhodou\" objevil další závadu, o které jsi nevěděl.",
        "📱 Zatímco čekáš, prohlížíš si ceník náhradních dílů. Potřebuješ sedět.",
        null!,
        null!
    };
    
    private static readonly Random _random = new();
    
    public Autoservis()
    {
        RegistrLokaci.Instance.Registruj(this);
    }
    
    public INepritele VytvorNepritele() => new UcetZaServisNepritele();
    
    public string? NahodnaUdalost()
    {
        return _udalosti[_random.Next(_udalosti.Length)];
    }
}
