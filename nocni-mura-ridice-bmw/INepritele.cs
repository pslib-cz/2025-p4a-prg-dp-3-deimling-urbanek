namespace nocni_mura_ridice_bmw;

/// <summary>
/// Rozhraní pro nepřátele v noční můře řidiče BMW
/// </summary>
public interface INepritele
{
    /// <summary>
    /// Jméno nepřítele
    /// </summary>
    string Jmeno { get; }
    
    /// <summary>
    /// Síla nepřítele (kolik ubírá HP/peněz)
    /// </summary>
    int Sila { get; }
    
    /// <summary>
    /// Finanční dopad (kolik stojí vyřešení)
    /// </summary>
    int FinancniDopad { get; }
    
    /// <summary>
    /// Poškození auta (0-100)
    /// </summary>
    int PoskozeniAuta { get; }
    
    /// <summary>
    /// Hláška při setkání
    /// </summary>
    string Setkani();
    
    /// <summary>
    /// Hláška při útoku nepřítele
    /// </summary>
    string Utok();
    
    /// <summary>
    /// Hláška při porážce nepřítele
    /// </summary>
    string Porazeni();
    
    /// <summary>
    /// Hláška při útěku
    /// </summary>
    string Utek();
    
    /// <summary>
    /// Hláška při vyjednávání
    /// </summary>
    string Vyjednavani();
    
    /// <summary>
    /// Lze s nepřítelem vyjednávat?
    /// </summary>
    bool LzeVyjednavat { get; }
    
    /// <summary>
    /// Lze před nepřítelem utéct?
    /// </summary>
    bool LzeUtect { get; }
}
