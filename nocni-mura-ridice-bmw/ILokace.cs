namespace nocni_mura_ridice_bmw;

/// <summary>
/// Rozhraní pro lokace v noční můře řidiče BMW
/// </summary>
public interface ILokace
{
    /// <summary>
    /// Název lokace
    /// </summary>
    string Nazev { get; }
    
    /// <summary>
    /// Popis lokace při vstupu
    /// </summary>
    string Popis { get; }
    
    /// <summary>
    /// ASCII art lokace
    /// </summary>
    string AsciiArt { get; }
    
    /// <summary>
    /// Vytvoří novou instanci nepřítele pro tuto lokaci
    /// </summary>
    INepritele VytvorNepritele();
    
    /// <summary>
    /// Náhodná událost při vstupu do lokace (může být null)
    /// </summary>
    string? NahodnaUdalost();
}
