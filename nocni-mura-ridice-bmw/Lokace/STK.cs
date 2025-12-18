namespace nocni_mura_ridice_bmw.Lokace;

/// <summary>
/// Přísný technik STK - nachází závady, o kterých jste ani nevěděli
/// </summary>
public class TechnikSTKNepritele : INepritele
{
    public string Jmeno => "🔍 Přísný Technik STK";
    public int Sila => 30;
    public int FinancniDopad => 5000;
    public int PoskozeniAuta => 0;
    public bool LzeVyjednavat => true; // Ale za cenu...
    public bool LzeUtect => false;
    
    private static readonly string[] _zavady = {
        "nestandardní tónování skel",
        "příliš hlučný výfuk",
        "neschválené disky",
        "závada na brzdovém systému",
        "špatně seřízená světla",
        "trhlina na čelním skle",
        "únik oleje",
        "opotřebované pneumatiky"
    };
    
    private static readonly Random _random = new();
    private readonly string _zavada1;
    private readonly string _zavada2;
    
    public TechnikSTKNepritele()
    {
        _zavada1 = _zavady[_random.Next(_zavady.Length)];
        _zavada2 = _zavady[_random.Next(_zavady.Length)];
    }
    
    public string Setkani() =>
        "PŘÍSNÝ TECHNIK STK si nasazuje brýle a obchází tvé auto.\n" +
        "Zapisuje si něco do poznámek. Moc toho není. Nebo je?";
    
    public string Utok() =>
        $"\"Hmm, tady mám {_zavada1}... a počkat, to je {_zavada2}!\"\n" +
        "Technik zuřivě píše do protokolu. Tvá naděje na zelenou nálepku mizí.";
    
    public string Porazeni() =>
        "ZÁZRAK! Prošel jsi STK! Technik vypadá zklamaně, ale dává ti zelenou.";
    
    public string Utek() =>
        "Z STK se neutíká! Auto už je na zvedáku!";
    
    public string Vyjednavani() =>
        "\"No... kdybychom ty disky přehlédli... a ta světla by šla seřídit...\"\n" +
        "*Diskrétně mu podáváš obálku*\n" +
        "Technik se usmívá. Jedna závada zmizela z protokolu.";
}

/// <summary>
/// Stanice technické kontroly - kde sny o zelených nálepkách umírají
/// </summary>
public class STK : ILokace
{
    public string Nazev => "🔍 Stanice Technické Kontroly";
    
    public string Popis =>
        "Přijíždíš na STK. V čekárně sedí nervózní majitelé všech možných vozů.\n" +
        "Technici v montérkách vypadají jako soudci. A vlastně jimi jsou.";
    
    public string AsciiArt => @"
    ╔════════════════════════════════════╗
    ║          🏛️ STK 🏛️               ║
    ║   ┌────────────────────┐          ║
    ║   │ 📋 KONTROLA 📋    │          ║
    ║   │   ┌───────────┐   │          ║
    ║   │   │   [BMW]   │   │          ║
    ║   │   └───────────┘   │          ║
    ║   │  👨‍🔧  👨‍🔧  👨‍🔧   │          ║
    ║   └────────────────────┘          ║
    ╚════════════════════════════════════╝
    ";
    
    private static readonly string[] _udalosti = {
        "📅 Zjistil jsi, že ti příští měsíc končí platnost STK. Klasika.",
        "👀 Technik se zvláště dlouho dívá na tvoje pneumatiky...",
        "📱 Voláš kamarádovi, jestli nezná někoho \"na STK\".",
        null!,
        null!
    };
    
    private static readonly Random _random = new();
    
    public STK()
    {
        RegistrLokaci.Instance.Registruj(this);
    }
    
    public INepritele VytvorNepritele() => new TechnikSTKNepritele();
    
    public string? NahodnaUdalost()
    {
        return _udalosti[_random.Next(_udalosti.Length)];
    }
}
