**Lösung Zettelübung: Zwei Downloads ⏳**

1. Ausgabe (echter Lauf):
```
lade A
lade B
warte ...
fertig B
fertig A
Summe: 30
```
   Beide Methoden laufen bis zum ersten `await` und geben dann sofort ihren Task zurück. B wartet nur 1 s und ist darum **vor** A fertig. `x` = 20, `y` = 10.

2. Etwa **2 s**: A und B laufen gleichzeitig, es zählt die längste Wartezeit. Mit `await` direkt beim Aufruf startet B erst, wenn A fertig ist → 2 s + 1 s = **3 s** (gemessen: 3,0 s).

3. Ein `Task<int>` ist ein **Versprechen**: „Du bekommst eine Zahl, aber vielleicht erst später.“ Mit `await` holt man das Ergebnis, sobald es da ist. In JavaScript heißt das **Promise**.

4. Fehler **CS0029**: `LadenAsync` liefert ein `Task<int>`, kein `int`. Richtig: `int z = await LadenAsync("C", 500);` (oder `Task<int> z = LadenAsync("C", 500);`).

5. `Thread.Sleep` **blockiert**: Das Programm steht und kann nichts anderes tun. `await Task.Delay` wartet, **ohne zu blockieren**: Andere Tasks laufen weiter (und eine App friert nicht ein).
