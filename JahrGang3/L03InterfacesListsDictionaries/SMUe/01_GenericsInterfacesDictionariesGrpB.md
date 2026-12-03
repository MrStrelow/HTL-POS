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
PoS - CAMM - 3CHIF - Gruppe B

**Name:** 
_ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** 
_ _ _ _ _ _ _ _ _ _ _ _ 

## Aufgabe 1 - **Konzepte**
1. Beschreibe den Unterschied zwischen einer ``Liste`` und einem ``Dictionary``.
$\\$
$\\$
$\\$

1. Beschreibe warum ein ``Interface`` keine ``Felder`` haben darf. Wie kann es trotzdem eine **hat-Beziehung** vorschreiben?
$\\$
$\\$
$\\$

## Aufgabe 2 - **Lückentext: Typparameter, Interfaces, Listen und Dictionaries**
Ein generischer ``Sortierer<T>`` sortiert Sendungen nach ihrem **Ziel** in Listen ein. Sperrgut (über 10 kg) wird nicht angenommen. Ergänze die Lücken.

```csharp
Sortierer<Paket> lager = new Sortierer<______>();
Console.WriteLine(lager.Einsortieren(new Paket("Wien", 2.5)));
Console.WriteLine(lager.Einsortieren(new Paket("Graz", 12.0)));
Console.WriteLine(lager.Einsortieren(new Paket("Wien", 4.0)));
Console.WriteLine(lager.Anzahl("Wien"));
Console.WriteLine(lager.Gewicht("Wien"));
Console.WriteLine(lager.Anzahl("Graz"));

______________ ISendung
{
    string Ziel { ______ }
    double Gewicht { get; }
    bool IstSperrgut()______
}

class Paket : ______________
{
    public string Ziel { get; }
    public double Gewicht { get; }
    public Paket(string ziel, double gewicht) { Ziel = ziel; Gewicht = gewicht; }
    public bool IstSperrgut() { return Gewicht > 10; }
}

class Sortierer<____> ________ T : ISendung
{
    private Dictionary<string, __________> _nachZiel = new Dictionary<string, List<T>>(); // Ziel → alle Sendungen dorthin
    public bool Einsortieren(T s)
    {
        if (s.________________()) { return false; }
        if (!_nachZiel.ContainsKey(s.Ziel)) { _nachZiel[s.Ziel] = new __________(); }
        _nachZiel[s.Ziel].______(s);
        return true;
    }
    public int Anzahl(string ziel)
    {
        if (_nachZiel.TryGetValue(ziel, ______ List<T>? liste)) { return liste.________; }
        return 0;
    }
    public double Gewicht(string ziel)
    {
        double summe = 0;
        if (_nachZiel.TryGetValue(ziel, out List<T>? liste))
        {
            foreach (____ s in liste) { summe += s.__________; }
        }
        return summe;
    }
}
```

## Aufgabe 3 - **Code analysieren**
Ein Lieferdienst kassiert mit verschiedenen Zahlungsarten und druckt Belege. Ein *Gutschein* soll man **bezahlen und ausdrucken** können. Die Stopps einer Lieferung werden der **Reihe nach** angefahren, dazwischen kann ein Stopp eingeschoben werden. Analysiere den Code:
* Ist hier ein ``Interface`` oder eine ``abstrakte Klasse`` sinnvoll?
* Wird eine ``Liste`` oder ein ``Dictionary`` verwendet – und passt das?

Markiere die betroffenen Stellen, begründe und beschreibe, **wie es besser wäre**.

```csharp
abstract class Zahlungsart
{
    public abstract bool Bezahlen(decimal betrag);
}
abstract class Druckbar
{
    public abstract string Drucken();
}
class Karte : Zahlungsart
{
    public override bool Bezahlen(decimal betrag) { return betrag <= 500; }
}
class Gutschein : Zahlungsart, Druckbar      // Mehrfachvererbung?
{
    public override bool Bezahlen(decimal betrag) { return betrag <= 50; }
    public override string Drucken() { return "Gutschein über 50 Euro"; }
}

class Lieferung
{
    private Dictionary<int, string> _stopps = new Dictionary<int, string>();   // 1 → "Hauptstraße 3", 2 → ...
    public void Anhaengen(string adresse) { _stopps[_stopps.Count + 1] = adresse; }
    public void Einschieben(int position, string adresse)
    {
        for (int i = _stopps.Count; i >= position; i--) { _stopps[i + 1] = _stopps[i]; }
        _stopps[position] = adresse;
    }
    public string NaechsterStopp() { return _stopps[1]; }
}
```
