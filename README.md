# 🚗 Noční Můra Řidiče BMW

Konzolová hra simulující nekonečnou noční můru každého řidiče prémiového vozu.

## 🎮 O hře

Procházej lokacemi, setkávej se s "bossy" a snaž se přežít co nejdéle s intaktním **egem**, **peněženkou** a **autem**.

### Lokace & Bossové

| Lokace | Boss | Nebezpečí |
|--------|------|-----------|
| 🅿️ Parkoviště u Tesca | Zákeřný Obrubník | Poškození auta |
| 🔧 BMW Servis | Účet Za Servis | Finanční dopad 45k! |
| ⛽ Benzínka | Palivový Stojan | Drahé palivo |
| 🔍 STK | Přísný Technik | Nečekané závady |
| 🛣️ Dálnice D1 | Fabia v levém pruhu | Ztráta ega |

### Herní mechaniky

- **💪 Ego (HP)** - Když klesne na 0, začneš přemýšlet o Škodě Octavia
- **💰 Peníze** - Startuješ s 50 000 Kč
- **🔧 Stav auta** - Obrubníky jsou zákeřné

### Akce v boji

| Akce | Efekt |
|------|-------|
| ⚔️ Bojovat | Riskantní, ale vítězství = bonus |
| 💬 Vyjednávat | Sleva 30-50%, ale ne vždy možné |
| 🏃 Utéct | 75% úspěch, ztráta ega |

## 🚀 Spuštění

```bash
cd nocni-mura-ridice-bmw
dotnet run
```

## 🏗️ Architektura

**Self-Registration Pattern** - přidání nové lokace nevyžaduje úpravu herní smyčky:

```csharp
public class NovaLokace : ILokace
{
    public NovaLokace()
    {
        RegistrLokaci.Instance.Registruj(this);
    }
    // ...
}
```

## 📁 Struktura projektu

```
nocni-mura-ridice-bmw/
├── Program.cs          # Hlavní herní smyčka
├── ILokace.cs          # Rozhraní pro lokace
├── INepritele.cs       # Rozhraní pro nepřátele
├── RegistrLokaci.cs    # Singleton registr
├── Hrac.cs             # Třída hráče
└── Lokace/
    ├── ParkovisteTesco.cs
    ├── Autoservis.cs
    ├── Benzinka.cs
    ├── STK.cs
    └── Dalnice.cs
```

## 🛠️ Technologie

- .NET 8.0
- C# 12
- Konzolová aplikace s UTF-8 a ANSI barvami

---

*Vytvořeno jako demonstrace rozšiřitelné architektury s registračním vzorem.*
