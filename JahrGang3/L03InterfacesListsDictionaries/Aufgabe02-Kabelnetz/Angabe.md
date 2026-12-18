# Aufgabe: Das Kabelnetz 🔌 – List, Dictionary, Interfaces, DI, Exceptions und Generics
Programmierübung am PC · Arbeitszeit ca. 3 Stunden · Lösung im Ordner ``Loesung``

Welche ``Konzepte`` üben wir hier?
- **List und Dictionary** (L03.1):
  - ``List<T>``: CRUD mit ``Add``, ``Remove``, ``Contains``, ``Sort``
  - ``Dictionary<TKey, TValue>``: CRUD mit ``ContainsKey``, ``Add``, ``TryGetValue``, ``Remove(key, out value)``
  - ein ``record`` als **Key** (Wertsemantik: eine *neue* ``Position`` mit gleichen Werten findet den Eintrag)
  - **Kapazität** im Konstruktor: ``new Dictionary<…>(kapazitaet)``
- **Interfaces** (L03.2):
  - **abstrakte Klasse** ``Netzgeraet`` (gemeinsamer Zustand und Code) oder **Interface** (nur ein Vertrag)? – wann nehme ich was?
  - **hat-Beziehung** im Vertrag: ``IHatPosition`` verlangt eine Property ``Position``
  - ``IComparable<T>`` (eine natürliche Ordnung) und ``IComparer<T>`` (beliebig viele, auch **mit Zustand**)
  - ``IDisposable`` + ``using``
- **Gegen ein Interface, DI und IoC** (L03.3):
  - **gegen ein Interface programmieren**, **Dependency Injection** und **Inversion of Control**: Das ``Kabelnetz`` weiß nicht, *wie* Distanzen gerechnet werden – es bekommt ein ``IDistanz`` von außen.
- **Wiederholung aus L02:**
  - **eigene Exceptions** mit Zusatzdaten (``SwitchNichtGefundenException``, ``KeinKabelException``), mehrere ``catch``-Blöcke
  - erwartbarer Fall (``null`` / ``false``) oder Ausnahmefall (Exception)?
  - eine **generische Methode** mit mehreren Einschränkungen: ``where T : class, IHatPosition, IComparable<T>``
- **Wiederholung:** Properties, Referenzen, Guard Clauses, Default-Parameter

Hilfe: [Folien Liste oder Dictionary?](../Skripten/L03.1_ListVsDictionary.html) · [Folien Interfaces](../Skripten/L03.2_Interfaces.html) · [Folien DI und IoC](../Skripten/L03.3_DependencyInjection.html)

## Die Geschichte
Die Schule bekommt ein neues Kabelnetz. Im Gebäudeplan (Koordinaten in Metern) stehen **Switches**, die mit Kabeln verbunden sind:

```
 y
 40 │              Ost ──────────── Bibliothek
    │            ╱  │
 20 │   West   ╱    │
    │    │   ╱      │
  0 │   Server ──── Labor
    └──────────────────────────────────────── x
         0         30              60
```
Kabel: Server–Ost, Server–West, Server–Labor, Labor–Ost, Ost–Bibliothek.

Wie lang ist ein Kabel? Das hängt davon ab, **wie** man misst:

| ``IDistanz`` | Idee | Server → Ost |
|---|---|---|
| ``Luftlinie`` | schräg durch den Raum (Pythagoras): √(dx² + dy²) | √(30² + 40²) = **50 m** |
| ``Kabelkanal`` | nur waagrecht und senkrecht entlang der Wände: \|dx\| + \|dy\| | 30 + 40 = **70 m** |
| ``Hops`` | jedes Kabel zählt gleich (Standard: 1) | **1** Sprung |

Das ``Kabelnetz`` bekommt die Messart über den **Konstruktor** – wie die ``Alarmanlage`` ihren ``ISensor``. Welche, entscheidet ``Program`` (Composition Root, Methode ``Aufbauen``).

## So arbeitest du
* Diesmal gibt es **keine Vorlage**. Lege ein neues Projekt ``Kabelnetz`` an und schreibe **alle** Klassen und Interfaces selbst – Felder, Properties, Konstruktoren und Methoden. Jede Klasse hat ihr eigenes File.
* Halte dich genau an die Namen und Typen im **Klassendiagramm**. ``Program.cs`` ruft genau diese auf.
* Vorgegeben ist nur [``Program.cs``](Program.cs). Kopiere es in dein Projekt. Jeder Teil steht in einem Kommentarblock ``/* … */``. Hast du einen Teil fertig, entferne ``/*`` und ``*/`` um diesen Teil und starte. Vergleiche mit dem **erwarteten Output**.
* Im erwarteten Output steht hinter ``←``, **welcher Aufruf** die Zeile erzeugt. Das steht nicht in deiner Konsole – es hilft dir, den Fehler zu finden.
* Die [Animation](Animated-Slides-Kabelnetz.html) spielt die Musterlösung Schritt für Schritt an genau diesen Daten durch.

### Klassendiagramm
```plantuml {align="center"}
@startuml
skinparam classAttributeIconSize 0
!theme crt-amber
skinparam backgroundColor transparent

class Position <<record>> {
  + X : int {get}
  + Y : int {get}
}

interface IHatPosition {
  + Name : string {get}
  + Position : Position {get}
}

interface IDistanz {
  + Name : string {get}
  + Berechnen(a : Position, b : Position) : double
}

class Luftlinie
class Kabelkanal
class Hops {
  - _wert : double
  + Hops(wert : double = 1)
}

interface "IComparable<Switch>" as ICS
interface "IComparer<Switch>" as ICR
interface IDisposable

abstract class Netzgeraet {
  + Name : string {get}
  + Position : Position {get}
  + {abstract} Art : string {get}
  --
  # Netzgeraet(name, position)
  + Steckbrief() : string
}

class Switch {
  - _nachbarn : List<Switch>
  + Art : string {get}
  + Nachbarn : IReadOnlyList<Switch> {get}
  --
  + Switch(name, position)
  + Verbinden(anderer : Switch) : bool
  + Trennen(anderer : Switch) : bool
  + CompareTo(other : Switch?) : int
  + ToString() : string
}

class Laptop {
  + Art : string {get}
  + Laptop(name, position)
  + CompareTo(other : Laptop?) : int
}

class SwitchNichtGefundenException {
  + Name : string {get}
}
class KeinKabelException {
  + Von : string {get}
  + Nach : string {get}
}
Exception <|-- SwitchNichtGefundenException
Exception <|-- KeinKabelException

class NachDistanzZu {
  - _ziel : Position
  - _distanz : IDistanz
  + NachDistanzZu(ziel, distanz)
  + Compare(a, b) : int
}
class NachAnzahlKabel {
  + Compare(a, b) : int
}

class Protokoll {
  - _writer : StreamWriter
  + Zeilen : int {get}
  + Schreiben(zeile : string)
  + Dispose()
}

class Kabelnetz {
  - _distanz : IDistanz
  - _nachName : Dictionary<string, Switch>
  - _nachPosition : Dictionary<Position, Switch>
  + Switches : IReadOnlyDictionary<string, Switch> {get}
  + Messart : string {get}
  --
  + Kabelnetz(distanz : IDistanz, kapazitaet : int = 16)
  + Hinzufuegen(neu : Switch) : bool
  + Verbinden(nameA : string, nameB : string) : bool
  + Finde(name : string) : Switch?
  + An(position : Position) : Switch?
  + Kabellaenge(a : Switch, b : Switch) : double
  + GesamtKabel() : double
  + Routenlaenge(route : List<string>) : double
  + Sortiert(vergleicher : IComparer<Switch>? = null) : List<Switch>
  + Naechster(geraet : IHatPosition) : Switch?
  + NaechstesVon<T>(kandidaten : List<T>, ziel : IHatPosition) : T?
  + Entfernen(name : string) : bool
  + Exportieren(protokoll : Protokoll)
}

IDistanz <|.. Luftlinie
IDistanz <|.. Kabelkanal
IDistanz <|.. Hops
IHatPosition <|.. Netzgeraet
Netzgeraet <|-- Switch
Netzgeraet <|-- Laptop
interface "IComparable<Laptop>" as ICL
ICL <|.. Laptop
ICS <|.. Switch
ICR <|.. NachDistanzZu
ICR <|.. NachAnzahlKabel
IDisposable <|.. Protokoll

IHatPosition --> "1" Position
Switch --> "*" Switch : Nachbarn
Kabelnetz --> "1" IDistanz
Kabelnetz --> "*" Switch
NachDistanzZu --> "1" IDistanz
Kabelnetz ..> Protokoll
Kabelnetz ..> SwitchNichtGefundenException : wirft
Kabelnetz ..> KeinKabelException : wirft
@enduml
```

---

### Teil 1 - level: 🙂 - Distanzen hinter einem Interface - ~15 min
Lege ``record Position(int X, int Y)``, das Interface ``IDistanz`` und die drei Klassen ``Luftlinie``, ``Kabelkanal`` und ``Hops`` an. ``Name`` liefert jeweils den Klassennamen als Text (z. B. ``"Luftlinie"``).
1. **``Luftlinie.Berechnen``**: ``dx = b.X - a.X``, ``dy = b.Y - a.Y``, Ergebnis ``Math.Sqrt(dx * dx + dy * dy)``.
2. **``Kabelkanal.Berechnen``**: ``Math.Abs(dx) + Math.Abs(dy)``.
   >``Math.Sqrt(x)`` ist die Wurzel, ``Math.Abs(x)`` der Betrag (``Math.Abs(-30)`` → ``30``). Beide liefern ``double``. Die Luftlinie ist der Satz des Pythagoras: Von Server ``(0|0)`` zu Ost ``(30|40)`` ist ``dx = 30``, ``dy = 40`` → √(900 + 1600) = **50**. Der Kabelkanal läuft nur waagrecht und senkrecht → 30 + 40 = **70**.
3. **``Hops.Berechnen``**: immer ``_wert`` (Standard 1 über den Default-Parameter).

Erwarteter Output:
```
--- Teil 1: Distanzen ---
Luftlinie: 50,0 m           ← luft.Berechnen(server, ost)
Kabelkanal: 70,0 m          ← kanal.Berechnen(server, ost)
Hops: 1,0                   ← hops.Berechnen(server, ost)
True                        ← ost == new Position(30, 40)
```

> **Kontrolle mit dem Klassendiagramm in Visual Studio**
> Nach jedem Teil kannst du prüfen, ob deine Klassen zum Klassendiagramm oben passen:
> 1. Einmalig: Im **Visual Studio Installer** → *Ändern* → *Einzelne Komponenten* → **Klassen-Designer** anhaken und installieren.
> 2. Im Projektmappen-Explorer **Rechtsklick auf das Projekt** → *Hinzufügen* → *Neues Element…* → **Klassendiagramm** (Datei ``Kabelnetz.cd``).
> 3. Die ``.cs``-Dateien aus dem Projektmappen-Explorer **auf die leere Fläche ziehen**.
> 4. Bei jeder Klasse auf den **Pfeil oben rechts** klicken → Felder, Eigenschaften und Methoden werden sichtbar.
> 5. Rechtsklick auf eine Klasse → *Basisklasse anzeigen* bzw. bei einem Feld → *Als Zuordnung anzeigen* → Vererbung und hat-Beziehungen werden als Linien gezeichnet.
>
> Vergleiche Namen, Typen und Sichtbarkeit mit dem Diagramm in dieser Angabe. Fehlt etwas oder heißt es anders → ausbessern.
>
> **Data Hiding – wer darf zugreifen?**
>
> | im Diagramm | C# | wer darf zugreifen? |
> |---|---|---|
> | ``+`` | ``public`` | alle |
> | ``-`` | ``private`` | nur die Klasse selbst |
> | ``#`` | ``protected`` | die Klasse und ihre **Unterklassen** |
>
> Beispiel ``Switch``: ``- _nachbarn`` ist private, ``+ Nachbarn`` ist public. Bei ``Netzgeraet`` hat der Konstruktor ein ``#`` – nur ``Switch`` und ``Laptop`` rufen ihn mit ``base(...)`` auf.
>
> **Abstrakte Klasse oder Interface erkennen:**
> * Der Name steht *kursiv* – bei abstrakten Klassen (``Netzgeraet``) **und** bei Interfaces (``IDistanz``, ``IComparable``).
> * Den Unterschied zeigen die **Pfeile**: **durchgezogene** Linie mit leerer Spitze = erbt von einer Klasse (``Switch`` → ``Netzgeraet``). **Gestrichelte** Linie mit leerer Spitze = setzt ein Interface um (``Switch`` → ``IComparable<Switch>``).
> * Ein *kursives* Mitglied ist ``abstract`` (``Art`` in ``Netzgeraet``) – es hat keinen Code, jede Unterklasse muss es mit ``override`` schreiben.
> * In **Visual Studio** steht unter dem Klassennamen zusätzlich **„Abstract Class“** bzw. **„Interface“**.

### Teil 2 - level: 🙂 - Switch und Kabel (List) - ~35 min
Lege das Interface ``IHatPosition``, die **abstrakte Klasse** ``Netzgeraet`` und die Klasse ``Switch`` an.

**``Netzgeraet``** (``abstract``, setzt ``IHatPosition`` um):
* ``Name`` und ``Position`` werden im **``protected``** Konstruktor gesetzt und sind danach nur lesbar.
* ``public abstract string Art { get; }`` – jede Unterklasse **muss** sagen, was sie ist.
* ``Steckbrief()`` liefert ``$"{Art,-7} {Name,-12} ({Position.X,3}|{Position.Y,3})"``. Dieser Code steht **einmal** hier und gilt für alle Unterklassen.

**``Switch : Netzgeraet``**:
* Konstruktor ``Switch(string name, Position position) : base(name, position)``. Er legt ``_nachbarn`` an.
* ``Art`` liefert ``"Switch"`` (mit ``override``).
* ``_nachbarn`` ist eine private ``List<Switch>``. Die Property ``Nachbarn`` gibt sie als ``IReadOnlyList<Switch>`` heraus.
* ``ToString`` liefert ``$"{Name,-10} ({Position.X,3}|{Position.Y,3})  {_nachbarn.Count} Kabel"``.
1. **``Verbinden``**: Ist ``anderer`` der Switch selbst (``anderer == this``) oder schon in ``_nachbarn`` → ``false``. Sonst **beide** Seiten eintragen: ``_nachbarn.Add(anderer)`` **und** ``anderer._nachbarn.Add(this)`` → ``true``.
   >Ein Kabel hat zwei Enden. ``_nachbarn`` ist ``private`` – trotzdem darf ``Switch`` auf ``anderer._nachbarn`` zugreifen.
   >**``private`` gilt pro Klasse, nicht pro Objekt.** Der Code in ``Switch.cs`` darf die privaten Felder von **jedem** Switch lesen und ändern – vom eigenen (``this._nachbarn``) und von einem anderen (``anderer._nachbarn``). Code in ``Kabelnetz.cs`` darf das **nicht**: Dort gibt es nur ``Nachbarn`` (nur lesbar).
2. **``Trennen``**: aus **beiden** Listen entfernen. ``Remove`` liefert ``false``, wenn nichts entfernt wurde → dann ``false``.
3. **``CompareTo``**: ``other == null`` → ``1``, sonst ``string.Compare(Name, other.Name)``.

> **Interface oder abstrakte Klasse?** In diesem Kabelnetz gibt es beides – und jedes hat seinen Grund:
>
> | | ``IDistanz`` | ``IHatPosition`` | ``Netzgeraet`` |
> |---|---|---|---|
> | Art | Interface | Interface | abstrakte Klasse |
> | gemeinsame **Daten**? | keine – ``Luftlinie``, ``Kabelkanal``, ``Hops`` rechnen nur | keine – nur „ich **habe** eine Position“ | ja: ``Name`` und ``Position`` |
> | gemeinsamer **Code**? | nein, jede rechnet anders | nein | ja: Konstruktor und ``Steckbrief()`` |
> | Beziehung | „**kann** Distanzen rechnen“ | „**hat** eine Position“ | „**ist ein** Gerät im Netz“ |
> | wie viele pro Klasse? | eine Klasse kann **viele** Interfaces umsetzen | | eine Klasse hat nur **eine** Basisklasse |
>
> **Daumenregel:** Teilen die Klassen **Zustand oder Code** und sind sie **eine Familie** („ist ein“) → **abstrakte Klasse**. Geht es nur um eine **Fähigkeit** („kann“ / „hat“), die auch ganz fremde Klassen haben können → **Interface**.

Erwarteter Output:
```
--- Teil 2: Kabel ---
True                            ← s1.Verbinden(s2)
False                           ← s1.Verbinden(s2)   schon verbunden
False                           ← s1.Verbinden(s1)   mit sich selbst
1                               ← s2.Nachbarn.Count
True                            ← s1.CompareTo(s2) > 0
True                            ← s1.Trennen(s2)
False                           ← s1.Trennen(s3)   nie verbunden
Server     (  0|  0)  0 Kabel   ← s1.ToString()
```

### Teil 3 - level: 🤔 - Das Kabelnetz (Dictionary CRUD) - ~25 min
Das ``Kabelnetz`` speichert jeden Switch in **zwei** Dictionaries: nach ``Name`` und nach ``Position``. Beide zeigen auf **dasselbe** Objekt.

> **Zwei Dictionaries – ein Objekt.** Es gibt **nur einen** Switch „Ost“. Beide Dictionaries speichern nur eine **Referenz** darauf:
> ```
> _nachName                         _nachPosition
> "Ost"  ──────┐               ┌──── (30|40)
>              ▼               ▼
>          [ Switch Ost, 3 Kabel ]   ← ein Objekt im Speicher
> ```
> * **Warum zwei?** So findest du einen Switch **schnell** über den Namen **und** über die Position. Ein Dictionary allein kann nur über **einen** Key schnell suchen.
> * **Lesen** ist einfach: egal über welches Dictionary – du bekommst dasselbe Objekt (``netz.Finde("Ost") == netz.An(new Position(30, 40))`` → ``True``).
> * **Ändern** ist heikel: Jedes ``Add`` und jedes ``Remove`` musst du in **beiden** Dictionaries machen. Vergisst du eines, passen die beiden nicht mehr zusammen (``Finde`` kennt den Switch noch, ``An`` nicht mehr).
* **Konstruktor** ``Kabelnetz(IDistanz distanz, int kapazitaet = 16)``: ``distanz`` speichern, beide Dictionaries mit ``kapazitaet`` anlegen.
* ``Switches`` gibt ``_nachName`` als ``IReadOnlyDictionary`` heraus, ``Messart`` liefert ``_distanz.Name``.
1. **``Hinzufuegen``**: Ist der ``Name`` **oder** die ``Position`` schon vergeben (``ContainsKey``) → ``false``. Sonst in **beide** Dictionaries eintragen → ``true``.
   >Prüfe **zuerst beide** Keys und trage **erst dann** ein. Trägst du in ``_nachName`` schon ein und merkst danach, dass die Position belegt ist, steht der Switch nur in einem Dictionary.
2. **``Finde``** und **``An``**: mit ``TryGetValue`` nachschlagen, unbekannt → ``null``.
3. **``Verbinden``**: beide Switches über ``Finde`` holen. Fehlt einer → ``false``. Sonst ``a.Verbinden(b)``.

Erwarteter Output:
```
--- Teil 3: Kabelnetz ---
5 Switches                      ← netz.Switches.Count
False                           ← netz.Hinzufuegen(new Switch("Ost", (99|99)))   Name vergeben
False                           ← netz.Hinzufuegen(new Switch("Neu", (30|40)))   Platz belegt
Labor      ( 30|  0)  2 Kabel   ← netz.Finde("Labor")
True                            ← netz.Finde("Keller") == null
West       (  0| 20)  1 Kabel   ← netz.An(new Position(0, 20))
False                           ← netz.Verbinden("Labor", "Keller")
True                            ← netz.Finde("Ost") == netz.An(new Position(30, 40))
```

### Teil 4 - level: 🤔 - Kabellängen mit austauschbarer Distanz (DI) und Exceptions - ~30 min
1. **``Kabellaenge``**: ``_distanz.Berechnen(a.Position, b.Position)``. Das ``Kabelnetz`` weiß **nicht**, welche Messart dahintersteckt.
2. **``GesamtKabel``**: Summe aller Kabel. Jedes Kabel steht in **zwei** Nachbarlisten – zähle es nur, wenn ``a.CompareTo(b) < 0``.
3. **Eigene Exceptions mit Zusatzdaten**: In L02 hatte ``AchsbruchException`` nur eine **Nachricht**. Jetzt speichert die Exception zusätzlich, **was** schiefging – wie ein Formular, das man ausfüllt:
   - ``class SwitchNichtGefundenException : Exception`` mit Property ``Name`` (nur ``get``)
   - ``class KeinKabelException : Exception`` mit Properties ``Von`` und ``Nach`` (nur ``get``)
   - Der Konstruktor bekommt die Daten, setzt die Properties und gibt die **Nachricht** an die Basisklasse ``Exception`` weiter:
     ```csharp
     public KeinKabelException(string von, string nach) : base($"Kein Kabel zwischen {von} und {nach}")
     {
         Von = von;
         Nach = nach;
     }
     ```
   - ``base(...)`` läuft **vor** dem Konstruktor-Rumpf. ``Message`` ist eine Property von ``Exception`` – du kannst sie nicht selbst setzen, nur über ``base(...)``.
   - Nachrichten: ``"Switch Keller gibt es nicht"`` und ``"Kein Kabel zwischen West und Ost"``
4. **``Routenlaenge``**: Gehe die Namen mit ``foreach`` durch und merke dir den **vorherigen** Switch (``Switch? vorher = null``).
   - Unbekannter Name → ``throw new SwitchNichtGefundenException(name)``
   - ``vorher`` und aktueller Switch nicht verbunden (``vorher.Nachbarn.Contains(...)``) → ``throw new KeinKabelException(...)``
   - sonst ``Kabellaenge(vorher, aktuell)`` aufsummieren
5. **Fangen im ``Program``** (ist vorgegeben – lies es genau): Für jeden Exception-Typ gibt es einen **eigenen** ``catch``-Block. Im Block hat ``ex`` den **genauen** Typ – darum kennt ``ex`` dort ``Name`` bzw. ``Von`` und ``Nach``:
   ```csharp
   catch (SwitchNichtGefundenException ex) { ... ex.Message ... ex.Name ... }
   catch (KeinKabelException ex)           { ... ex.Message ... ex.Von ... ex.Nach ... }
   ```
   >Mit ``catch (Exception ex)`` gäbe es nur ``ex.Message`` – ``ex.Name`` kennt der Typ ``Exception`` nicht. Die Zusatzdaten sind nur nützlich, wenn du den **eigenen** Typ fängst.

Erwarteter Output:
```
--- Teil 4: Kabellängen ---
Luftlinie  gesamt 170,0 · direkt 50,0 · Umweg 70,0       ← Aufbauen(new Luftlinie()):  GesamtKabel() · Routenlaenge(direkt / umweg)
Kabelkanal gesamt 190,0 · direkt 70,0 · Umweg 70,0       ← Aufbauen(new Kabelkanal())
Hops       gesamt   5,0 · direkt  1,0 · Umweg  2,0       ← Aufbauen(new Hops())
Fehler: Kein Kabel zwischen West und Ost (West -> Ost)   ← netz.Routenlaenge(kaputt)      catch (KeinKabelException)
Fehler: Switch Keller gibt es nicht (fehlt: Keller)      ← netz.Routenlaenge(unbekannt)   catch (SwitchNichtGefundenException)
```

### Teil 5 - level: 🤔 - Sortieren und der nächste Switch - ~25 min
Lege die Klasse **``Laptop : Netzgeraet``** an: Konstruktor mit ``base(name, position)``, ``Art`` liefert ``"Laptop"``. Mehr braucht sie nicht – ``Name``, ``Position`` und ``Steckbrief()`` erbt sie.
1. **``Sortiert``**: die Kopie mit ``kopie.Sort(vergleicher)`` sortieren. Ist ``vergleicher`` ``null``, verwendet ``Sort`` automatisch ``CompareTo`` aus Teil 2.
2. **``NachAnzahlKabel``**: **mehr** Nachbarn zuerst (Achtung: absteigend → ``b`` mit ``a`` vergleichen), bei Gleichstand nach Name.
3. **``NachDistanzZu``**: Dieser Vergleicher hat **Zustand**. ``NachName`` aus den Folien braucht nur ``a`` und ``b``. Hier reicht das **nicht**: Ob ``a`` vor ``b`` kommt, hängt davon ab, **wohin** gemessen wird und **wie**.
   - ``Compare(a, b)`` hat genau zwei Parameter – das schreibt ``IComparer<Switch>`` vor. Für das Ziel ist dort **kein Platz**.
   - Darum bekommt der Vergleicher Ziel und Messart über den **Konstruktor** und merkt sie sich in **Feldern**: ``private Position _ziel;`` und ``private IDistanz _distanz;``
   - ``Compare``: ``da = _distanz.Berechnen(a.Position, _ziel)``, ``db`` genauso. Dann ``da.CompareTo(db)``. Ist das ``0`` (gleich weit) → ``a.CompareTo(b)`` (nach Name).
   - Ist ``a`` oder ``b`` ``null`` → ``string.Compare(a?.Name, b?.Name)``.
   >Dasselbe ``netz`` mit ``new NachDistanzZu(laptop.Position, …)`` und ``new NachDistanzZu(labor.Position, …)`` ergibt **zwei verschiedene** Reihenfolgen. Ein Vergleicher ohne Zustand könnte das nicht.
4. **``Naechster``**: ``Sortiert(new NachDistanzZu(geraet.Position, _distanz))`` und das erste Element liefern. Keine Switches → ``null``.

Erwarteter Output:
```
--- Teil 5: Sortieren ---
nach Name:                                ← netz.Sortiert()
  Bibliothek ( 60| 40)  1 Kabel
  Labor      ( 30|  0)  2 Kabel
  Ost        ( 30| 40)  3 Kabel
  Server     (  0|  0)  3 Kabel
  West       (  0| 20)  1 Kabel
nach Anzahl Kabel:                        ← netz.Sortiert(new NachAnzahlKabel())
  Ost        ( 30| 40)  3 Kabel
  Server     (  0|  0)  3 Kabel
  Labor      ( 30|  0)  2 Kabel
  Bibliothek ( 60| 40)  1 Kabel
  West       (  0| 20)  1 Kabel
nach Distanz zu Laptop Anna:              ← netz.Sortiert(new NachDistanzZu(laptop.Position, new Luftlinie()))
  Ost        ( 30| 40)  3 Kabel
  West       (  0| 20)  1 Kabel
  Bibliothek ( 60| 40)  1 Kabel
  Labor      ( 30|  0)  2 Kabel
  Server     (  0|  0)  3 Kabel
nächster zu Laptop Anna: Ost              ← netz.Naechster(laptop)
nächster zu Labor: Labor                  ← netz.Naechster(netz.Finde("Labor"))
Geräte im Plan:                           ← List<Netzgeraet>: Switches und Laptop gemischt
  Switch  Bibliothek   ( 60| 40)          ← g.Steckbrief()   einmal geschrieben, für beide
  Switch  Labor        ( 30|  0)
  Switch  Ost          ( 30| 40)
  Switch  Server       (  0|  0)
  Switch  West         (  0| 20)
  Laptop  Laptop Anna  ( 25| 35)
```

### Teil 6 - level: 💀 - Entfernen und Protokoll (IDisposable) - ~25 min
1. **``Entfernen``** – drei Schritte, sonst bleiben „Reste“ übrig:
   - ``_nachName.Remove(name, out Switch? weg)``: entfernt **und** liefert den entfernten Switch in ``weg``. Unbekannt → ``false`` zurückgeben.
   - ``_nachPosition.Remove(weg.Position)``: aus dem **zweiten** Dictionary. Die Position kennst du erst jetzt – über ``weg``.
   - **alle Kabel** von ``weg`` trennen. Sonst steht „Ost“ noch in der Nachbarliste von Server, West und Labor.
   >Prüfe danach: ``netz.Finde("Ost")`` **und** ``netz.An(new Position(30, 40))`` liefern beide ``null``.
   >``foreach`` über ``weg.Nachbarn`` und darin ``Trennen`` → **InvalidOperationException**: Die Liste ändert sich, während du sie durchgehst. Gehe darum über eine **Kopie**: ``new List<Switch>(weg.Nachbarn)``.
2. **``Protokoll``** (``IDisposable``): Der Konstruktor öffnet ``new StreamWriter(pfad)`` und gibt ``"Protokoll geöffnet"`` aus. ``Zeilen`` ist von außen nur lesbar.
3. **``Protokoll.Schreiben``**: ``_writer.WriteLine(zeile)`` und ``Zeilen++``.
4. **``Protokoll.Dispose``**: ``_writer.Dispose()`` und ``"Protokoll geschlossen"`` ausgeben.
5. **``Exportieren``**: jeden Switch aus ``Sortiert()`` als Zeile schreiben, danach ``$"Gesamt: {GesamtKabel():0.0} m ({Messart})"``.

Erwarteter Output:
```
--- Teil 6: Entfernen und Protokoll ---
True                                      ← netz.Entfernen("Ost")
False                                     ← netz.Entfernen("Ost")
True                                      ← netz.An(new Position(30, 40)) == null
Labor      ( 30|  0)  1 Kabel             ← netz.Finde("Labor")
Protokoll geöffnet                        ← new Protokoll("kabelnetz.txt")
5 Zeilen geschrieben                      ← protokoll.Zeilen
Protokoll geschlossen                     ← Dispose() am Ende von using
  Bibliothek ( 60| 40)  0 Kabel
  Labor      ( 30|  0)  1 Kabel
  Server     (  0|  0)  2 Kabel
  West       (  0| 20)  1 Kabel
  Gesamt: 50,0 m (Luftlinie)               ← File.ReadAllLines("kabelnetz.txt")
```

### Teil 7 - level: 💀 - Das Nächste von allem (generische Methode) - ~25 min
``Naechster`` aus Teil 5 kann nur **Switches** liefern und findet beim Labor das Labor selbst. Jetzt schreiben wir **eine** Methode für **jede** Liste: Switches, Laptops, …
1. **``Laptop.CompareTo``**: wie bei ``Switch`` nach ``Name``.
2. **``NaechstesVon<T>(List<T> kandidaten, IHatPosition ziel) where T : class, IHatPosition, IComparable<T>``**:
   - ``T? bester = null;`` und die beste Distanz merken
   - ``ziel`` selbst überspringen: ``if (kandidat.Equals(ziel)) { continue; }``
     >``Switch`` und ``Laptop`` überschreiben ``Equals`` **nicht**. Dann vergleicht ``Equals`` die **Referenz**: ``true`` nur, wenn es **dasselbe Objekt** ist. Genau das wollen wir: Das Labor soll sich selbst überspringen – ein anderer Switch an derselben Stelle nicht.
     >Hier ginge auch ``kandidat == ziel`` – wegen ``where T : class`` vergleicht ``==`` ebenfalls die Referenz. Ohne ``class`` im ``where`` wäre ``==`` nicht erlaubt.
   - kleinere Distanz → neuer ``bester``. **Gleiche** Distanz → ``kandidat.CompareTo(bester) < 0`` entscheidet.
   - leere Liste → ``null``

Erwarteter Output (nach Teil 6 ist „Ost“ entfernt):
```
--- Teil 7: generisch ---
Switch nahe Laptop Anna: West             ← netz.NaechstesVon(alle, laptop)
Switch nahe Labor: Server                 ← netz.NaechstesVon(alle, labor)   Labor selbst übersprungen
Laptop nahe Labor: Laptop Cem             ← netz.NaechstesVon(laptops, labor)   T = Laptop
True                                      ← netz.NaechstesVon(new List<Laptop>(), labor) == null
```

Unit Tests für dieses Kabelnetz schreibst du in [Aufgabe03-UnitTesting](../Aufgabe03-UnitTesting/Angabe.md).
