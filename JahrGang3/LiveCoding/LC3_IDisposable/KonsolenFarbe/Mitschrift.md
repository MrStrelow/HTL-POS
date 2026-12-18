# Mitschrift: IDisposable selbst umsetzen – Konsolenfarbe

Projekt: ``LC3_IDisposable/KonsolenFarbe``
Beim Kassabon ruft ``Dispose()`` nur ``_writer.Dispose()`` auf. Jetzt räumen wir **selbst** auf.

## 1. Die Klasse
```csharp
public class KonsolenFarbe : IDisposable
{
    private ConsoleColor _alteFarbe;

    public KonsolenFarbe(ConsoleColor neueFarbe)
    {
        _alteFarbe = Console.ForegroundColor;   // merken
        Console.ForegroundColor = neueFarbe;    // verändern
    }

    public void Dispose()
    {
        Console.ForegroundColor = _alteFarbe;   // zurücksetzen
    }
}
```
* Konstruktor: Farbe merken und ändern.
* ``Dispose()``: Farbe zurücksetzen.

## 2. Das Program
Das ``Program`` ändert sich nie. Es übergibt nur das Dictionary:
```csharp
Dictionary<string, int> noten = new Dictionary<string, int>();
noten.Add("Anna", 5);
noten.Add("Ben", 7);     // ungültig -> NoteUngueltigException
noten.Add("Cem", 5);

Notenliste.RotAusgeben(noten);
Console.WriteLine("Diese Zeile sollte weiß sein.");
```
Alle Varianten stehen in ``Notenliste.RotAusgeben``. Immer nur **eine** ist aktiv – zum Herzeigen umkommentieren.

## 3. Die Varianten in ``RotAusgeben``

### Variante 1: ohne using ❌
```csharp
try
{
    KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red);
    foreach (KeyValuePair<string, int> eintrag in noten)
    {
        Ausgeben(eintrag.Key, eintrag.Value);   // Ben 7 -> Exception
    }
    rot.Dispose();                              // übersprungen!
}
catch (NoteUngueltigException e)
{
    Console.WriteLine("Fehler: " + e.Message);
}
```
* Die Exception springt zum ``catch``. ``rot.Dispose()`` läuft nie.
* **Alles** danach ist rot – auch die Zeile im ``Program``.

### Variante 2: try / catch / finally ✅
```csharp
KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red);
try
{
    foreach (...) { Ausgeben(eintrag.Key, eintrag.Value); }
}
catch (NoteUngueltigException e)
{
    Console.WriteLine("Fehler: " + e.Message);  // noch ROT
}
finally
{
    rot.Dispose();                              // läuft IMMER
}
```
* ``finally`` läuft immer – mit und ohne Exception.
* Reihenfolge: ``try`` → ``catch`` → ``finally``. Darum ist die Fehlermeldung noch **rot**.
* Das Objekt steht **vor** dem ``try`` – sonst kennt ``finally`` die Variable nicht.

### Variante 3: using ohne catch
```csharp
using (KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red))
{
    foreach (...) { Ausgeben(eintrag.Key, eintrag.Value); }
}                                               // rot.Dispose()
```
* ``using`` = ``try`` + ``finally { rot.Dispose(); }``. Die Farbe wird zurückgesetzt.
* ``using`` **fängt keine Exception**. Sie fliegt ins ``Program`` → Absturz („Unhandled exception“).

### Variante 4: verschachtelt
```csharp
using (KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red))
{
    foreach (...)
    {
        if (eintrag.Value == 5)
        {
            using (KonsolenFarbe gelb = new KonsolenFarbe(ConsoleColor.Yellow))
            {
                Ausgeben(eintrag.Key, eintrag.Value);   // gelb
            }                                           // zurück auf ROT, nicht weiß
        }
        ...
    }
}
```
(im Projekt mit ``try``/``catch`` außen herum)
* Jedes Objekt merkt sich **seine** alte Farbe.

### Variante 5: catch außen, using innen ✅ (aktiv)
```csharp
try
{
    using (KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red))
    {
        foreach (...) { Ausgeben(eintrag.Key, eintrag.Value); }
    }                                           // rot.Dispose()
}
catch (NoteUngueltigException e)
{
    Console.WriteLine("Fehler: " + e.Message);  // schon WEISS
}
```
Ausgabe:
```
Anna   5                              ← rot
Fehler: Note 7 für Ben ist ungültig   ← weiß
Diese Zeile sollte weiß sein.         ← weiß
```
* Reihenfolge: Exception → ``Dispose()`` → ``catch``. Darum ist die Meldung schon weiß.
* Cem fehlt: Nach dem ``catch`` geht es **nach** dem ``try`` weiter, nicht in der Schleife.

## 4. Merke
* ``using`` = **aufräumen**. ``catch`` = **reagieren**.
* ``using`` geht nur mit Klassen, die ``IDisposable`` umsetzen.
* ``IDisposable`` nur, wenn es nach der Arbeit **etwas aufzuräumen** gibt (Datei, Verbindung, Farbe …).

| | Kassabon | KonsolenFarbe |
|---|---|---|
| was macht ``Dispose()``? | ruft ``_writer.Dispose()`` auf | setzt die Farbe **selbst** zurück |
| ohne ``Dispose()`` | Datei gesperrt, Inhalt fehlt | alles danach rot |
