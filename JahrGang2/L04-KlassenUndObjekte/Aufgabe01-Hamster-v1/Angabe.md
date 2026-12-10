Welche ``Konzepte`` der Programmiersprache üben wir hier?
* Eigene ``Klassen`` in **eigenen Dateien** anlegen
* ``Felder``, ``Konstruktoren`` und ``Methoden`` nach einer Vorgabe (Klassendiagramm) **deklarieren**
* ``Objekte`` im Hauptprogramm erzeugen und verbinden
* ``Konstruktoren`` und ``Methoden`` **definieren** (den Inhalt schreiben)
* Die **hat-Beziehung**: Ein ``Objekt`` kennt ein anderes ``Objekt`` über ein ``Feld``
* Ein **Array von** ``Objekten``: ``Hamster[]``, ``Seedling[]``

Welche ``Denkweisen`` üben wir hier?
* Was ist ``Zustand`` (``Felder``), was ist ``Verhalten`` (``Methoden``)?
* Objekte **verbinden**: Wer kennt wen? Die Logik in den ``Methoden`` bleibt ganz klein.

Aufwand: ca. 1–2 Stunden. Eine Lösung findest du im Ordner [Loesung](Loesung/) – schau sie dir nur an, wenn du gar nicht weiterkommst. Grundlage sind die Folien [Klassen und Objekte](../Skripten/L04.1_KlassenUndObjekte.html), [Klassendiagramm und Objektdiagramm](../Skripten/L04.2_Klassendiagramm_Objektdiagramm.html) und das LiveCoding [L04HamsterObjekteUndKlassen](../../LiveCoding/L04HamsterObjekteUndKlassen/Hamster.cs).

>🎬 **Animation:** Die Animation zeigt, welche ``Objekte`` entstehen und wer wen kennt: [Animated-Slides-Hamster-v1.html](Animated-Slides-Hamster-v1.html) (im Browser öffnen).

>🐹 **Die Hamster-Reihe:** Das ist **Variante 1**: Wir bauen nur das **Gerüst** – die drei ``Klassen`` und wie ihre ``Objekte`` zusammenhängen. In [Variante 2](../Aufgabe02-Hamster-v2/Angabe.md) schützen wir den ``Zustand`` mit ``Properties``, in [Variante 3](../Aufgabe06-Hamster-v3/Angabe.md) laufen die Hamster über ein gezeichnetes Spielfeld, in [Variante 4](../Aufgabe07-Hamster-v4/Angabe.md) zufällig.

## Hamster v1
Drei Hamster 🐹 laufen auf einem 10 × 10 Spielfeld nach **Norden**. Oben angekommen, kommen sie unten wieder herein. Auf dem Spielfeld liegen acht Seedlings 🌱. Jeder Hamster trägt **einen** Seedling herum. Läuft er auf einen anderen, **tauscht** er: Ab jetzt trägt er den neuen herum, den alten lässt er hinter sich liegen.

>Vor jedes ``Feld`` kommt ein ``_``, wir verwenden kein ``this`` – siehe Folie *Namenskonvention* in [Klassen und Objekte](../Skripten/L04.1_KlassenUndObjekte.html).

### Klassendiagramm
```plantuml {align="center"}
@startuml
skinparam classAttributeIconSize 0
!theme crt-amber
skinparam backgroundColor transparent

class Seedling {
  + _representation : string
  + _position : (int x, int y)
  --
  + Seedling(position : (int x, int y))
}

class Hamster {
  + _representation : string
  + _position : (int x, int y)
  + _carriedSeedling : Seedling
  + _plane : Plane
  --
  + Hamster(position : (int x, int y), carriedSeedling : Seedling)
  + Move()
}

class Plane {
  + _hamsters : Hamster[]
  + _seedlings : Seedling[]
  + _planeSize : int
  --
  + Plane(hamsters : Hamster[], seedlings : Seedling[], planeSize : int = 10)
  + Simulate()
  + Print()
}

Plane --> "1:n" Hamster : "  _hamsters"
Plane --> "1:n" Seedling : "  _seedlings"
Hamster --> "1" Seedling : "  _carriedSeedling"
Hamster --> "1" Plane : "  _plane"
@enduml
```

---

## Teil 1 – Klassen deklarieren

### Schritt 1 - level: 🙂 - Felder und Methoden deklarieren
Lege ``Seedling.cs``, ``Hamster.cs`` und ``Plane.cs`` an. Jede ``Klasse`` bekommt diese Kommentare:
```csharp
class Hamster
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern

    // hat-Beziehung -> umgesetzt mit Feldern, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor

    // Verhalten -> umgesetzt mit Methoden
}
```
Felder, deren Typ eine **eigene** ``Klasse`` ist (``Seedling``, ``Plane``, ``Hamster[]`` …), setzen eine **hat-Beziehung** um und kommen unter ``// hat-Beziehung`` – das sind die **Linien** im Klassendiagramm. Hat eine ``Klasse`` keine, schreib ``// (keine)`` darunter.

Schreib alle ``Felder`` und die **Methodenköpfe** aus dem Klassendiagramm. Die **Methodenkörper** ``{ }`` bleiben leer. Die ``Konstruktoren`` kommen erst in Schritt 3. Hat eine ``Klasse`` keine ``Methoden`` (wie der Seedling), schreib ``// (keine)`` darunter.

>Der **Methodenkopf** heißt auch **Signatur**: ``public void Move()``. Er ist die reine **Deklaration** – er sagt nur, dass es die ``Methode`` gibt. Erst der **Methodenkörper** ``{ … }`` **definiert**, was sie tut.

### Schritt 2 - level: 🙂 - Objekte mit dem Default-Konstruktor anlegen
Solange eine ``Klasse`` keinen eigenen ``Konstruktor`` hat, gibt es den **Default-Konstruktor** ohne Parameter. Schreib damit in ``Program.cs``:
1. Acht Seedlings ``s1`` bis ``s8``: ``Seedling s1 = new Seedling();``
2. Ein Array ``seedlings`` mit allen acht.
3. Ein Array ``hamsters`` mit drei Hamstern: ``new Hamster()``
4. Eine ``Plane``: ``Plane plane = new Plane();``
5. Eine Endlosschleife: ``while (true)`` mit ``plane.Simulate();`` und ``Thread.Sleep(1000);``

Das Programm kompiliert. Beim Starten passiert noch nichts.

---

## Teil 2 – Konstruktoren und Methoden definieren

### Schritt 3 - level: 🙂 - Konstruktoren und Hash-IDs
**Konstruktoren:** Schreib die drei ``Konstruktoren`` aus dem Klassendiagramm. Jeder speichert seine Parameter in die ``Felder``. Auch feste Startwerte setzt **nur** der ``Konstruktor`` – nie direkt bei der Deklaration: ``_representation = "🌱";`` bzw. ``"🐹"``. ``planeSize`` ist ein **Default-Parameter**: Im Hauptprogramm lässt du ihn weg, dann ist er ``10``. Jetzt gibt es keinen Default-Konstruktor mehr – ändere das Hauptprogramm:
* Seedlings mit Position: ``s1`` (1, 5), ``s2`` (1, 2), ``s3`` (4, 2), ``s4`` (4, 7), ``s5`` (4, 0), ``s6`` (7, 8), ``s7`` (7, 3), ``s8`` (9, 9).
  ```csharp
  Seedling s1 = new Seedling((1, 5));
  ```
* Jeder Hamster startet auf einem Seedling und trägt ihn schon herum: ``new Hamster((1, 5), s1)``, ``(4, 2)`` mit ``s3``, ``(7, 8)`` mit ``s6``.
* Die ``Plane`` bekommt beide Arrays: ``new Plane(hamsters, seedlings)``.
* Danach bekommt jeder Hamster sein Spielfeld:
  ```csharp
  foreach (Hamster hamster in hamsters)
  {
      hamster._plane = plane;
  }
  ```

**Hash-IDs:** Jedes ``Objekt`` hat automatisch die ``Methode`` ``GetHashCode()``. Sie gibt eine Zahl zurück, die für **dieses** ``Objekt`` eindeutig ist. So gibst du sie aus:
```csharp
Console.WriteLine($"s2 hat die Hash-ID {s2.GetHashCode()}");
```
Gib vor der Schleife die Hash-ID von ``s2``, vom Array ``hamsters`` und vom Array ``plane._hamsters`` aus:
```csharp
Console.WriteLine($"s2 hat die Hash-ID {s2.GetHashCode()}");
Console.WriteLine($"hamsters hat die Hash-ID {hamsters.GetHashCode()}");
Console.WriteLine($"plane._hamsters hat die Hash-ID {plane._hamsters.GetHashCode()}");
Console.WriteLine();
```
```
s2 hat die Hash-ID 33826822
hamsters hat die Hash-ID 12479570
plane._hamsters hat die Hash-ID 12479570
```
**Frage:** Warum haben ``hamsters`` und ``plane._hamsters`` dieselbe Hash-ID? Gibt es zwei Arrays oder nur eines?

### Schritt 4 - level: 🙂 - ``Move()``: ein Schritt nach Norden
Norden heißt: ``y`` wird **kleiner**. Die oberste Zeile ist ``y = 0``, die unterste ``y = 9``.
1. Der Seedling, den der Hamster herumträgt, kommt auf das Feld, auf dem der Hamster **gerade** steht: ``_carriedSeedling._position = _position;``
2. Steht der Hamster ganz oben (``_position.y == 0``), setz ``_position.y = _plane._planeSize;`` – also auf ``10``, eine Zeile **unter** dem Spielfeld.
3. Jetzt der Schritt: ``_position.y--;``

>Warum in Punkt 2 ``_planeSize`` und nicht ``_planeSize - 1``? Weil Punkt 3 danach **immer** noch eins abzieht. Ganz oben: ``0`` → ``10`` → ``9``, der Hamster ist unten. Sonst z. B.: ``5`` → ``4``.

### Schritt 5 - level: 🤔 - Tauschen, ``Simulate()`` und ``Print()``
* **Tauschen am Ende von ``Move()``:** Der Hamster kennt sein Spielfeld (``_plane``) und damit alle Seedlings (``_plane._seedlings``). Geh mit ``foreach`` durch die Seedlings. Hat einer dieselbe ``_position`` wie der Hamster, trägt er ab jetzt diesen herum (``_carriedSeedling = seedling;``). Gib dabei aus:
  ```
  🐹 37200188 trägt jetzt 🌱 7043582 herum
  ```
  >Der alte Seedling bleibt liegen: Er hat in Punkt 1 schon die Position bekommen, von der der Hamster gerade kommt.
* **``Simulate()``**: Ruf mit ``foreach`` bei jedem Hamster ``Move()`` auf. Am Ende ``Print()``.
* **``Print()``**: Pro Hamster eine Zeile mit Darstellung, Hash-ID, Position und dem Seedling, den er herumträgt (``hamster._carriedSeedling``). Am Ende eine Leerzeile.
  ```
  🐹 28016690 auf (1, 4) trägt 🌱 28672654 herum
  ```

Erwarteter Output (die Hash-IDs sind bei dir andere Zahlen). Jeder Block ist **ein** Aufruf von ``Simulate()``:
```
s2 hat die Hash-ID 33826822
hamsters hat die Hash-ID 12479570
plane._hamsters hat die Hash-ID 12479570

🐹 28016690 auf (1, 4) trägt 🌱 28672654 herum
🐹 37200188 auf (4, 1) trägt 🌱 13840400 herum
🐹 45707473 auf (7, 7) trägt 🌱 57326237 herum

🐹 37200188 trägt jetzt 🌱 7043582 herum
🐹 28016690 auf (1, 3) trägt 🌱 28672654 herum
🐹 37200188 auf (4, 0) trägt 🌱 7043582 herum
🐹 45707473 auf (7, 6) trägt 🌱 57326237 herum

🐹 28016690 trägt jetzt 🌱 33826822 herum
🐹 28016690 auf (1, 2) trägt 🌱 33826822 herum
🐹 37200188 auf (4, 9) trägt 🌱 7043582 herum
🐹 45707473 auf (7, 5) trägt 🌱 57326237 herum

🐹 28016690 auf (1, 1) trägt 🌱 33826822 herum
🐹 37200188 auf (4, 8) trägt 🌱 7043582 herum
🐹 45707473 auf (7, 4) trägt 🌱 57326237 herum
...
```
