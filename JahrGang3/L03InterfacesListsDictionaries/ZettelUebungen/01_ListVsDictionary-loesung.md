**Lösung Zettelübung: Liste oder Dictionary? 🍽️**

```csharp
schlange.Add("Ali");
schlange.Add("Bea");
schlange.Insert(0, "Cem");
schlange.Remove("Ali");
Console.WriteLine($"{schlange[0]} {schlange.Count}");

Dictionary<string, int> guthaben = new Dictionary<string, int>();
guthaben["Cem"] = 3;
Console.WriteLine(guthaben.TryAdd("Cem", 10));
if (guthaben.TryGetValue("Dan", out int geld))
guthaben.Remove("Cem");
```

1. Ausgabe:
   ```
   Cem 2
   False
   Dan unbekannt
   1 1
   ```
   * ``Cem 2``: Cem steht vorne, Ali ist weg → Cem, Bea.
   * ``False``: ``TryAdd`` fügt nur ein, wenn es den Key **noch nicht** gibt. Cem bleibt bei 3.
   * ``Dan unbekannt``: ``TryGetValue`` liefert ``false`` – kein Absturz wie bei ``guthaben["Dan"]`` (``KeyNotFoundException``).
   * ``1 1``: Bea hat 5 − 4 = 1 Euro, nach ``Remove("Cem")`` ist nur noch ein Eintrag da.
2. a) **Liste** – die **Reihenfolge** zählt, es gibt keinen Schlüssel. b) **Dictionary** – wir **schlagen über einen Schlüssel nach** (Gericht → Preis), ohne alle durchzugehen. c) **Dictionary** – die Ausweis-Nummer ist ein eindeutiger Schlüssel. (Eine Liste mit Index ginge nur, wenn die Nummern lückenlos bei 0 beginnen.)
3. **Nicht gut:** Zwei Schüler:innen können **gleich heißen**, und ein Name kann sich **ändern**. Ein Key muss **eindeutig** sein und darf sich **nie ändern** – besser die Schülerausweis-Nummer.
