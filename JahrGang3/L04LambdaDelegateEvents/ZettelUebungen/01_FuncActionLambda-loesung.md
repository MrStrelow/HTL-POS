**Lösung Zettelübung: Funktionen in Variablen λ**

1. Der **letzte** Typ bei `Func` ist die Rückgabe. `Action` hat keine Rückgabe.

| Variable | Parameter-Typen | Rückgabetyp |
|---|---|---|
| `doppelt` | `int` | `int` |
| `plus` | `int, int` | `int` |
| `istGerade` | `int` | `bool` |
| `sag` | `string` | keiner (`void`) |

2. Ausgabe (echter Lauf):
```
>> 4 -> 8
>> 10 -> 20
>> Summe: 7
```
   3 und 7 sind ungerade → nichts. `doppelt(3)` = 6, `plus(6, 1)` = 7.

3.
```csharp
Func<string, int> laenge = s => s.Length;
Action<int> zeige = n => Console.WriteLine(new string('*', n));
```
   `laenge("Hallo")` = 5 → `zeige(5)` gibt `*****` aus.

4.
   * `Action<int> quadrat = x => x * x;` – Eine `Action` hat **keine Rückgabe**. `x * x` ist aber nur ein Wert und keine Anweisung. Fehler **CS0201** (nur Zuweisung, Aufruf, … als Anweisung erlaubt). Richtig: `Func<int, int> quadrat = x => x * x;`
   * `Func<int> f = x => x;` – `Func<int>` hat **keinen Parameter**, nur eine Rückgabe vom Typ `int`. Die Lambda hat aber einen Parameter `x`. Fehler **CS1593** (Delegate 'Func<int>' does not take 1 arguments). Richtig: `Func<int, int> f = x => x;`

5. `IComparer<Geraet>` hat **nur eine** Methode `Compare`. Die Klasse verpackt also nur **eine Funktion** mit der Signatur `(Geraet, Geraet) → int`. Genau diese Signatur hat der Delegate `Comparison<Geraet>`, und `Sort` nimmt ihn an: `geraete.Sort((a, b) => a.PingMs.CompareTo(b.PingMs));`
   Eine Lambda ist **eine** Methode. Ein Interface mit zwei Methoden bräuchte zwei Funktionen (und oft gemeinsamen Zustand) – dafür bleibt die Klasse das richtige Werkzeug.
