namespace nocni_mura_ridice_bmw;

/// <summary>
/// Reprezentuje hráče - řidiče BMW
/// </summary>
public class Hrac
{
    /// <summary>
    /// Jméno hráče
    /// </summary>
    public string Jmeno { get; }
    
    /// <summary>
    /// Model BMW
    /// </summary>
    public string ModelBMW { get; }
    
    /// <summary>
    /// Ego (HP) - když klesne na 0, hra končí
    /// </summary>
    public int Ego { get; private set; }
    
    /// <summary>
    /// Maximální ego
    /// </summary>
    public int MaxEgo { get; } = 100;
    
    /// <summary>
    /// Peníze v peněžence
    /// </summary>
    public int Penize { get; private set; }
    
    /// <summary>
    /// Stav auta (0-100, 100 = perfektní)
    /// </summary>
    public int StavAuta { get; private set; }
    
    /// <summary>
    /// Počet poražených nepřátel
    /// </summary>
    public int PorazeniNepratele { get; private set; }
    
    /// <summary>
    /// Počet navštívených lokací
    /// </summary>
    public int NavstivenehoLokace { get; private set; }
    
    private static readonly string[] _modelyBMW = {
        "BMW M3 Competition",
        "BMW M5 CS",
        "BMW X5 M",
        "BMW M4 CSL",
        "BMW 340i xDrive",
        "BMW M8 Gran Coupe",
        "BMW i4 M50"
    };
    
    private static readonly Random _random = new();
    
    public Hrac(string jmeno)
    {
        Jmeno = jmeno;
        ModelBMW = _modelyBMW[_random.Next(_modelyBMW.Length)];
        Ego = MaxEgo;
        Penize = 50000; // Řidič BMW má vždycky cash
        StavAuta = 100;
        PorazeniNepratele = 0;
        NavstivenehoLokace = 0;
    }
    
    /// <summary>
    /// Sníží ego hráče
    /// </summary>
    public void SnizEgo(int hodnota)
    {
        Ego = Math.Max(0, Ego - hodnota);
    }
    
    /// <summary>
    /// Zvýší ego hráče
    /// </summary>
    public void ZvysEgo(int hodnota)
    {
        Ego = Math.Min(MaxEgo, Ego + hodnota);
    }
    
    /// <summary>
    /// Odečte peníze
    /// </summary>
    public bool ZaplatPenize(int castka)
    {
        if (Penize >= castka)
        {
            Penize -= castka;
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// Přidá peníze
    /// </summary>
    public void PridejPenize(int castka)
    {
        Penize += castka;
    }
    
    /// <summary>
    /// Poškodí auto
    /// </summary>
    public void PoskodAuto(int hodnota)
    {
        StavAuta = Math.Max(0, StavAuta - hodnota);
    }
    
    /// <summary>
    /// Opraví auto
    /// </summary>
    public void OpravAuto(int hodnota)
    {
        StavAuta = Math.Min(100, StavAuta + hodnota);
    }
    
    /// <summary>
    /// Zaznamenává poraženého nepřítele
    /// </summary>
    public void ZaznamejPorazeni()
    {
        PorazeniNepratele++;
    }
    
    /// <summary>
    /// Zaznamenává návštěvu lokace
    /// </summary>
    public void ZaznamejNavstevu()
    {
        NavstivenehoLokace++;
    }
    
    /// <summary>
    /// Je hráč naživu?
    /// </summary>
    public bool JeNazivu => Ego > 0 && StavAuta > 0;
    
    /// <summary>
    /// Důvod konce hry
    /// </summary>
    public string DuvodKonce
    {
        get
        {
            if (Ego <= 0)
                return "Tvé ego bylo zcela zničeno. Začínáš přemýšlet o koupi Škody Octavia...";
            if (StavAuta <= 0)
                return "Tvé BMW je totálně zničené. Teď jsi jen pěšák jako všichni ostatní...";
            return "Hra pokračuje!";
        }
    }
}
