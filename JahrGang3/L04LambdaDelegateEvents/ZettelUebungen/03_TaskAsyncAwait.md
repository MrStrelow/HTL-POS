<style>
html body { font-size: 13px !important; line-height: 1.4 !important; }
html body pre, html body pre code { font-size: 11px !important; line-height: 1.3 !important; padding: .5em .8em !important; }
html body p, html body ol, html body pre { margin-top: 3px !important; margin-bottom: 6px !important; }
/* Code-Snippet nie zerschneiden, Text bleibt beim folgenden Code */
html body pre { break-inside: avoid !important; page-break-inside: avoid !important; }
html body p { break-after: avoid !important; page-break-after: avoid !important; }
</style>

**Zettelübung: Zwei Downloads ⏳** (ca. 10 min)
**Name:** _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** _ _ _ _ _ _ _ _ _ _ _ _ 

```csharp
static async Task<int> LadenAsync(string datei, int ms)
{
    Console.WriteLine($"lade {datei}");
    await Task.Delay(ms);
    Console.WriteLine($"fertig {datei}");
    return ms / 100;
}

Task<int> a = LadenAsync("A", 2000);
Task<int> b = LadenAsync("B", 1000);
Console.WriteLine("warte ...");
int x = await a;
int y = await b;
Console.WriteLine($"Summe: {x + y}");
```

1. **Gib** die Ausgabe des Programms in der richtigen Reihenfolge **an**.
$\$
$\$

2. **Berechne**, wie lange das Programm ungefähr läuft. Wie lange dauert es, wenn man schreibt: ``int x = await LadenAsync("A", 2000);`` und danach ``int y = await LadenAsync("B", 1000);``? **Begründe**.
$\$
$\$

3. **Erkläre** in eigenen Worten, was ein ``Task<int>`` ist. Wie heißt das in JavaScript?
$\$
$\$

4. **Finde den Fehler** und **verbessere** die Zeile: ``int z = LadenAsync("C", 500);``
$\$
$\$

5. **Vergleiche** ``Thread.Sleep(2000)`` und ``await Task.Delay(2000)``.
$\$
$\$

