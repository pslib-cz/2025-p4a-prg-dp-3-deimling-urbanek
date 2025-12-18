using nocni_mura_ridice_bmw;
using nocni_mura_ridice_bmw.Lokace;

// ═══════════════════════════════════════════════════════════════════
//  🚗 NOČNÍ MŮRA ŘIDIČE BMW 🚗
//  Konzolová hra o temné straně vlastnictví prémiového vozu
// ═══════════════════════════════════════════════════════════════════

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = "🚗 Noční Můra Řidiče BMW";

// Nastavení konzole pro maximální využití
try
{
    Console.WindowWidth = Math.Min(100, Console.LargestWindowWidth);
    Console.WindowHeight = Math.Min(35, Console.LargestWindowHeight);
    Console.BufferWidth = Console.WindowWidth;
    Console.BufferHeight = Console.WindowHeight;
}
catch { /* Některé terminály nepodporují resize */ }

Console.CursorVisible = false;

// Registrace lokací
_ = new ParkovisteTesco();
_ = new Autoservis();
_ = new Benzinka();
_ = new STK();
_ = new Dalnice();

// Úvodní obrazovka
VypisAnimovanyUvod();

// Menu
Console.Clear();
VypisHlavniMenu();

Console.Write("\n  Zadej své jméno, řidiči: ");
Console.CursorVisible = true;
var jmenoHrace = Console.ReadLine()?.Trim();
Console.CursorVisible = false;
if (string.IsNullOrEmpty(jmenoHrace))
    jmenoHrace = "Anonym";

var hrac = new Hrac(jmenoHrace);
var random = new Random();

// Animace startu
AnimaceStart(hrac);

ILokace? predchoziLokace = null;

// ═══════════════════════════════════════════════════════════════════
//  HLAVNÍ HERNÍ SMYČKA
// ═══════════════════════════════════════════════════════════════════
while (hrac.JeNazivu)
{
    Console.Clear();
    VypisHerniRamec(hrac);
    
    // Výběr nové lokace
    var lokace = RegistrLokaci.Instance.NahodnaLokace(predchoziLokace);
    if (lokace == null)
    {
        VypisChybu("Žádné lokace nejsou zaregistrovány!");
        break;
    }
    
    predchoziLokace = lokace;
    hrac.ZaznamejNavstevu();
    
    // Vstup do lokace s animací
    AnimaceVstupDoLokace(lokace);
    
    // Náhodná událost
    var udalost = lokace.NahodnaUdalost();
    if (udalost != null)
    {
        VypisUdalost(udalost, hrac, random);
    }
    
    // Šance na bonus před bojem
    if (random.Next(100) < 25)
    {
        VypisBonus(hrac, random);
    }
    
    CekejNaPokracovani("Pokračovat...");
    
    // Setkání s nepřítelem
    var nepritele = lokace.VytvorNepritele();
    
    Console.Clear();
    VypisHerniRamec(hrac);
    AnimaceSetkaniSNepritelem(nepritele);
    
    // Možnosti akce
    bool soubojVyresen = false;
    while (!soubojVyresen && hrac.JeNazivu)
    {
        VypisAkce(nepritele);
        
        var volba = Console.ReadKey(true).KeyChar;
        
        switch (volba)
        {
            case '1':
                soubojVyresen = Bojovat(hrac, nepritele, random);
                break;
                
            case '2':
                if (nepritele.LzeVyjednavat)
                    soubojVyresen = Vyjednavat(hrac, nepritele, random);
                else
                    VypisZpravu($"❌ {nepritele.Vyjednavani()}", ConsoleColor.Red);
                break;
                
            case '3':
                if (nepritele.LzeUtect)
                    soubojVyresen = Utect(hrac, nepritele, random);
                else
                    VypisZpravu($"❌ {nepritele.Utek()}", ConsoleColor.Red);
                break;
                
            case '4':
                VypisDetailniStav(hrac);
                Console.Clear();
                VypisHerniRamec(hrac);
                VypisNepriteleStav(nepritele);
                break;
        }
        
        if (!hrac.JeNazivu) break;
        
        // Refresh UI po akci
        if (!soubojVyresen)
        {
            Thread.Sleep(1500);
            Console.Clear();
            VypisHerniRamec(hrac);
            VypisNepriteleStav(nepritele);
        }
    }
    
    if (!hrac.JeNazivu) break;
    
    CekejNaPokracovani("Pokračovat v jízdě...");
}

// Konec hry
Console.Clear();
VypisKonecHry(hrac);
Console.CursorVisible = true;

// ═══════════════════════════════════════════════════════════════════
//  HERNÍ FUNKCE
// ═══════════════════════════════════════════════════════════════════

static bool Bojovat(Hrac hrac, INepritele nepritele, Random random)
{
    VypisAkciBox("⚔️ BOJUJEŠ!", ConsoleColor.Red);
    Thread.Sleep(500);
    
    // Šance na vítězství závisí na egu a typu nepřítele
    int sanceNaVitezstvi = 55 + (hrac.Ego / 4) - (nepritele.Sila / 3);
    sanceNaVitezstvi = Math.Clamp(sanceNaVitezstvi, 25, 85);
    
    bool vitezstvi = random.Next(100) < sanceNaVitezstvi;
    
    if (vitezstvi)
    {
        // VÍTĚZSTVÍ - minimální ztráty, možný zisk!
        VypisAkciBox("🏆 VÍTĚZSTVÍ!", ConsoleColor.Green);
        Console.WriteLine($"\n  {nepritele.Porazeni()}");
        
        hrac.ZaznamejPorazeni();
        
        // Malá ztráta ega (boj stojí sílu)
        int ztrataEga = random.Next(3, 8);
        hrac.SnizEgo(ztrataEga);
        
        // Bonus za vítězství!
        int bonusEgo = 15 + random.Next(10);
        hrac.ZvysEgo(bonusEgo);
        
        // Finanční odměna za některé nepřátele
        int odmena = nepritele.FinancniDopad / 4;
        if (odmena > 0)
        {
            hrac.PridejPenize(odmena);
            VypisZmenu($"💰 +{odmena:N0} Kč (ušetřeno/získáno)", ConsoleColor.Green);
        }
        
        VypisZmenu($"💪 Ego: -{ztrataEga} boj, +{bonusEgo} vítězství = +{bonusEgo - ztrataEga} celkem", ConsoleColor.Green);
        
        // Minimální poškození auta při vítězství
        if (nepritele.PoskozeniAuta > 0)
        {
            int realnePosk = Math.Max(1, nepritele.PoskozeniAuta / 4);
            hrac.PoskodAuto(realnePosk);
            VypisZmenu($"🔧 Auto: -{realnePosk}% (lehké škrábance)", ConsoleColor.Yellow);
        }
        
        return true;
    }
    else
    {
        // PROHRA - plné ztráty
        VypisAkciBox("💥 PROHRA!", ConsoleColor.Red);
        Console.WriteLine($"\n  {nepritele.Utok()}");
        
        // Ztráta ega
        int ztrataEga = (int)(nepritele.Sila * (0.6 + random.NextDouble() * 0.4));
        hrac.SnizEgo(ztrataEga);
        VypisZmenu($"💔 Ego: -{ztrataEga}", ConsoleColor.Red);
        
        // Poškození auta
        if (nepritele.PoskozeniAuta > 0)
        {
            int realnePosk = (int)(nepritele.PoskozeniAuta * (0.7 + random.NextDouble() * 0.5));
            hrac.PoskodAuto(realnePosk);
            VypisZmenu($"🔧 Auto: -{realnePosk}%", ConsoleColor.Red);
        }
        
        // Finanční ztráta
        if (nepritele.FinancniDopad > 0)
        {
            int realnaCena = (int)(nepritele.FinancniDopad * (0.8 + random.NextDouble() * 0.4));
            hrac.ZaplatPenize(realnaCena);
            VypisZmenu($"💸 -{realnaCena:N0} Kč", ConsoleColor.Red);
        }
        
        // Další pokus?
        return false;
    }
}

static bool Vyjednavat(Hrac hrac, INepritele nepritele, Random random)
{
    VypisAkciBox("💬 VYJEDNÁVÁŠ...", ConsoleColor.Yellow);
    Thread.Sleep(500);
    
    Console.WriteLine($"\n  {nepritele.Vyjednavani()}");
    
    // Vyjednávání stojí 50-70% původní ceny
    double sleva = 0.4 + random.NextDouble() * 0.2;
    int slevenaCena = (int)(nepritele.FinancniDopad * sleva);
    
    if (hrac.Penize >= slevenaCena)
    {
        hrac.ZaplatPenize(slevenaCena);
        
        // Malá ztráta ega (kompromis)
        int ztrataEga = nepritele.Sila / 4;
        hrac.SnizEgo(ztrataEga);
        
        VypisZmenu($"💰 Zaplaceno: {slevenaCena:N0} Kč (sleva {(int)((1-sleva)*100)}%!)", ConsoleColor.Yellow);
        VypisZmenu($"💔 Ego: -{ztrataEga} (kompromis bolí)", ConsoleColor.Yellow);
        
        hrac.ZaznamejPorazeni();
        return true;
    }
    else
    {
        VypisZpravu($"💸 Nemáš dost peněz! Potřebuješ {slevenaCena:N0} Kč", ConsoleColor.Red);
        return false;
    }
}

static bool Utect(Hrac hrac, INepritele nepritele, Random random)
{
    VypisAkciBox("🏃 UTÍKÁŠ!", ConsoleColor.Cyan);
    Thread.Sleep(500);
    
    Console.WriteLine($"\n  {nepritele.Utek()}");
    
    // Útěk má 75% šanci na úspěch
    if (random.Next(100) < 75)
    {
        int ztrataEga = 10 + random.Next(8);
        hrac.SnizEgo(ztrataEga);
        
        VypisZmenu($"✅ Útěk úspěšný!", ConsoleColor.Green);
        VypisZmenu($"💔 Ego: -{ztrataEga} (hanba!)", ConsoleColor.Yellow);
        return true;
    }
    else
    {
        VypisZpravu("❌ Útěk selhal! Nepřítel útočí!", ConsoleColor.Red);
        Thread.Sleep(1000);
        
        // Poloviční škody při neúspěšném útěku
        int ztrataEga = nepritele.Sila / 2;
        hrac.SnizEgo(ztrataEga);
        VypisZmenu($"💔 Ego: -{ztrataEga}", ConsoleColor.Red);
        
        if (nepritele.PoskozeniAuta > 0)
        {
            int posk = nepritele.PoskozeniAuta / 2;
            hrac.PoskodAuto(posk);
            VypisZmenu($"🔧 Auto: -{posk}%", ConsoleColor.Red);
        }
        
        return false;
    }
}

// ═══════════════════════════════════════════════════════════════════
//  UI FUNKCE
// ═══════════════════════════════════════════════════════════════════

static void VypisAnimovanyUvod()
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Blue;
    
    string[] logo = {
        "    ╔══════════════════════════════════════════════════════════╗",
        "    ║                                                          ║",
        "    ║     ███╗   ██╗ ██████╗  ██████╗███╗   ██╗██╗             ║",
        "    ║     ████╗  ██║██╔═══██╗██╔════╝████╗  ██║██║             ║",
        "    ║     ██╔██╗ ██║██║   ██║██║     ██╔██╗ ██║██║             ║",
        "    ║     ██║╚██╗██║██║   ██║██║     ██║╚██╗██║██║             ║",
        "    ║     ██║ ╚████║╚██████╔╝╚██████╗██║ ╚████║██║             ║",
        "    ║     ╚═╝  ╚═══╝ ╚═════╝  ╚═════╝╚═╝  ╚═══╝╚═╝             ║",
        "    ║                                                          ║",
        "    ║             ███╗   ███╗██╗   ██╗██████╗  █████╗          ║",
        "    ║             ████╗ ████║██║   ██║██╔══██╗██╔══██╗         ║",
        "    ║             ██╔████╔██║██║   ██║██████╔╝███████║         ║",
        "    ║             ██║╚██╔╝██║██║   ██║██╔══██╗██╔══██║         ║",
        "    ║             ██║ ╚═╝ ██║╚██████╔╝██║  ██║██║  ██║         ║",
        "    ║             ╚═╝     ╚═╝ ╚═════╝ ╚═╝  ╚═╝╚═╝  ╚═╝         ║",
        "    ║                                                          ║",
        "    ║        ██████╗ ██╗██████╗ ██╗ ██████╗███████╗            ║",
        "    ║        ██╔══██╗██║██╔══██╗██║██╔════╝██╔════╝            ║",
        "    ║        ██████╔╝██║██║  ██║██║██║     █████╗              ║",
        "    ║        ██╔══██╗██║██║  ██║██║██║     ██╔══╝              ║",
        "    ║        ██║  ██║██║██████╔╝██║╚██████╗███████╗            ║",
        "    ║        ╚═╝  ╚═╝╚═╝╚═════╝ ╚═╝ ╚═════╝╚══════╝            ║",
        "    ║                                                          ║",
        "    ║             ██████╗ ███╗   ███╗██╗    ██╗                ║",
        "    ║             ██╔══██╗████╗ ████║██║    ██║                ║",
        "    ║             ██████╔╝██╔████╔██║██║ █╗ ██║                ║",
        "    ║             ██╔══██╗██║╚██╔╝██║██║███╗██║                ║",
        "    ║             ██████╔╝██║ ╚═╝ ██║╚███╔███╔╝                ║",
        "    ║             ╚═════╝ ╚═╝     ╚═╝ ╚══╝╚══╝                 ║",
        "    ║                                                          ║",
        "    ╚══════════════════════════════════════════════════════════╝"
    };
    
    foreach (var line in logo)
    {
        Console.WriteLine(line);
        Thread.Sleep(30);
    }
    
    Console.ResetColor();
    Thread.Sleep(500);
    
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("\n                    Stiskni ENTER pro pokračování...");
    Console.ResetColor();
    Console.ReadLine();
}

static void VypisHlavniMenu()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(@"
    ╔══════════════════════════════════════════════════════════════╗
    ║                    🚗 NOČNÍ MŮRA 🚗                         ║
    ╠══════════════════════════════════════════════════════════════╣
    ║                                                              ║
    ║   Vítej v noční můře každého řidiče BMW!                    ║
    ║                                                              ║
    ║   🪨 Obrubníky číhají na každém rohu                        ║
    ║   💰 Účty za servis dosahují astronomických výšin           ║
    ║   ⛽ Benzín stojí víc než zlato                             ║
    ║   🔍 STK technici hledají závady pod mikroskopem            ║
    ║   🚗 Fabie v levém pruhu jsou všude                         ║
    ║                                                              ║
    ║   Dokážeš přežít se svým EGEM a PENĚŽENKOU?                 ║
    ║                                                              ║
    ╠══════════════════════════════════════════════════════════════╣
    ║   💪 EGO - tvá hrdost řidiče BMW (HP)                       ║
    ║   💰 PENÍZE - budeš je potřebovat... hodně                  ║
    ║   🔧 AUTO - drž ho v kondici nebo skončíš pěšky             ║
    ╚══════════════════════════════════════════════════════════════╝
    ");
    Console.ResetColor();
}

static void AnimaceStart(Hrac hrac)
{
    Console.Clear();
    
    string[] auto = {
        "                    _______________",
        "                   |  ___________  |",
        "                   | |           | |",
        "                   | |   B M W   | |",
        "                   | |___________| |",
        "                   |_______________|",
        "                  /|               |\\",
        "                 / |    .-\"\"\"-.    | \\",
        "                |  |   /       \\   |  |",
        "                |  |  |  O   O  |  |  |",
        "                |  |   \\       /   |  |",
        "               _|__|____`-...-'____|__|_",
        "              /    \\_______________/    \\",
        "             /  []                   []  \\",
        "            |______________________________|",
        "                 O                   O"
    };
    
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("\n\n");
    foreach (var line in auto)
    {
        Console.WriteLine(line);
        Thread.Sleep(50);
    }
    
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"\n\n          ⚡ {hrac.Jmeno} nasedá do svého {hrac.ModelBMW}!");
    Thread.Sleep(500);
    Console.WriteLine("          🔊 Motor zařve...");
    Thread.Sleep(500);
    Console.WriteLine("          🎵 Reproduktory hrají Rammstein...");
    Thread.Sleep(500);
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\n          🌙 NOČNÍ MŮRA ZAČÍNÁ!");
    Console.ResetColor();
    
    Thread.Sleep(1500);
}

static void VypisHerniRamec(Hrac hrac)
{
    int sirka = 70;
    
    // Horní lišta
    Console.ForegroundColor = ConsoleColor.DarkBlue;
    Console.BackgroundColor = ConsoleColor.Black;
    Console.WriteLine("  ╔" + new string('═', sirka) + "╗");
    Console.Write("  ║");
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write($" 🚗 {hrac.Jmeno}");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write($" | {hrac.ModelBMW}");
    int padding = sirka - 5 - hrac.Jmeno.Length - 3 - hrac.ModelBMW.Length;
    Console.Write(new string(' ', Math.Max(1, padding)));
    Console.ForegroundColor = ConsoleColor.DarkBlue;
    Console.WriteLine("║");
    Console.WriteLine("  ╠" + new string('═', sirka) + "╣");
    
    // Status bary
    Console.Write("  ║ ");
    VypisStatBar("💪 EGO", hrac.Ego, 100, 20, 
        hrac.Ego > 60 ? ConsoleColor.Green : hrac.Ego > 30 ? ConsoleColor.Yellow : ConsoleColor.Red);
    Console.Write("  ");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write($"💰 {hrac.Penize,8:N0} Kč");
    Console.ForegroundColor = ConsoleColor.DarkBlue;
    int pad1 = sirka - 45;
    Console.Write(new string(' ', Math.Max(1, pad1)));
    Console.WriteLine("║");
    
    Console.Write("  ║ ");
    VypisStatBar("🔧 AUTO", hrac.StavAuta, 100, 20,
        hrac.StavAuta > 60 ? ConsoleColor.Cyan : hrac.StavAuta > 30 ? ConsoleColor.Yellow : ConsoleColor.Red);
    Console.Write("  ");
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.Write($"🏆 Skóre: {hrac.PorazeniNepratele,3}");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write($" | 📍 {hrac.NavstivenehoLokace}");
    Console.ForegroundColor = ConsoleColor.DarkBlue;
    int pad2 = sirka - 52;
    Console.Write(new string(' ', Math.Max(1, pad2)));
    Console.WriteLine("║");
    
    Console.WriteLine("  ╚" + new string('═', sirka) + "╝");
    Console.ResetColor();
}

static void VypisStatBar(string nazev, int hodnota, int max, int delka, ConsoleColor barva)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write($"{nazev} ");
    Console.ForegroundColor = barva;
    
    int vyplneno = (int)((double)hodnota / max * delka);
    Console.Write("[");
    Console.Write(new string('█', Math.Min(vyplneno, delka)));
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write(new string('░', Math.Max(0, delka - vyplneno)));
    Console.ForegroundColor = barva;
    Console.Write("]");
    Console.Write($" {hodnota,3}%");
}

static void AnimaceVstupDoLokace(ILokace lokace)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"\n  ═══════════════════════════════════════════════════════════════");
    Console.WriteLine($"  📍 VSTUPUJEŠ DO:");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"     {lokace.Nazev}");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"  ═══════════════════════════════════════════════════════════════");
    Console.ResetColor();
    
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine(lokace.AsciiArt);
    Console.ResetColor();
    
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine($"  {lokace.Popis}");
    Console.ResetColor();
}

static void VypisUdalost(string udalost, Hrac hrac, Random random)
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine($"\n  ⚠️ UDÁLOST: {udalost}");
    Console.ResetColor();
    
    // Některé události způsobí drobné peněžní nebo ego škody
    if (random.Next(100) < 40)
    {
        if (random.Next(2) == 0)
        {
            int skoda = random.Next(3, 10);
            hrac.SnizEgo(skoda);
            VypisZmenu($"💔 Ego: -{skoda}", ConsoleColor.Red);
        }
        else
        {
            int penize = random.Next(100, 500);
            hrac.ZaplatPenize(penize);
            VypisZmenu($"💸 -{penize} Kč", ConsoleColor.Red);
        }
    }
}

static void VypisBonus(Hrac hrac, Random random)
{
    string[] bonusy = {
        "💎 Našel jsi zapomenutou bankovku v kapse!",
        "🎰 Výhra v loterii na účtence!",
        "📱 Prodal jsi fotku svého BMW na Instagram!",
        "🤝 Známý ti vrátil starý dluh!",
        "⭐ Pocit hrdosti z jízdy v BMW ti zvedl ego!"
    };
    
    var bonus = bonusy[random.Next(bonusy.Length)];
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n  🎁 BONUS: {bonus}");
    Console.ResetColor();
    
    if (random.Next(2) == 0)
    {
        int penize = random.Next(500, 2000);
        hrac.PridejPenize(penize);
        VypisZmenu($"💰 +{penize:N0} Kč", ConsoleColor.Green);
    }
    else
    {
        int ego = random.Next(5, 15);
        hrac.ZvysEgo(ego);
        VypisZmenu($"💪 Ego: +{ego}", ConsoleColor.Green);
    }
}

static void AnimaceSetkaniSNepritelem(INepritele nepritele)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\n  ╔════════════════════════════════════════════════════════════╗");
    Console.WriteLine("  ║                    ⚔️ SETKÁNÍ S NEPŘÍTELEM! ⚔️              ║");
    Console.WriteLine("  ╚════════════════════════════════════════════════════════════╝");
    Console.ResetColor();
    
    Thread.Sleep(300);
    VypisNepriteleStav(nepritele);
}

static void VypisNepriteleStav(INepritele nepritele)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n  ┌──────────────────────────────────────────────────────────┐");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"  │  {nepritele.Jmeno,-54} │");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine($"  ├──────────────────────────────────────────────────────────┤");
    
    Console.Write($"  │  ");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write($"Síla: ");
    int sila = Math.Min(nepritele.Sila / 5, 10);
    Console.Write(new string('█', sila));
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write(new string('░', 10 - sila));
    Console.Write($" ({nepritele.Sila})");
    Console.Write(new string(' ', 30));
    Console.WriteLine("│");
    
    Console.Write($"  │  ");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write($"Finanční dopad: {nepritele.FinancniDopad:N0} Kč");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write(new string(' ', 34 - nepritele.FinancniDopad.ToString("N0").Length));
    Console.WriteLine("│");
    
    Console.Write($"  │  ");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write($"Poškození auta: {nepritele.PoskozeniAuta}%");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write(new string(' ', 36 - nepritele.PoskozeniAuta.ToString().Length));
    Console.WriteLine("│");
    
    Console.WriteLine($"  └──────────────────────────────────────────────────────────┘");
    Console.ResetColor();
    
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine($"\n  \"{nepritele.Setkani()}\"");
    Console.ResetColor();
}

static void VypisAkce(INepritele nepritele)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("\n  ┌────────────────────────────────────────────────────────────┐");
    Console.WriteLine("  │                     CO UDĚLÁŠ?                             │");
    Console.WriteLine("  ├────────────────────────────────────────────────────────────┤");
    
    Console.Write("  │  ");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write("[1] ⚔️  BOJOVAT");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("                                       │");
    
    Console.Write("  │  ");
    if (nepritele.LzeVyjednavat)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("[2] 💬 VYJEDNÁVAT");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("[2] 💬 VYJEDNÁVAT (nedostupné)");
    }
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine(nepritele.LzeVyjednavat ? "                                     │" : "                 │");
    
    Console.Write("  │  ");
    if (nepritele.LzeUtect)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("[3] 🏃 UTÉCT");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("[3] 🏃 UTÉCT (nedostupné)");
    }
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine(nepritele.LzeUtect ? "                                          │" : "                      │");
    
    Console.Write("  │  ");
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Write("[4] 📊 ZOBRAZIT STAV");
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("                                    │");
    
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("  └────────────────────────────────────────────────────────────┘");
    Console.ResetColor();
    
    Console.Write("\n  Tvá volba: ");
}

static void VypisZmenu(string text, ConsoleColor barva)
{
    Console.ForegroundColor = barva;
    Console.WriteLine($"  → {text}");
    Console.ResetColor();
}

static void VypisZpravu(string text, ConsoleColor barva)
{
    Console.ForegroundColor = barva;
    Console.WriteLine($"\n  {text}");
    Console.ResetColor();
    Thread.Sleep(1000);
}

static void VypisAkciBox(string text, ConsoleColor barva)
{
    Console.ForegroundColor = barva;
    Console.WriteLine($"\n  ╔════════════════════════════════════════╗");
    int padding = (40 - text.Length) / 2;
    Console.WriteLine($"  ║{new string(' ', padding)}{text}{new string(' ', 40 - padding - text.Length)}║");
    Console.WriteLine($"  ╚════════════════════════════════════════╝");
    Console.ResetColor();
}

static void VypisChybu(string text)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n  ❌ CHYBA: {text}");
    Console.ResetColor();
}

static void CekejNaPokracovani(string text)
{
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine($"\n  [Stiskni ENTER pro {text}]");
    Console.ResetColor();
    Console.ReadLine();
}

static void VypisDetailniStav(Hrac hrac)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(@"
  ╔════════════════════════════════════════════════════════════╗
  ║                    📊 DETAILNÍ STAV 📊                    ║
  ╚════════════════════════════════════════════════════════════╝");
    Console.ResetColor();
    
    Console.WriteLine($"\n  👤 Jméno: {hrac.Jmeno}");
    Console.WriteLine($"  🚗 Vůz:   {hrac.ModelBMW}");
    Console.WriteLine();
    
    Console.Write("  💪 Ego:        ");
    VypisDetailniBar(hrac.Ego, 100, 30, 
        hrac.Ego > 60 ? ConsoleColor.Green : hrac.Ego > 30 ? ConsoleColor.Yellow : ConsoleColor.Red);
    Console.WriteLine($" {hrac.Ego}/100");
    
    Console.Write("  🔧 Stav auta:  ");
    VypisDetailniBar(hrac.StavAuta, 100, 30,
        hrac.StavAuta > 60 ? ConsoleColor.Cyan : hrac.StavAuta > 30 ? ConsoleColor.Yellow : ConsoleColor.Red);
    Console.WriteLine($" {hrac.StavAuta}/100");
    
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"  💰 Peníze:             {hrac.Penize:N0} Kč");
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine($"  🏆 Poražení nepřátelé: {hrac.PorazeniNepratele}");
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine($"  📍 Navštívené lokace:  {hrac.NavstivenehoLokace}");
    Console.ResetColor();
    
    CekejNaPokracovani("návrat");
}

static void VypisDetailniBar(int hodnota, int max, int delka, ConsoleColor barva)
{
    Console.ForegroundColor = barva;
    int vyplneno = (int)((double)hodnota / max * delka);
    Console.Write("[");
    Console.Write(new string('█', Math.Min(vyplneno, delka)));
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write(new string('░', Math.Max(0, delka - vyplneno)));
    Console.ForegroundColor = barva;
    Console.Write("]");
    Console.ResetColor();
}

static void VypisKonecHry(Hrac hrac)
{
    // Animovaný game over
    Console.ForegroundColor = ConsoleColor.DarkRed;
    
    string[] gameOver = {
        "   ██████╗  █████╗ ███╗   ███╗███████╗",
        "  ██╔════╝ ██╔══██╗████╗ ████║██╔════╝",
        "  ██║  ███╗███████║██╔████╔██║█████╗  ",
        "  ██║   ██║██╔══██║██║╚██╔╝██║██╔══╝  ",
        "  ╚██████╔╝██║  ██║██║ ╚═╝ ██║███████╗",
        "   ╚═════╝ ╚═╝  ╚═╝╚═╝     ╚═╝╚══════╝",
        "",
        "    ██████╗ ██╗   ██╗███████╗██████╗ ",
        "   ██╔═══██╗██║   ██║██╔════╝██╔══██╗",
        "   ██║   ██║██║   ██║█████╗  ██████╔╝",
        "   ██║   ██║╚██╗ ██╔╝██╔══╝  ██╔══██╗",
        "   ╚██████╔╝ ╚████╔╝ ███████╗██║  ██║",
        "    ╚═════╝   ╚═══╝  ╚══════╝╚═╝  ╚═╝"
    };
    
    Console.WriteLine("\n");
    foreach (var line in gameOver)
    {
        Console.WriteLine("  " + line);
        Thread.Sleep(80);
    }
    
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine($"\n  {hrac.DuvodKonce}");
    
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n  ════════════════════════════════════════════════════════");
    Console.WriteLine("                      📊 STATISTIKY 📊");
    Console.WriteLine("  ════════════════════════════════════════════════════════");
    Console.ResetColor();
    
    Console.WriteLine($"  👤 Hráč:               {hrac.Jmeno}");
    Console.WriteLine($"  🚗 Vůz:                {hrac.ModelBMW}");
    Console.WriteLine($"  📍 Navštívené lokace:  {hrac.NavstivenehoLokace}");
    Console.WriteLine($"  🏆 Poražení nepřátelé: {hrac.PorazeniNepratele}");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"  💰 Zbývající peníze:   {hrac.Penize:N0} Kč");
    Console.ResetColor();
    Console.ForegroundColor = hrac.Ego > 0 ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"  💔 Konečné ego:        {hrac.Ego}%");
    Console.ResetColor();
    Console.ForegroundColor = hrac.StavAuta > 0 ? ConsoleColor.Cyan : ConsoleColor.Red;
    Console.WriteLine($"  🔧 Stav auta:          {hrac.StavAuta}%");
    Console.ResetColor();
    
    // Výpočet skóre
    int skore = (hrac.PorazeniNepratele * 150) + 
                (hrac.NavstivenehoLokace * 75) + 
                (hrac.Penize / 50) +
                (hrac.Ego * 5) +
                (hrac.StavAuta * 5);
    
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("\n  ════════════════════════════════════════════════════════");
    Console.WriteLine($"              ⭐ CELKOVÉ SKÓRE: {skore:N0} bodů ⭐");
    Console.WriteLine("  ════════════════════════════════════════════════════════");
    Console.ResetColor();
    
    string hodnoceni = skore switch
    {
        < 300 => "🥉 BMW Nováček - Měl bys zvážit MHD...",
        < 600 => "🥈 BMW Nadšenec - Zatím jsi přežil!",
        < 1000 => "🥇 BMW Veterán - Obrubníky se tě bojí!",
        < 2000 => "💎 BMW Mistr - Účty tě nezlomí!",
        _ => "👑 BMW LEGENDA - Ani Fabie v levém pruhu tě nezastaví!"
    };
    
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine($"\n  {hodnoceni}");
    Console.ResetColor();
    
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("\n  [Stiskni ENTER pro ukončení]");
    Console.ResetColor();
    Console.ReadLine();
}
