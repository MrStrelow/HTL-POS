Welche ``Konzepte`` der Programmiersprache üben wir hier?
* **Data Hiding**: ``Felder`` mit ``private`` verstecken
* ``Properties`` in drei Varianten: ``{ get; set; }``, ``{ get; private set; }`` und ``get`` + ``set`` mit ``field``, ``value`` und ``Guard-Clause``
* Den Compiler als Helfer verwenden: Er zeigt jede Stelle, die auf ein ``private`` ``Feld`` zugreift.

Welche ``Denkweisen`` üben wir hier?
* **Wer** darf den ``Zustand`` eines Objekts ändern? Nur das Objekt selbst – von außen nur über ``Properties`` und ``Methoden``, die aufpassen.
* Eine ``Property`` ist ``Zustand`` **und** ``Verhalten`` gleichzeitig: von außen wie ein ``Feld``, drinnen ``Methoden``.

Aufwand: ca. 1 Stunde. Eine Lösung findest du im Ordner [Loesung](Loesung/) – schau sie dir nur an, wenn du gar nicht weiterkommst. Grundlage sind die Folien [Properties und Data Hiding](../Skripten/L04.3_Properties_DataHiding.html).

>🐹 **Die Hamster-Reihe:** Das ist **Hamster v2**. Das Programm macht **genau dasselbe** wie [Hamster v1](../Aufgabe01-Hamster-v1/Angabe.md) – aber jetzt kann niemand mehr von außen einen Hamster oder Seedling kaputt machen.

## Hamster v2
In Hamster v1 waren alle ``Felder`` ``public``. Das Hauptprogramm konnte zum Beispiel schreiben:
```csharp
s1._position = (20, 20);              // außerhalb des 10 × 10 Spielfelds
hamster._carriedSeedling = s5;        // der Hamster trägt plötzlich etwas anderes herum
```
Jetzt **verstecken** wir alle ``Felder`` mit ``private``. Von außen geht es nur noch über ``Properties`` und ``Methoden``. Die Ausgabe bleibt gleich wie in Hamster v1.

| ``Klasse`` | ``Felder`` (``Zustand``, ``private``) | ``Properties`` (``Zustand`` + ``Verhalten``) | ``Methoden`` (``Verhalten``) |
|---|---|---|---|
| ``Seedling`` 🌱 | ``_planeSize`` | ``Representation`` (Variante 3), ``Position`` (Variante 1) | – |
| ``Hamster`` 🐹 | – | ``Representation``, ``Position``, ``CarriedSeedling`` (alle Variante 3), ``Plane`` (Variante 2) | ``Move()`` |
| ``Plane`` | – | ``Hamsters``, ``Seedlings``, ``Size`` (alle Variante 3) | ``Simulate()``, ``Print()`` |

>Die Varianten-Nummern sind die aus den Folien [Properties und Data Hiding](../Skripten/L04.3_Properties_DataHiding.html):
>* **Variante 1:** ``get`` und ``set`` ausprogrammiert, mit ``field`` und ``value``
>* **Variante 2:** ``{ get; set; }`` – alle dürfen lesen und ändern
>* **Variante 3:** ``{ get; private set; }`` – alle dürfen lesen, ändern nur die Klasse selbst

### So arbeitest du
* Im Projekt liegt die **Lösung von Hamster v1**: ``Seedling.cs``, ``Hamster.cs``, ``Plane.cs`` und ``Program.cs``. Diese Dateien baust du Schritt für Schritt um. Du kannst auch mit deiner **eigenen** Lösung von Hamster v1 weiterarbeiten.
* Mach ein ``Feld`` ``private`` und **starte den Compiler**. Er zeigt dir jede Stelle, die von außen auf dieses ``Feld`` zugreift (Fehler ``CS0122``). Genau diese Stellen baust du auf die neue ``Property`` um.

* Jede ``Klasse`` bekommt zwei neue Kommentare in ihr Gerüst: ``// Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)`` (nach den ``Feldern``) und ``// Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden`` (ganz am Ende). Leere Abschnitte bekommen ``// (keine)``.

### Klassendiagramm
>``-`` heißt ``private``, ``+`` heißt ``public``.

```plantuml {align="center"}
@startuml
skinparam classAttributeIconSize 0
!theme crt-amber
skinparam backgroundColor transparent

class Seedling {
  - _planeSize : int
  + Representation : string { get; private set; }
  + Position : (int x, int y) { get; set; }
  --
  + Seedling(position : (int x, int y), planeSize : int = 10)
}

class Hamster {
  + Representation : string { get; private set; }
  + Position : (int x, int y) { get; private set; }
  + Plane : Plane { get; set; }
  + CarriedSeedling : Seedling { get; private set; }
  --
  + Hamster(position : (int x, int y), carriedSeedling : Seedling)
  + Move()
}

class Plane {
  + Hamsters : Hamster[] { get; private set; }
  + Seedlings : Seedling[] { get; private set; }
  + Size : int { get; private set; }
  --
  + Plane(hamsters : Hamster[], seedlings : Seedling[], size : int = 10)
  + Simulate()
  + Print()
}

Plane --> "1:n" Hamster : "  Hamsters"
Plane --> "1:n" Seedling : "  Seedlings"
Hamster --> "1" Seedling : "  CarriedSeedling"
Hamster --> "1" Plane : "  Plane"
@enduml
```

---

### Schritt 1 - level: 🙂 - ``Seedling``
* ``_representation`` wird zur ``Property`` ``public string Representation { get; private set; }`` (Variante 3). Den Wert ``"🌱"`` setzt der ``Konstruktor``.
* ``_position`` wird zur ``Property`` ``Position`` (siehe unten). Dazu kommt ein ``private`` ``Feld`` ``_planeSize``. Der ``Konstruktor`` bekommt es als Default-Parameter ``int planeSize = 10`` und setzt es **zuerst** – das ``set`` von ``Position`` braucht die Größe schon.
* Die ``Property`` ``Position`` hat ein ausprogrammiertes ``get`` und ``set`` mit ``field`` und ``value`` (Variante 1). Ein eigenes ``Feld`` ``_position`` brauchst du nicht – ``field`` speichert den Wert.
  - ``get`` gibt ``field`` zurück.
  - ``set`` prüft mit einer **Guard-Clause**: Liegt ``value`` außerhalb des Spielfelds (kleiner als ``0`` oder größer gleich ``_planeSize``)? → ``return``. Sonst ``field = value;``
* Der ``Konstruktor`` setzt ``Position = position;`` über die ``Property`` – so prüft das ``set`` auch die Startposition.

### Schritt 2 - level: 🤔 - ``Hamster``
* ``_representation`` wird zu ``public string Representation { get; private set; }`` (Variante 3). Der ``Konstruktor`` setzt ``Representation = "🐹";``.
* ``_position`` wird zu ``public (int x, int y) Position { get; private set; }`` (Variante 3). Lesen dürfen alle, ändern nur der Hamster selbst.
* ``_plane`` wird zur ``Property`` ``public Plane Plane { get; set; }`` (Variante 2). Das Hauptprogramm setzt sie nach dem Erstellen der ``Plane``.
* ``_carriedSeedling`` wird zu ``public Seedling CarriedSeedling { get; private set; }`` (Variante 3). Alle dürfen sehen, was der Hamster trägt. Tauschen darf nur er selbst.
* **``Move()``**: Eine ``Property`` kann man nicht teilweise ändern – ``Position.y--`` geht nicht. Hol dir ``y`` in eine Variable, rechne damit und setz am Ende die ganze Position neu. Die Größe des Spielfelds holst du über ``Plane.Size``:
  ```csharp
  int y = Position.y;
  ...
  Position = (Position.x, y);
  ```
  Der Seedling, den der Hamster herumträgt, bekommt seine Position jetzt über die ``Property``: ``CarriedSeedling.Position = Position;``
* Beim **Tauschen** am Ende von ``Move()`` liest der Hamster die Seedlings über ``Plane.Seedlings`` und vergleicht mit ``Position``. ``CarriedSeedling = seedling;`` darf er schreiben – das ``private set`` gilt ja in seiner eigenen Klasse.

### Schritt 3 - level: 🙂 - ``Plane``
* ``_hamsters`` wird zur ``Property`` ``public Hamster[] Hamsters { get; private set; }`` (Variante 3). Sie wird im Konstruktor gesetzt.
* ``_seedlings`` wird zur ``Property`` ``public Seedling[] Seedlings { get; private set; }`` (Variante 3). Der Hamster braucht sie zum Tauschen.
* ``_planeSize`` wird zur ``Property`` ``public int Size { get; private set; }`` (Variante 3): Jeder darf die Größe lesen, ändern nur die ``Plane`` selbst. Der ``Konstruktor`` bekommt den Default-Parameter ``int size = 10`` und setzt ``Size = size;``.
* **``Print()``**: Verwende überall die ``Properties``: ``hamster.Representation``, ``hamster.Position``, ``hamster.CarriedSeedling``.

### Schritt 4 - level: 🙂 - Das Hauptprogramm
* Ersetze überall ``._position`` durch ``.Position``, ``plane._hamsters`` durch ``plane.Hamsters`` und ``hamster._plane`` durch ``hamster.Plane``.
* Füg nach den acht Seedlings diese Zeilen ein – sie zeigen, dass das ``set`` aufpasst:
  ```csharp
  s8.Position = (20, 20);
  Console.WriteLine($"s8 liegt auf {s8.Position}");
  Console.WriteLine();
  ```

**Denk nach:** Schreib probeweise ``hamsters[0].Position = (0, 0);`` ins Hauptprogramm. Was sagt der Compiler – und warum?

Erwarteter Output (die Hash-IDs sind bei dir andere Zahlen):
```
s8 liegt auf (9, 9)

s2 hat die Hash-ID 37095509
hamsters hat die Hash-ID 12479570
plane.Hamsters hat die Hash-ID 12479570

🐹 28016690 auf (1, 4) trägt 🌱 28672654 herum
🐹 37200188 auf (4, 1) trägt 🌱 13840400 herum
🐹 45707473 auf (7, 7) trägt 🌱 57326237 herum

🐹 37200188 trägt jetzt 🌱 7043582 herum
🐹 28016690 auf (1, 3) trägt 🌱 28672654 herum
🐹 37200188 auf (4, 0) trägt 🌱 7043582 herum
🐹 45707473 auf (7, 6) trägt 🌱 57326237 herum

🐹 28016690 trägt jetzt 🌱 37095509 herum
🐹 28016690 auf (1, 2) trägt 🌱 37095509 herum
🐹 37200188 auf (4, 9) trägt 🌱 7043582 herum
🐹 45707473 auf (7, 5) trägt 🌱 57326237 herum

🐹 28016690 auf (1, 1) trägt 🌱 37095509 herum
🐹 37200188 auf (4, 8) trägt 🌱 7043582 herum
🐹 45707473 auf (7, 4) trägt 🌱 57326237 herum
...
```
