namespace nocni_mura_ridice_bmw;

/// <summary>
/// Singleton registr všech dostupných lokací.
/// Lokace se registrují automaticky při vytvoření instance.
/// </summary>
public class RegistrLokaci
{
    private static RegistrLokaci? _instance;
    private static readonly object _lock = new();
    
    private readonly List<ILokace> _lokace = new();
    private readonly Random _random = new();
    
    /// <summary>
    /// Získá singleton instanci registru
    /// </summary>
    public static RegistrLokaci Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    _instance ??= new RegistrLokaci();
                }
            }
            return _instance;
        }
    }
    
    private RegistrLokaci() { }
    
    /// <summary>
    /// Zaregistruje novou lokaci
    /// </summary>
    public void Registruj(ILokace lokace)
    {
        if (!_lokace.Contains(lokace))
        {
            _lokace.Add(lokace);
        }
    }
    
    /// <summary>
    /// Vrátí náhodnou lokaci
    /// </summary>
    public ILokace? NahodnaLokace()
    {
        if (_lokace.Count == 0)
            return null;
            
        return _lokace[_random.Next(_lokace.Count)];
    }
    
    /// <summary>
    /// Vrátí náhodnou lokaci různou od aktuální
    /// </summary>
    public ILokace? NahodnaLokace(ILokace? aktualni)
    {
        if (_lokace.Count == 0)
            return null;
        if (_lokace.Count == 1)
            return _lokace[0];
            
        ILokace nova;
        do
        {
            nova = _lokace[_random.Next(_lokace.Count)];
        } while (nova == aktualni);
        
        return nova;
    }
    
    /// <summary>
    /// Počet zaregistrovaných lokací
    /// </summary>
    public int Pocet => _lokace.Count;
}
