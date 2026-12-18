# LiveCoding: Das Kabelnetz als Gerüst – Wiederholung L02 + L03 🔌
Gemeinsam programmieren · ca. 20 min · Lösung: dieses Projekt (`KabelnetzStruktur`)

Heute schreiben wir **nur die Struktur**: Klassen, Interfaces, Felder, Properties, Konstruktoren und Methodenköpfe.
Die Methoden bleiben leer. Wir programmieren das Klassendiagramm aus der [Animation](../../../L03InterfacesListsDictionaries/Skripten/L03.6_WiederholungKlassendiagramm.html) nach – **in derselben Reihenfolge** (Schritt 1 bis 10).

## So arbeiten wir
* **Schritt 1 probiert ihr selbständig** (ca. 4 min). Dann lösen wir gemeinsam auf. Ab Schritt 2 programmieren wir zusammen.
* Neues Projekt: `dotnet new console -n Kabelnetz`. Jede Klasse und jedes Interface kommt in ein **eigenes File**.
* Eine Methode bekommt nur ihren Kopf und als Inhalt:
  ```csharp
  throw new NotImplementedException();
  ```
* Konstruktoren schreiben wir **fertig**: Sie setzen die Felder (Startzustand). Felder bekommen ihren Wert **nur** im Konstruktor.
* Properties ohne `=>`: `public string Art { get { return "Switch"; } }` oder `public string Name { get; }`.
* Nach jedem Schritt: **kompilieren** (Strg + Umschalt + B). Kompiliert es, passen die Typen zusammen.
* In der Lösung steht in `Program.cs` zu jedem Schritt ein kleiner Block, der nur Konstruktoren und Properties verwendet. Auskommentiert stehen dort die Compilerfehler (CS0144, CS0311, CS0029) zum Ausprobieren.

### Klassendiagramm (Endstand – alles grün)
Bei `Luftlinie`, `Kabelkanal`, `Hops` und `FakeDistanz` stehen `Name` und `Berechnen` nicht im Kasten. Sie kommen aus dem Interface `IDistanz` und müssen trotzdem geschrieben werden.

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

abstract class Netzgeraet {
  + Name : string {get}
  + Mac : string {get}
  + Position : Position {get}
  + {abstract} Art : string {get}
  --
  # Netzgeraet(name, mac, position)
  + Steckbrief() : string
  + CompareTo(other : Netzgeraet?) : int
}

class Switch {
  - _nachbarn : List<Switch>
  + Nachbarn : IReadOnlyList<Switch> {get}
  + Art : string {get}
  --
  + Switch(name, mac, position)
  + Verbinden(anderer : Switch) : bool
}

class Laptop {
  + Art : string {get}
  --
  + Laptop(name, mac, position)
}

interface IDistanz {
  + Name : string {get}
  --
  + Berechnen(a : Position, b : Position) : double
}

class Luftlinie
class Kabelkanal
class Hops {
  - _wert : double
  --
  + Hops(wert : double = 1)
}
class FakeDistanz {
  - _wert : double
  + Aufrufe : int {get}
  --
  + FakeDistanz(wert : double)
}

class "Verzeichnis<T>" as Verzeichnis <<where T : class, IHatPosition>> {
  - _nachName : Dictionary<string, T>
  - _nachPosition : Dictionary<Position, T>
  --
  + Verzeichnis(kapazitaet : int = 16)
  + Hinzufuegen(neu : T) : bool
  + Finde(name : string) : T?
  + An(position : Position) : T?
  + Entfernen(name : string) : bool
  + Alle() : List<T>
}

class Kabelnetz {
  - _distanz : IDistanz
  + Geraete : Verzeichnis<Netzgeraet> {get}
  --
  + Kabelnetz(distanz : IDistanz)
  + Kabellaenge(a : Switch, b : Switch) : double
  + <back:#f59e0b><color:#000000>Sortiert(vergleicher : IComparer<Switch>? = null) : List<Switch></color></back>
  + NaechstesVon<T>(kandidaten : IEnumerable<T>, ziel : IHatPosition) : T?
      where T : class, IHatPosition, IComparable<T>
  + Steckbriefe(geraete : IEnumerable<Netzgeraet>) : List<string>
  + <back:#f59e0b><color:#000000>Routenlaenge(route : List<string>) : double</color></back>
  + Exportieren(protokoll : Protokoll)
}

interface "IComparable<in T>" as IComparable {
  + CompareTo(other : T?) : int
}
interface "IEnumerable<out T>" as IEnumerable {
  + GetEnumerator() : IEnumerator<T>
}
interface "IComparer<in T>" as IComparer {
  + Compare(a : T?, b : T?) : int
}
class NachAnzahlKabel {
  + Compare(a : Switch?, b : Switch?) : int
}
class NachDistanzZu {
  - _ziel : Position
  - _distanz : IDistanz
  --
  + NachDistanzZu(ziel, distanz)
  + Compare(a : IHatPosition?, b : IHatPosition?) : int
}

class Exception
abstract class KabelnetzException {
  # KabelnetzException(nachricht : string)
}
class SwitchNichtGefundenException {
  + Name : string {get}
  --
  + SwitchNichtGefundenException(name : string)
}
class KeinKabelException {
  + Von : string {get}
  + Nach : string {get}
  --
  + KeinKabelException(von : string, nach : string)
}

interface IDisposable {
  + Dispose()
}
class Protokoll {
  - _writer : StreamWriter
  + Zeilen : int {get}
  --
  + Protokoll(pfad : string)
  + Schreiben(zeile : string)
  + Dispose()
}

IHatPosition --> Position : Position
Netzgeraet ..|> IHatPosition
Switch --|> Netzgeraet
Laptop --|> Netzgeraet
Switch --> Switch : Nachbarn *

Luftlinie ..|> IDistanz
Kabelkanal ..|> IDistanz
Hops ..|> IDistanz
FakeDistanz ..|> IDistanz
Kabelnetz --> IDistanz : _distanz
Kabelnetz --> Verzeichnis : Geraete

Netzgeraet ..|> IComparable : T = Netzgeraet
NachAnzahlKabel ..|> IComparer : T = Switch
NachDistanzZu ..|> IComparer : T = IHatPosition
NachDistanzZu --> IDistanz : _distanz

KabelnetzException --|> Exception
SwitchNichtGefundenException --|> KabelnetzException
KeinKabelException --|> KabelnetzException
Kabelnetz ..> KabelnetzException : wirft

Protokoll ..|> IDisposable
Kabelnetz ..> Protokoll
Kabelnetz ..> IEnumerable : Steckbriefe
@enduml
```

---

## Schritt für Schritt
Jeder Schritt hat dieselbe Nummer wie in der Animation. Dort seht ihr zuerst den **roten** Fehler – hier schreiben wir gleich die **grüne** Lösung.

### Schritt 1 – `Position` und `IHatPosition` · selbständig ~4 min + Auflösung ~1 min
**Neu:** `Position.cs`, `IHatPosition.cs`
* `public record Position(int X, int Y);` – eine Zeile, der Compiler schreibt `X`, `Y`, `Equals`, `GetHashCode` und `==`.
* `public interface IHatPosition` mit den Properties `string Name { get; }` und `Position Position { get; }` – ohne `public`, ohne Rumpf.

> 🔍 Kontrolle: `new Position(30, 40) == new Position(30, 40)` → `True` (Wertsemantik).

### Schritt 2 – `Netzgeraet`, `Switch`, `Laptop` · ~2 min
**Neu:** `Netzgeraet.cs`, `Switch.cs`, `Laptop.cs`
* `public abstract class Netzgeraet : IHatPosition`
  * Properties `Name`, `Mac` und `Position` (nur `get`), gesetzt im **`protected`** Konstruktor `Netzgeraet(string name, string mac, Position position)`. Jedes Netzgerät hat **immer** eine MAC-Adresse → Pflicht-Parameter.
  * `public abstract string Art { get; }` – ohne Rumpf.
  * `public string Steckbrief()` – leer (`NotImplementedException`).
* `public class Switch : Netzgeraet`
  * Feld `private List<Switch> _nachbarn;` – im Konstruktor `_nachbarn = new List<Switch>();`
  * `public IReadOnlyList<Switch> Nachbarn { get { return _nachbarn; } }`
  * `public override string Art { get { return "Switch"; } }`
  * Konstruktor `Switch(string name, string mac, Position position) : base(name, mac, position)`
  * `public bool Verbinden(Switch anderer)` – leer
* `public class Laptop : Netzgeraet` mit `override Art` (`"Laptop"`) und Konstruktor `Laptop(string name, string mac, Position position) : base(name, mac, position)`.

> 🔍 Kontrolle: `List<Netzgeraet>` nimmt einen Switch **und** einen Laptop. `new Netzgeraet(…)` → **CS0144**.

### Schritt 3 – `IDistanz` und Dependency Injection · ~2 min
**Neu:** `IDistanz.cs`, `Luftlinie.cs`, `Kabelkanal.cs`, `Hops.cs`, `Kabelnetz.cs`
* `public interface IDistanz` mit `string Name { get; }` und `double Berechnen(Position a, Position b);`
* `Luftlinie`, `Kabelkanal`, `Hops` setzen `IDistanz` um. `Name` liefert den Klassennamen als Text, `Berechnen` bleibt leer.
* `Hops` hat das Feld `_wert` und den Konstruktor `Hops(double wert = 1)`.
* `public class Kabelnetz`
  * Feld `private IDistanz _distanz;` – **kein** `new Luftlinie()` im Kabelnetz!
  * Konstruktor `Kabelnetz(IDistanz distanz)` speichert die Messart (**DI**).
  * `public double Kabellaenge(Switch a, Switch b)` – leer

> 🔍 Kontrolle: `new Kabelnetz(new Luftlinie())`, `new Kabelnetz(new Hops())` – beides kompiliert. Welche Messart, entscheidet `Program.cs`.

### Schritt 4 – `Verzeichnis<T>` · ~2 min
**Neu:** `Verzeichnis.cs`; im `Kabelnetz` die Property `Geraete`
* `public class Verzeichnis<T> where T : class, IHatPosition`
  * Felder `Dictionary<string, T> _nachName` und `Dictionary<Position, T> _nachPosition`
  * Konstruktor `Verzeichnis(int kapazitaet = 16)` legt **beide** Dictionaries mit `kapazitaet` an.
  * Methoden (leer): `bool Hinzufuegen(T neu)`, `T? Finde(string name)`, `T? An(Position position)`, `bool Entfernen(string name)`, `List<T> Alle()`
* Im `Kabelnetz`: `public Verzeichnis<Netzgeraet> Geraete { get; }`, im Konstruktor mit `new` angelegt. **Ein** Verzeichnis für **alle** Geräte – hier brauchen wir die abstrakte Klasse. Ein Drucker käme einfach mit `Geraete.Hinzufuegen(drucker)` dazu.
  >Das ist **kein** Widerspruch zu DI: Das Verzeichnis ist die eigene Datenstruktur des Kabelnetzes (wie eine `List`), keine austauschbare Abhängigkeit.

> 🔍 Kontrolle: `new Verzeichnis<Position>()` → **CS0311** (Position ist kein `IHatPosition`).

### Schritt 5a – `IComparer`: `Sortiert`, `NachAnzahlKabel` und `NachDistanzZu` · ~2 min
**Neu:** im `Kabelnetz`; `NachAnzahlKabel.cs`, `NachDistanzZu.cs`
* Im `Kabelnetz`: `public List<Switch> Sortiert(IComparer<Switch> vergleicher)` – leer. **Eine** Methode statt drei.
  * 🟧 Im Diagramm **orange**: Sortiert braucht nur die Switches und muss sie mit `if (g is Switch s)` aus `Geraete` heraussuchen. Das lassen wir so. Ohne `if` geht es später mit **LINQ** (`OfType<Switch>()`) oder dem **Visitor-Muster**.
* `public class NachAnzahlKabel : IComparer<Switch>` mit `public int Compare(Switch? a, Switch? b)` – leer
* `public class NachDistanzZu : IComparer<IHatPosition>`
  * Felder `Position _ziel` und `IDistanz _distanz` – der Vergleicher hat **Zustand**.
  * Konstruktor `NachDistanzZu(Position ziel, IDistanz distanz)`
  * `public int Compare(IHatPosition? a, IHatPosition? b)` – leer
* Im Klassendiagramm heißt das Interface hier noch `IComparer<T>`.

> ❓ Offene Frage: `NachDistanzZu` ist ein `IComparer<IHatPosition>`. Passt er in `Sortiert(IComparer<Switch>)`? → klären wir in Schritt 6.

### Schritt 5b – `IComparable<Netzgeraet>` · ~1 min
**Neu:** im `Netzgeraet`; im `Kabelnetz` wird der Vergleicher optional
* `Netzgeraet : IHatPosition, IComparable<Netzgeraet>` mit `public int CompareTo(Netzgeraet? other)` – leer. Verglichen wird nach `Mac`.
  * Im Klassendiagramm heißt das Interface hier noch `IComparable<T>`. Das `in` kommt erst in Schritt 6.
  * **Einmal** in der Basisklasse → Switch **und** Laptop sind vergleichbar, auch miteinander. Ein neues Gerät erbt es.
  * Switch und Laptop bekommen **kein** eigenes `IComparable`.
* Im `Kabelnetz` ändern: `Sortiert(IComparer<Switch>? vergleicher = null)` (`null` → natürliche Ordnung nach Mac mit `CompareTo`)

> 🔍 Kontrolle: `IComparable<Netzgeraet> v = geraete[0];` kompiliert – egal ob Switch oder Laptop.

### Schritt 6 – generische Methode `NaechstesVon<T>` · ~1 min
**Neu:** im `Kabelnetz`
* Im `Kabelnetz`:
  ```csharp
  public T? NaechstesVon<T>(IEnumerable<T> kandidaten, IHatPosition ziel) where T : class, IHatPosition, IComparable<T>
  ```
* Im `Laptop` ist **nichts** neu: `where T : IComparable<T>` ist für `T = Laptop` schon erfüllt. `Laptop` ist nur ein `IComparable<Netzgeraet>` – trotzdem passt er.
* 💡 Jetzt verraten wir, warum: `IComparable` heißt eigentlich **`IComparable<in T>`** (im Klassendiagramm ab hier mit `in`). Das `in` hat Microsoft schon in die Deklaration geschrieben:
  ```csharp
  public interface IComparable<in T> { int CompareTo(T? other); }
  ```
  `T` geht nur **hinein** (Parameter) → kontravariant: Wer alle Netzgeräte vergleichen kann, kann auch Laptops vergleichen. Das `in` steht beim Interface, nicht bei unserer Methode – wir schreiben es nirgends.
* Dasselbe gilt für **`IComparer<in T>`** (ab hier auch im Klassendiagramm mit `in`). Das beantwortet die offene Frage aus 5a: `NachDistanzZu` vergleicht alles mit Position – also auch Switches.

> 🔍 Kontrolle: `netz.NaechstesVon(new List<Position> { ost }, geraete[0])` → **CS0311**.
> `IComparer<Switch> v = new NachDistanzZu(ost, new Luftlinie());` kompiliert – wegen `IComparer<in T>`.

### Schritt 7 – `Steckbriefe(IEnumerable<Netzgeraet>)` · ~1 min
**Neu:** im `Kabelnetz`
* `public List<string> Steckbriefe(IEnumerable<Netzgeraet> geraete)` – leer
  * Im Klassendiagramm kommt hier `IEnumerable<out T>` als .NET-Interface dazu – das `out` brauchen wir für `netz.Steckbriefe(netz.Sortiert())`.
  >Mit `List<Netzgeraet>` als Parameter ginge `netz.Steckbriefe(nurSwitches)` **nicht** (CS1503, `List<T>` ist invariant). `IEnumerable<out T>` ist kovariant.

> 🔍 Kontrolle: `IEnumerable<Netzgeraet> alsGeraete = nurSwitches;` kompiliert, `List<Netzgeraet> alsListe = nurSwitches;` → **CS0029**.

### Schritt 8 – eigene Exceptions · ~2 min
**Neu:** `KabelnetzException.cs`, `SwitchNichtGefundenException.cs`, `KeinKabelException.cs`; im `Kabelnetz` die Methode `Routenlaenge`
* `public abstract class KabelnetzException : Exception` mit `protected KabelnetzException(string nachricht) : base(nachricht)`
* `public class SwitchNichtGefundenException : KabelnetzException` mit Property `Name` (nur `get`); Konstruktor `: base($"Switch {name} gibt es nicht")`
* `public class KeinKabelException : KabelnetzException` mit `Von` und `Nach` (nur `get`); Konstruktor `: base($"Kein Kabel zwischen {von} und {nach}")`
* Im `Kabelnetz`: `public double Routenlaenge(List<string> route)` – leer. 🟧 Orange wie `Sortiert`: `Geraete.Finde(name)` liefert ein Netzgerät, der Switch braucht wieder `if (g is Switch s)`.

> 🔍 Kontrolle: `List<KabelnetzException>` nimmt beide Exceptions auf. `ex.Message` liefert den Text aus `base(...)`.

### Schritt 9 – `IDisposable` · ~1 min
**Neu:** `Protokoll.cs`; im `Kabelnetz` die Methode `Exportieren`
* `public class Protokoll : IDisposable`
  * Feld `private StreamWriter _writer;` und `public int Zeilen { get; private set; }`
  * Konstruktor `Protokoll(string pfad)`: `_writer = new StreamWriter(pfad);` und `Zeilen = 0;`
  * `public void Schreiben(string zeile)` und `public void Dispose()` – leer
* Im `Kabelnetz`: `public void Exportieren(Protokoll protokoll)` – leer

### Schritt 10 – `FakeDistanz` für Unit Tests · ~1 min
**Neu:** `FakeDistanz.cs`
* `public class FakeDistanz : IDistanz` mit Feld `_wert`, Property `Aufrufe` (`{ get; private set; }`) und Konstruktor `FakeDistanz(double wert)`. `Name` liefert `"Fake"`, `Berechnen` bleibt leer.

> 🔍 Kontrolle: `new Kabelnetz(new FakeDistanz(10))` kompiliert – für das Kabelnetz ist der Fake ein `IDistanz` wie jedes andere.

---

**Wird die Zeit knapp?** Schritte 9 und 10 aus der Lösung zeigen statt tippen. Die Methoden ausprogrammieren ist [Aufgabe02-Kabelnetz](../../../L03InterfacesListsDictionaries/Aufgabe02-Kabelnetz/Angabe.md), die Tests dazu [Aufgabe03-UnitTesting](../../../L03InterfacesListsDictionaries/Aufgabe03-UnitTesting/Angabe.md).
