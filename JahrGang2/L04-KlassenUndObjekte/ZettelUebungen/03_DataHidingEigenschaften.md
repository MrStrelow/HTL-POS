<style>
html body { font-size: 13px !important; line-height: 1.4 !important; }
html body pre, html body pre code { font-size: 11px !important; line-height: 1.3 !important; padding: .5em .8em !important; }
html body p, html body ol, html body pre { margin-top: 3px !important; margin-bottom: 6px !important; }
/* Code-Snippet nie zerschneiden, Text bleibt beim folgenden Code */
html body pre { break-inside: avoid !important; page-break-inside: avoid !important; }
html body p { break-after: avoid !important; page-break-after: avoid !important; }
html body h2 { font-size: 1.3em !important; margin: 12px 0 6px !important; padding-bottom: 2px !important; }
</style>

**Zettelübung: Data Hiding und Eigenschaften 🔒** (10 Minuten)

**Name:** 
_ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** 
_ _ _ _ _ _ _ _ _ _ _ _ 

## Übung 1: Ergänze die Eigenschaft

**Unsere Welt: ein Akku.** Sein Ladestand liegt immer zwischen 0 und 100 Prozent. Ergänze die Lücken. Schreib die Eigenschaft ``Name`` ganz selbst (eine Zeile). Ein Wert unter 0 oder über 100 soll bei ``Ladestand`` **ignoriert** werden (Guard-Clause).

```csharp
class Akku
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    ________ int _ladestand;
    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    // Name: Auto-Eigenschaft – lesen darf jeder, ändern nur die Klasse selbst
    ________________________________________
    public int Ladestand
    {
        get { ________ _ladestand; }
        set
        {
            if (________ < 0 || ________ > 100) { return; }
            _ladestand = ________;
        }
    }
    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften,
    //                  deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    // (keine)

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Akku(string name)
    {
        ________ = name;
        _ladestand = 0;
    }
    // Verhalten -> umgesetzt mit Methoden
    public void Laden(int prozent)
    {
        ________ = Begrenzen(_ladestand + prozent);   // über die Eigenschaft (Guard!)
    }
    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    ________ int Begrenzen(int wert)
    {
        if (wert > 100) { ________ 100; }
        return ________;
    }
}
```

## Übung 2: Finde die Fehler

Markiere jede Zeile, die **nicht kompiliert**, mit ❌. Begründe kurz.

```csharp
Akku akku = new Akku("Handy");   // 1
akku._ladestand = 150;           // 2  ____________________________________
akku.Name = "Laptop";            // 3  ____________________________________
akku.Ladestand = 150;            // 4  ____________________________________
akku.Laden(80);                  // 5  ____________________________________
akku.Begrenzen(30);              // 6  ____________________________________
```

## Übung 3: Kurz gefragt

#### 1. - Ausgabe
Die ❌-Zeilen werden gelöscht. Danach steht noch: ``Console.WriteLine($"{akku.Name}: {akku.Ladestand} %");``. Gib die Ausgabe an.

``Ausgabe: _____________________________``

#### 2. - Zeile 4
Zeile 4 kompiliert. Erkläre, warum der Akku danach trotzdem **nicht** 150 % hat.
```
___________________________________________________________
___________________________________________________________
```

**3. - Klassendiagramm:** Schreib vor jedes Mitglied **+** oder **-**:  ``___ _ladestand``  ``___ Name``  ``___ Ladestand``  ``___ Laden()``  ``___ Begrenzen()``
