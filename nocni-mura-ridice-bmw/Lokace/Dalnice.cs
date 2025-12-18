namespace nocni_mura_ridice_bmw.Lokace;

/// <summary>
/// Škoda Fabia v levém pruhu - večná noční můra
/// </summary>
public class FabiaVLevemPruhuNepritele : INepritele
{
    public string Jmeno => "🚗 Škoda Fabia V Levém Pruhu";
    public int Sila => 20;
    public int FinancniDopad => 0;
    public int PoskozeniAuta => 10;
    public bool LzeVyjednavat => false;
    public bool LzeUtect => true;
    
    private static readonly string[] _situace = {
        "jedoucí konstantních 90 km/h",
        "s blinkrem doleva (už 15 km)",
        "předjíždějící kamion rychlostí 91 km/h",
        "jejíž řidič telefonuje a gestikuluje"
    };
    
    private static readonly Random _random = new();
    private readonly string _situace_;
    
    public FabiaVLevemPruhuNepritele()
    {
        _situace_ = _situace[_random.Next(_situace.Length)];
    }
    
    public string Setkani() =>
        $"Před tebou se zhmotňuje ŠKODA FABIA, {_situace_}!\n" +
        "Pravý pruh je prázdný. Fabia to neví. Nebo ví a je jí to jedno.";
    
    public string Utok() =>
        "Fabia zpomaluje! Teď jede 85! Tvá krev vře!\n" +
        "Snažíš se předjet zprava, ale odkudsi se vynořil kamion!";
    
    public string Porazeni() =>
        "Konečně! Fabia sjela do pravého pruhu! Stisknul jsi plyn a unikl!\n" +
        "*V zrcátku vidíš, jak se vrací do levého...*";
    
    public string Utek() =>
        "Sjíždíš na odpočívadlo. Potřebuješ čas na uklidnění. A možná psychologa.";
    
    public string Vyjednavani() =>
        "Blikáš dálkovými světly. Fabia nezareagovala. Troubíš. Nic.\n" +
        "Řidič na tebe ukazuje prostředníček. Není to spravedlivé.";
}

/// <summary>
/// Dálnice D1 - nejdelší parkoviště v Evropě
/// </summary>
public class Dalnice : ILokace
{
    public string Nazev => "🛣️ Dálnice D1";
    
    public string Popis =>
        "Najíždíš na dálnici D1. 200 koní pod kapotou. Sport mode aktivní.\n" +
        "Limit 130? Spíš doporučení pro ostatní. Ty jsi přece BMW.";
    
    public string AsciiArt => @"
    ╔════════════════════════════════════╗
    ║  ════════════════════════════════  ║
    ║  ▓▓▓▓▓▓▓▓▓🚗▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓  ║
    ║  --------------------------------  ║
    ║  ═══════════════[BMW]════════════  ║
    ║  --------------------------------  ║
    ║  ▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓🚛▓▓▓▓▓▓▓▓▓▓▓▓▓  ║
    ║  ════════════════════════════════  ║
    ╚════════════════════════════════════╝
    ";
    
    private static readonly string[] _udalosti = {
        "🚓 V zrcátku vidíš modré světlo. False alarm - jela na jinou šanci.",
        "🚧 Oprava vozovky! Jeden pruh uzavřen. Dalších 47 km.",
        "☔ Začíná pršet. Aquaplaning incoming.",
        "📻 V rádiu: \"Na D1 u Velké Bíteše nehoda, kolona 3 km\"",
        null!,
        null!
    };
    
    private static readonly Random _random = new();
    
    public Dalnice()
    {
        RegistrLokaci.Instance.Registruj(this);
    }
    
    public INepritele VytvorNepritele() => new FabiaVLevemPruhuNepritele();
    
    public string? NahodnaUdalost()
    {
        return _udalosti[_random.Next(_udalosti.Length)];
    }
}
