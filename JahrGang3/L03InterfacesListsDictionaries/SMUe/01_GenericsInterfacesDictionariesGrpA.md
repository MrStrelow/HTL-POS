<style>
html body { font-size: 13px !important; line-height: 1.45 !important; }
html body pre, html body pre code { font-size: 11px !important; line-height: 1.35 !important; padding: .6em .8em !important; }
html body h2 { font-size: 1.3em !important; margin: 14px 0 6px !important; padding-bottom: 2px !important; }
html body p, html body ol, html body pre { margin-top: 4px !important; margin-bottom: 8px !important; }
/* Aufgabe + Code-Snippet auf einer Seite halten */
html body pre { break-inside: avoid !important; page-break-inside: avoid !important; }
html body h2, html body h2 + p, html body h2 ~ p, html body h2 ~ ul { break-after: avoid !important; page-break-after: avoid !important; }
</style>

**Schriftliche Mitarbeitsüberprüfung - Generics, Interfaces und Dictionaries**
PoS - CAMM - 3CHIF - Gruppe A

**Name:** 
_ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** 
_ _ _ _ _ _ _ _ _ _ _ _ 

## Aufgabe 1 - **Konzepte**
1. Beschreibe den Unterschied zwischen ``abstrakten Klassen`` und ``Interfaces``.
$\\$
$\\$
$\\$

1. ``IReservierbar`` hat ``Methoden`` und ``Eigenschaften``. Beschreibe was ``where T : IReservierbar`` bei ``Variablen`` *t* des ``Typs`` *T* in einer ``Methode`` oder ``Klasse`` erlaubt.
$\\$
$\\$
$\\$

## Aufgabe 2 - **Lückentext: Typparameter, Interfaces und Dictionaries**
Ein generisches ``Verzeichnis<T>`` speichert alles, was reserviert werden kann, und findet es über den **Namen**. Ergänze die Lücken.

```csharp
Verzeichnis<______> raeume = new Verzeichnis<______>();
Console.WriteLine(raeume.Hinzufuegen(new Raum("E01", 30)));
Console.WriteLine(raeume.Hinzufuegen(new Raum("Turnsaal", 120)));
Console.WriteLine(raeume.Hinzufuegen(new Raum("E01", 24)));
if (raeume.TryFinde("E01", ______ Raum? r)) { Console.WriteLine(r.Reservieren(25)); }
Console.WriteLine(raeume.GesamtPlaetze());

______________ IReservierbar
{
    string Name { ______ }
    int Plaetze { get; }
    bool Reservieren(int personen)______
}

class Raum : ______________
{
    public string Name { get; }
    public int Plaetze { get; }
    public Raum(string name, int plaetze) { Name = name; Plaetze = plaetze; }
    public bool Reservieren(int personen) { return personen <= Plaetze; }
}

class Verzeichnis<____> ________ T : IReservierbar
{
    private Dictionary<__________, ____> _nachName = new Dictionary<__________, ____>(); // ... findet den Value über einen **Namen**.
    public bool Hinzufuegen(T x) { return _nachName.TryAdd(x.Name, x); } 
    public bool TryFinde(string name, out T? x) { return _nachName.________________(name, out x); }
    public int GesamtPlaetze()
    {
        int summe = 0;
        foreach (T x in _nachName.____________) { summe += x.________; }
        return summe;
    }
}
```

## Aufgabe 3 - **Code analysieren**
Eine Bibliothek verwaltet **10 000 000** Medien. Gesucht wird **immer** über die eindeutige *Inventarnummer*. Ein *Buch* soll man **ausleihen und kaufen** können. Analysiere den Code:
* Ist hier ein ``Interface`` oder eine ``abstrakte Klasse`` sinnvoll?
* Wird eine ``Liste`` oder ein ``Dictionary`` verwendet – und passt das?

Markiere die betroffenen Stellen, begründe und beschreibe, **wie es besser wäre**.

```csharp
abstract class Ausleihbar
{
    public abstract int Inventarnummer { get; }
    public abstract void Ausleihen();
}
abstract class Verkaufbar
{
    public abstract decimal Preis { get; }
}
class Dvd : Ausleihbar
{
    public override int Inventarnummer { get; }
    public Dvd(int inventarnummer) { Inventarnummer = inventarnummer; }
    public override void Ausleihen() { Console.WriteLine($"DVD {Inventarnummer} ausgeliehen"); }
}
class Buch : Ausleihbar, Verkaufbar      // Mehrfachvererbung?
{
    public override int Inventarnummer { get; }
    public override decimal Preis { get; }
    public Buch(int inventarnummer, decimal preis) { Inventarnummer = inventarnummer; Preis = preis; }
    public override void Ausleihen() { Console.WriteLine($"Buch {Inventarnummer} ausgeliehen"); }
}

class Bibliothek
{
    private List<Ausleihbar> _medien = new List<Ausleihbar>();
    public void Aufnehmen(Ausleihbar m) { _medien.Add(m); }
    public Ausleihbar? Finde(int inventarnummer)
    {
        foreach (Ausleihbar m in _medien)
        {
            if (m.Inventarnummer == inventarnummer) { return m; }
        }
        return null;
    }
}
```
