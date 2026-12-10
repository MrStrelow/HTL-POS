Welche ``Konzepte`` der Programmiersprache üben wir hier?
* **Neu:** ein **2D-Array**, eine **Liste** (``List``) und ein **Dictionary**
* Wiederholung aus Variante 2: ``Properties`` (``{ get; private set; }``) und ``private`` ``Felder`` mit ``_``
* Ein **2D-Array** als Spielfeld: ``string[,]``
* hat-Beziehungen zu **vielen** Objekten: ``List<Seedling>`` im Hamster, ``Dictionary<(int x, int y), Seedling>`` in der ``Plane``
* Wiederholung: ``foreach``, ``Guard-Clauses``

Welche ``Denkweisen`` üben wir hier?
* Wer **hat** was? Der Hamster hat **seine** Seedlings im Mund, die ``Plane`` hat die Seedlings, die noch auf dem Spielfeld liegen.
* Warum ein ``Dictionary``? Die ``Plane`` will schnell wissen: Liegt **auf dieser Position** ein Seedling?

Aufwand: ca. 1–2 Stunden. Eine Lösung findest du im Ordner [Loesung](Loesung/) – schau sie dir nur an, wenn du gar nicht weiterkommst.

>🐹 **Die Hamster-Reihe:** Das ist **Variante 3**. In [Variante 1](../Aufgabe01-Hamster-v1/Angabe.md) haben wir die drei Klassen angelegt und verbunden, in [Variante 2](../Aufgabe02-Hamster-v2/Angabe.md) ihren Zustand mit ``Properties`` geschützt. Jetzt laufen die Hamster über ein **gezeichnetes** Spielfeld und fressen. In [Variante 4](../Aufgabe07-Hamster-v4/Angabe.md) laufen sie dann zufällig und fragen die ``Plane``, wohin sie dürfen.

## Hamster v3
Alle Hamster gehen **gemeinsam** einen festen Weg: rechts, rechts, unten, unten, links, oben. Steht ein Hamster danach auf einem Seedling, frisst er ihn: Der Seedling kommt in **seinen Mund** und verschwindet vom Spielfeld.

| ``Klasse`` | ``Felder`` / ``Properties`` (``Zustand``) | ``Methoden`` (``Verhalten``) | hat-Beziehung |
|---|---|---|---|
| ``Seedling`` 🌱 | ``Position``, ``Representation`` | – | – |
| ``Hamster`` 🐹 | ``Position``, ``Representation``, **eine Liste von Seedlings im Mund** | sich bewegen, fressen | **viele** Seedlings (``Mouth``) |
| ``Plane`` | 2D-Array zum Zeichnen, ``Size``, **ein Array von Hamstern**, **ein Dictionary von Seedlings** | simulieren, sich zeichnen | **viele** Hamster (``_hamsters``), **viele** Seedlings (``_seedlings``) |

>Die hat-Beziehung ist **auch** ein ``Feld`` bzw. eine ``Property`` – deshalb steht sie in beiden Spalten.

### Neu in dieser Variante

#### Das 2D-Array: das Spielfeld zum Zeichnen
Ein **2D-Array** ist eine Tabelle mit **Zeilen** und **Spalten**. Jedes Feld hat **zwei** Indizes: zuerst die Zeile, dann die Spalte.
```csharp
string[,] plane = new string[6, 6];   // 6 Zeilen, 6 Spalten
plane[2, 4] = "🐹";                    // Zeile 2, Spalte 4
Console.WriteLine(plane.GetLength(0)); // 6 – Anzahl der Zeilen
```
>Unsere Positionen sind ``(x, y)``: ``x`` ist die Spalte, ``y`` die Zeile. Im 2D-Array steht deshalb zuerst ``y``: ``_plane[position.y, position.x]``.

Durchgehen kannst du es mit zwei ``for``-Schleifen – außen die Zeilen, innen die Spalten:
```csharp
for (int y = 0; y < Size; y++)
{
    for (int x = 0; x < Size; x++)
    {
        Console.Write(_plane[y, x]);
    }
    Console.WriteLine();
}
```

#### Die Liste: viele Seedlings im Mund
Ein Array hat eine **feste** Länge. Ein Hamster frisst aber nach und nach – wie viele Seedlings er am Ende im Mund hat, wissen wir vorher nicht. Dafür gibt es die **Liste** ``List<Typ>``: Sie **wächst** mit.
```csharp
List<Seedling> mouth = new List<Seedling>();   // am Anfang leer
mouth.Add(s1);                                 // hinten anhängen
Console.WriteLine(mouth.Count);                // 1 – wie viele drin sind
foreach (Seedling seedling in mouth) { ... }   // durchgehen wie ein Array
```
>In den spitzen Klammern ``< >`` steht, **welcher** ``Typ`` in der Liste ist.

#### Das Dictionary: Seedlings über ihre Position finden
Die ``Plane`` will nach jedem Schritt wissen: **Liegt auf dieser Position ein Seedling?** Mit einem Array müsste sie alle durchgehen. Ein **Dictionary** speichert Paare aus **Schlüssel** (key) und **Wert** (value) und findet einen Wert direkt über seinen Schlüssel.
```csharp
Dictionary<(int x, int y), Seedling> seedlings = new Dictionary<(int x, int y), Seedling>();
seedlings[(2, 0)] = s1;                       // Schlüssel (2, 0) → Wert s1
bool liegtDa = seedlings.ContainsKey((2, 0)); // true
Seedling s = seedlings[(2, 0)];               // den Wert holen
seedlings.Remove((2, 0));                     // das Paar entfernen
foreach (Seedling seedling in seedlings.Values) { ... }   // alle Werte durchgehen
```
>Jeder **Schlüssel** kommt nur **einmal** vor – auf einer Position kann also nur ein Seedling liegen.

### So arbeitest du
* Die ``Felder``, ``Properties`` und die **Methodenköpfe** (Signaturen) aller ``Methoden`` sind schon fertig. Du schreibst nur dort, wo ``// TODO`` steht.
* ``Program.cs`` ist **fertig**. Es kompiliert von Anfang an. Am Anfang siehst du nur ein leeres Fenster – mit jedem Schritt mehr.
* Es gibt **keinen Zufall** und **keine Prüfung am Rand**: Der Weg ist so gewählt, dass kein Hamster das Spielfeld verlässt.

>Koordinaten: ``(0, 0)`` ist **oben links**. ``x`` ist die Spalte, ``y`` die Zeile. Im 2D-Array steht deshalb zuerst die Zeile: ``_plane[y, x]``.

### Klassendiagramm
```plantuml {align="center"}
@startuml
skinparam classAttributeIconSize 0
!theme crt-amber
skinparam backgroundColor transparent

class Seedling {
  + Position : (int x, int y) { get; private set; }
  + Representation : string { get; }
  --
  + Seedling(position : (int x, int y))
}

class Hamster {
  + Position : (int x, int y) { get; private set; }
  + Representation : string { get; }
  + Mouth : List<Seedling> { get; }
  --
  + Hamster(position : (int x, int y))
  + Move(direction : string)
  + Eat(seedling : Seedling)
}

class Plane {
  - _plane : string[,]
  - _earthRepresentation : string
  - _hamsters : Hamster[]
  - _seedlings : Dictionary<(int x, int y), Seedling>
  + Size : int { get; private set; }
  --
  + Plane(size : int, hamsters : Hamster[], seedlings : Seedling[])
  + Simulate(direction : string)
  + Print()
  - AssignRepresentations()
}

Plane --> "1:n" Hamster : "  _hamsters"
Plane --> "1:n" Seedling : "  _seedlings"
Hamster --> "0:n" Seedling : "  Mouth"
@enduml
```

---

### Schritt 1 - level: 🙂 - Konstruktoren
* ``Seedling`` und ``Hamster``: ``Position = position;``
* ``Plane``:
  - ``Size`` setzen und ``_plane = new string[size, size];`` anlegen.
  - ``_hamsters = hamsters;``
  - Geh mit ``foreach`` durch ``seedlings`` und trag jeden ins ``Dictionary`` ein. Der **Schlüssel** ist seine Position: ``_seedlings[seedling.Position] = seedling;``

**Denk nach:** ``Position`` hat ein ``private set``. Warum darf der Konstruktor sie trotzdem setzen, das Hauptprogramm aber nicht?

### Schritt 2 - level: 🙂 - Das Spielfeld zeichnen
* **``AssignRepresentations()``**
  - Zwei ``for``-Schleifen: jedes Feld von ``_plane`` wird zu ``_earthRepresentation``.
  - ``foreach`` über ``_seedlings.Values``: ``_plane[seedling.Position.y, seedling.Position.x] = seedling.Representation;``
  - Dasselbe für jeden Hamster in ``_hamsters``.
* **``Print()``**: Gib ``_plane`` Zeile für Zeile aus – ``Console.Write`` für jedes Feld, ``Console.WriteLine()`` am Ende jeder Zeile.

**Denk nach:** Warum werden die Hamster **nach** den Seedlings ins Array geschrieben?

Erwarteter Output (das erste Bild, bevor jemand geht):
```
🐹🟫🌱🐹🟫🟫
🟫🟫🟫🟫🟫🌱
🟫🌱🟫🟫🟫🟫
🟫🟫🐹🟫🟫🟫
🟫🟫🟫🟫🌱🟫
🌱🟫🟫🟫🟫🟫
```

### Schritt 3 - level: 🙂 - Bewegen
* **``Hamster.Move(direction)``**: ``(int x, int y) ziel = Position;`` – dann ``"oben"`` → ``ziel.y--``, ``"unten"`` → ``ziel.y++``, ``"links"`` → ``ziel.x--``, ``"rechts"`` → ``ziel.x++``. Am Ende ``Position = ziel;``
  >``Position.x++`` geht bei einer ``Property`` nicht – darum der Umweg über ``ziel``.
* **``Plane.Simulate(direction)``**: ``foreach`` über ``_hamsters`` und bei jedem ``Move(direction)`` aufrufen.

Jetzt laufen alle drei Hamster gleichzeitig über das Spielfeld – aber sie laufen noch **über** die Seedlings drüber.

### Schritt 4 - level: 🤔 - Fressen
* **``Hamster.Eat(seedling)``**: ``Mouth.Add(seedling);``
* **``Plane.Simulate(direction)``**: Nach ``Move`` prüft die ``Plane``, ob auf der neuen Position des Hamsters ein Seedling liegt:
  - **Guard:** ``if (!_seedlings.ContainsKey(hamster.Position))`` → ``continue;``
  - Sonst: ``hamster.Eat(_seedlings[hamster.Position]);`` und den Seedling mit ``_seedlings.Remove(hamster.Position);`` vom Spielfeld nehmen.
* **``Print()``**: Gib unter dem Spielfeld für jeden Hamster eine Zeile aus. Häng dafür alle ``Representation``s aus ``hamster.Mouth`` an einen ``string`` an:
  ```
  🐹 33826822 auf (1, 2) – im Mund: 🌱🌱
  ```
  >``GetHashCode()`` kennst du aus Variante 1 und 2: gleiche Zahl = dasselbe Objekt.

**Denk nach:** Nach ``Remove`` ist der Seedling nicht mehr im ``Dictionary``. Warum gibt es ihn trotzdem noch?

Erwarteter Output am Ende (die Hash-IDs sind bei dir andere Zahlen):
```
alle gehen nach oben
🟫🟫🟫🟫🟫🟫
🟫🐹🟫🟫🐹🟫
🟫🟫🟫🟫🟫🟫
🟫🟫🟫🟫🟫🟫
🟫🟫🟫🐹🟫🟫
🌱🟫🟫🟫🟫🟫
🐹 33826822 auf (1, 1) – im Mund: 🌱🌱
🐹 12479570 auf (3, 4) – im Mund: 🌱
🐹 28016690 auf (4, 1) – im Mund: 🌱
```

### Zusatzaufgaben ⭐
* ⭐ Gib unter den Hamstern aus, wie viele Seedlings noch auf dem Spielfeld liegen (``_seedlings.Count``).
* ⭐⭐ Ein Hamster soll nicht über den Rand gehen. Wer sollte das prüfen – der Hamster oder die ``Plane``? Wer kennt die ``Size``? (Wie es „richtig“ geht, siehst du in Variante 4.)
