# HTL-POS (Programmieren und Software Engineering, C#)

Gemeinsame Regeln für alle Fächer: `../CLAUDE.md`.

## Aufbau
* `JahrGang2/`, `JahrGang3/` … → je Lektion `L0x…/` mit `Skripten/` (HTML-Animationen, `L0x-WirMerkenUns.md`), Aufgaben (`AufgabeNN-Name/` mit `Angabe.md`, `Loesung/`, `Vorlage/`), `ZettelUebungen/`, `SMUe/`.
* **Solution Folders** in jeder Lektions-`.slnx` (neue Projekte gleich richtig einsortieren):
  * `/Material/` → `Skripten`, `ZettelUebungen`, `SMUe`
  * `/Aufgaben/` → Aufgaben mit nur einem Projekt
  * `/Aufgaben/AufgabeNN-Name/` → Aufgaben mit mehreren Projekten (`Loesung`, `Vorlage`, Tests)
  * `/LiveCoding/` → LiveCoding-Projekte im Lektionsordner
  * `JahrGang<n>/LiveCoding/LiveCoding.slnx`: ein Ordner je Lektion (`/L01/`, `/L02/`, `/L03/` …)
  * Test-Vorlagen und Solutions mit einem einzigen Projekt bleiben ohne Projektordner.
* **Alle `.md`-Dateien müssen in Visual Studio sichtbar sein.** Liegt eine Datei nicht in einem Projektordner (z. B. `AufgabeNN/Angabe.md`, eine lose `Program.cs`), kommt sie als `<File Path="…" />` in den passenden Solution Folder: Aufgabe → `/Aufgaben/AufgabeNN-Name/`, Zettelübungen ohne Projekt → `/Material/ZettelUebungen/`, Angabe einer Test-Vorlage → `/Angabe/`.
* **Keine Zusatzaufgaben** (⭐-Abschnitte) in Angaben.
* Jede Klasse in einer eigenen Datei; `Program.cs` ist vorgegeben. Klassendiagramme in PlantUML, immer mit `skinparam classAttributeIconSize 0` direkt nach `@startuml` – sonst zeigt PlantUML statt `+`/`-` farbige Symbole.
* **Vorlagen werden in einer Lektion weniger:**
  * Die erste Aufgabe bekommt eine schlanke Vorlage: nur Datenklassen (Properties, Konstruktor, `ToString`) und `Program.cs`. Listen, Dictionaries, Interfaces, Vergleicher und DI schreiben die Schüler:innen selbst.
  * Ab der zweiten Aufgabe gibt es **keine** Vorlage mehr, nur `Program.cs`.
  * Die Angabe nennt dann alle Namen und Typen (Klassendiagramm) und alle Formate, die die Ausgabe braucht.
  * In der vorgegebenen `Program.cs` steht jeder Teil in einem Block `/* … */`, damit das Programm schon kompiliert, bevor es die Klassen gibt.
* „Wir merken uns“ verlinkt Fachbegriffe ins Glossar `05_Glossar.md` – nur auf Anker, die es dort gibt.

## Regeln für Unterrichtscode
Gilt für Musterlösungen, Vorlagen, Angaben, Skripten und Animationstexte. Bestehenden Code beim Überarbeiten ebenfalls umstellen.

* **Kein Post-Inkrement als Index:** nie `array[anzahl++] = wert;`, sondern zwei Zeilen: `array[anzahl] = wert;` und `anzahl++;`.
* **`foreach`, wenn kein Index gebraucht wird.** Eine Zeilennummer für Meldungen ist kein Grund für `for` – dann `int zeilenNummer = 0;` vor der Schleife und `zeilenNummer++;` als erste Anweisung. `for` nur, wenn der Index echt nötig ist (Element zurückschreiben, zwei Arrays parallel, bei 1 starten, x/y im Gitter).
* **Default-Parameter statt magischer Zahlen:** feste Werte in einer Funktion (Breite, Länge, Schrittweite …) werden Default-Parameter am Ende der Parameterliste. Im Hauptprogramm den Default weglassen; in Tests je ein Aufruf mit und ohne Wert.
* Geschweifte Klammern auch bei einzeiligen `if`/Schleifen; `if (x == null) { return 1; }`.
* **Kommentar-Gerüst jeder Klasse:** links das **Konzept** (Zustand, hat-Beziehung, Startzustand, Verhalten), rechts **womit es umgesetzt wird** (Feld, Eigenschaft, Konstruktor, Methode). Gilt für Jahrgang 2 ab L04 (in Lösung, Vorlage, Angabe und Animation gleich). Abschnitte immer in dieser Reihenfolge, leere Abschnitte mit `// (keine)`. `Eigenschaften` und `private Methoden` kommen dazu, sobald sie im Unterricht gemacht wurden (ab L04.3 / Hamster v2):
  ```csharp
  // #################### Zustand ####################
  // Zustand -> umgesetzt mit Feldern
  // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
  // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)

  // #################### Verhalten ####################
  // Startzustand -> umgesetzt mit dem Konstruktor
  // Verhalten -> umgesetzt mit Methoden
  // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
  ```
* **Startwerte nur im Konstruktor:** Felder und Eigenschaften bekommen ihren Wert **nie** direkt bei der Deklaration (`= "🐹"`, `= 10`, `= new List<…>()`), sondern im Konstruktor. Feste Zahlen wie eine Spielfeldgröße werden Default-Parameter des Konstruktors. Ausnahme: `static`.
* **Kein `=>`** (Expression-bodied Members): Properties als `{ get { return _feld; } }`, Methoden mit `{ return …; }`.

## Animationen (HTML-Skripten)
* Layout: Tabs, Code-Bereich, Animation, Erklärung. Code wird **schrittweise** eingeblendet bzw. hervorgehoben, nicht alles auf einmal.
* **Mitscrollen:** Ändert sich eine Code-Zeile außerhalb des sichtbaren Bereichs, scrollt der Code-Bereich langsam dorthin (`scrollIntoView({ block: 'nearest', behavior: 'smooth' })` in `setHl`, Vorbild L04.3). Gilt für Code-, Animations- und Erklärungsbereich.
* Animationen zu Aufgaben spielen den **Algorithmus der Musterlösung an den echten Daten** durch (Ablauf in Worten, Variablen mit hervorgehobenen Änderungen) – keine allgemeinen Erklärfolien, die wie eine zweite Angabe wirken.
* Werte und Ausgaben aus einem echten Lauf der Lösung übernehmen. Nach Änderungen alle Schritte im Browser durchklicken.
