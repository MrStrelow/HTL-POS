<style>
html body { font-size: 13px !important; line-height: 1.4 !important; }
html body pre, html body pre code { font-size: 11px !important; line-height: 1.3 !important; padding: .5em .8em !important; }
html body p, html body ol, html body pre { margin-top: 3px !important; margin-bottom: 6px !important; }
/* Code-Snippet nie zerschneiden, Text bleibt beim folgenden Code */
html body pre { break-inside: avoid !important; page-break-inside: avoid !important; }
html body p { break-after: avoid !important; page-break-after: avoid !important; }
</style>

**Zettelübung: Funktionen in Variablen λ** (ca. 10 min)
**Name:** _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** _ _ _ _ _ _ _ _ _ _ _ _ 

```csharp
Func<int, int> doppelt = x => x * 2;
Func<int, int, int> plus = (a, b) => a + b;
Func<int, bool> istGerade = x => x % 2 == 0;
Action<string> sag = text => Console.WriteLine($">> {text}");

List<int> zahlen = new List<int> { 3, 4, 7, 10 };
foreach (int z in zahlen)
{
    if (istGerade(z))
    {
        sag($"{z} -> {doppelt(z)}");
    }
}
sag($"Summe: {plus(doppelt(3), 1)}");
```

1. **Gib** für jede der vier Variablen **an**: Welche Parameter-Typen hat sie, welchen Rückgabetyp?

| Variable | Parameter-Typen | Rückgabetyp |
|---|---|---|
| ``doppelt`` | | |
| ``plus`` | | |
| ``istGerade`` | | |
| ``sag`` | | |

2. **Berechne** die Ausgabe des Programms.
$\$
$\$

3. **Ergänze** die Lambdas, sodass ``zeige(laenge("Hallo"));`` die Ausgabe ``*****`` erzeugt:
```csharp
Func<string, int> laenge = _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ ;
Action<int> zeige = n => Console.WriteLine(new string('*', _ _ _ ));
```

4. **Finde den Fehler** in beiden Zeilen und **begründe**, warum der Compiler sie ablehnt:
```csharp
Action<int> quadrat = x => x * x;
Func<int> f = x => x;
```
$\$
$\$

5. **Erkläre**, warum man ``class NachPing : IComparer<Geraet>`` durch eine Lambda ersetzen kann. Warum geht das bei einem Interface mit **zwei** Methoden nicht?
$\$
$\$

