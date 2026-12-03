Welche ``Konzepte`` der Programmiersprache üben wir hier?
* **Data Hiding**: ``Felder`` mit ``private`` verstecken
* ``Properties`` in vier Varianten: ``{ get; }``, ``{ get; private set; }``, ein ``get`` mit eigenem ``Feld`` und ``get`` + ``set`` mit ``Guard-Clause``
* Eine ``Methode`` statt Zugriff von außen: ``hamster.Take(seedling)``
* Den Compiler als Helfer verwenden: Er zeigt jede Stelle, die auf ein ``private`` ``Feld`` zugreift.

Welche ``Denkweisen`` üben wir hier?
* **Wer** darf den ``Zustand`` eines Objekts ändern? Nur das Objekt selbst – von außen nur über ``Properties`` und ``Methoden``, die aufpassen.
* Eine ``Property`` ist ``Zustand`` **und** ``Verhalten`` gleichzeitig: von außen wie ein ``Feld``, drinnen ``Methoden``.

Aufwand: ca. 1 Stunde. Eine Lösung findest du im Ordner [Loesung](Loesung/) – schau sie dir nur an, wenn du gar nicht weiterkommst. Grundlage sind die Folien [Properties und Data Hiding](../Skripten/L04.3_Properties_DataHiding.html).

>🐹 **Die Hamster-Reihe:** Das ist **Variante 2**. Das Programm macht **genau dasselbe** wie [Variante 1](../Aufgabe01-Hamster-v1/Angabe.md) – aber jetzt kann niemand mehr von außen einen Hamster oder Seedling kaputt machen. In [Variante 3](../Aufgabe06-Hamster-v3/Angabe.md) laufen die Hamster über ein gezeichnetes Spielfeld, in [Variante 4](../Aufgabe07-Hamster-v4/Angabe.md) zufällig.

## Hamster v2
In Variante 1 waren alle ``Felder`` ``public``. Das Hauptprogramm konnte zum Beispiel schreiben:
```csharp
s1._position = (20, 20);     // außerhalb des 10 × 10 Spielfelds
hamster._mouth = s5;         // der Hamster trägt plötzlich etwas anderes herum
```
Jetzt **verstecken** wir alle ``Felder`` mit ``private``. Von außen geht es nur noch über ``Properties`` und ``Methoden``. Die Ausgabe bleibt gleich wie in Variante 1.

| ``Klasse`` | ``Felder`` (``Zustand``, ``private``) | ``Properties`` (``Zustand`` + ``Verhalten``) | ``Methoden`` (``Verhalten``) |
|---|---|---|---|
| ``Seedling`` 🌱 | ``_position``, ``_planeSize`` | ``Representation`` (Variante 5), ``Position`` (Variante 2) | – |
| ``Hamster`` 🐹 | ``_mouth`` | ``Representation`` (Variante 5), ``Position`` (Variante 4), ``Plane`` (Variante 3), ``Mouth`` (Variante 6) | ``Move()``, ``Take(seedling)`` |
| ``Plane`` | ``_seedlings`` | ``Hamsters`` (Variante 5), ``Size`` (Variante 5) | ``Simulate()``, ``Print()`` |

>Die Varianten-Nummern sind die aus den Folien [Properties und Data Hiding](../Skripten/L04.3_Properties_DataHiding.html).

### So arbeitest du
* Im Projekt liegt die **Lösung von Variante 1**: ``Seedling.cs``, ``Hamster.cs``, ``Plane.cs`` und ``Program.cs``. Diese Dateien baust du Schritt für Schritt um. Du kannst auch mit deiner **eigenen** Variante 1 weiterarbeiten.
* Mach ein ``Feld`` ``private`` und **starte den Compiler**. Er zeigt dir jede Stelle, die von außen auf dieses ``Feld`` zugreift (Fehler ``CS0122``). Genau diese Stellen baust du auf die neue ``Property`` um.

### Klassendiagramm
>``-`` heißt ``private``, ``+`` heißt ``public``.

```plantuml {align="center"}
@startuml
!theme crt-amber
skinparam backgroundColor transparent

class Seedling {
  - _position : (int x, int y)
  - _planeSize : int = 10
  + Representation : string { get; } = "🌱"
  + Position : (int x, int y) { get; set; }
}

class Hamster {
  - _mouth : Seedling
  + Representation : string { get; } = "🐹"
  + Position : (int x, int y) { get; private set; }
  + Plane : Plane { get; set; }
  + Mouth : Seedling { get; }
  --
  + Hamster(position : (int x, int y), mouth : Seedling)
  + Move()
  + Take(seedling : Seedling)
}

class Plane {
  - _seedlings : Seedling[]
  + Hamsters : Hamster[] { get; }
  + Size : int { get; } = 10
  --
  + Plane(hamsters : Hamster[], seedlings : Seedling[])
  + Simulate()
  + Print()
}
@enduml
```

---

### Schritt 1 - level: 🙂 - ``Seedling``
* ``_representation`` wird zur ``Property`` ``Representation`` **ohne** ``set`` (Variante 5): ``public string Representation { get; } = "🌱";``
* ``_position`` wird ``private``. Dazu kommt ein ``private`` ``Feld`` ``_planeSize = 10``.
* Neu: die ``Property`` ``Position`` mit ausprogrammiertem ``get`` und ``set`` (Variante 2).
  - ``get`` gibt ``_position`` zurück.
  - ``set`` prüft mit einer **Guard-Clause**: Liegt ``value`` außerhalb des Spielfelds (kleiner als ``0`` oder größer gleich ``_planeSize``)? → ``return``. Sonst ``_position = value;``

Im Hauptprogramm wird aus ``s1._position = (1, 5);`` jetzt ``s1.Position = (1, 5);``.

### Schritt 2 - level: 🤔 - ``Hamster``
* ``_representation`` wird zu ``public string Representation { get; } = "🐹";`` (Variante 5). Im Konstruktor fällt die Zuweisung weg.
* ``_position`` wird zu ``public (int x, int y) Position { get; private set; }`` (Variante 4). Lesen dürfen alle, ändern nur der Hamster selbst.
* ``_mouth`` wird ``private``.
* ``_plane`` wird zur ``Property`` ``public Plane Plane { get; set; }`` (Variante 3). Das Hauptprogramm setzt sie nach dem Erstellen der ``Plane``.
* Neu: die ``Property`` ``Mouth`` mit **nur** einem ``get``, das ``_mouth`` zurückgibt (Variante 6).
* **``Move()``**: Eine ``Property`` kann man nicht teilweise ändern – ``Position.y--`` geht nicht. Hol dir ``y`` in eine Variable, rechne damit und setz am Ende die ganze Position neu. Die Größe des Spielfelds holst du über ``Plane.Size``:
  ```csharp
  int y = Position.y;
  ...
  Position = (Position.x, y);
  ```
  Der Seedling, den der Hamster herumträgt, bekommt seine Position jetzt über die ``Property``: ``_mouth.Position = Position;``
* Neu: die ``Methode`` **``Take(Seedling seedling)``**. Sie setzt ``_mouth = seedling;`` und gibt aus:
  ```
  🐹 37200188 trägt jetzt 🌱 7043582 herum
  ```

**Denk nach:** Bisher hat die ``Plane`` selbst ``hamster._mouth = seedling;`` geschrieben. Warum geht das jetzt nicht mehr – und warum ist es besser, wenn der Hamster das in ``Take`` selbst macht?

### Schritt 3 - level: 🙂 - ``Plane``
* ``_hamsters`` wird zur ``Property`` ``public Hamster[] Hamsters { get; }`` (Variante 5). Sie wird im Konstruktor gesetzt.
* ``_seedlings`` wird ``private``.
* ``_planeSize`` wird zur ``Property`` ``public int Size { get; } = 10;`` (Variante 5): Jeder darf die Größe lesen, niemand ändern.
* **``Simulate()``**: Statt ``hamster._mouth = seedling;`` rufst du ``hamster.Take(seedling);`` auf. Die Ausgabe „trägt jetzt … herum“ macht jetzt ``Take``.
* **``Print()``**: Verwende überall die ``Properties``: ``hamster.Representation``, ``hamster.Position``, ``hamster.Mouth``.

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
