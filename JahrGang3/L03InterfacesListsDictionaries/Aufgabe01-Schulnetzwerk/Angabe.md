# Aufgabe: Das Schulnetzwerk 🌐 – List, Dictionary, Interfaces und DI
Programmierübung am PC · Arbeitszeit ca. 2 Stunden · Lösung im Ordner ``Loesung``

Welche ``Konzepte`` üben wir hier?
- **Neu aus L03:**
  - ``List<T>``: CRUD mit ``Add``, ``Insert``, Index, ``Remove``, ``RemoveAt``
  - ``Dictionary<TKey, TValue>``: CRUD mit ``TryAdd``, ``TryGetValue``, Indexer, ``Remove``
  - ein ``Dictionary`` mit ``List<T>`` als Value
  - ``IComparable<T>`` (die **eine** natürliche Sortierung) und ``IComparer<T>`` (beliebig viele weitere)
  - ``Equals`` und ``GetHashCode`` überschreiben – passend zueinander
  - ``IReadOnlyList<T>`` und ``IReadOnlyDictionary<TKey, TValue>`` als Rückgabetypen (Datenkapselung über Interfaces)
  - **gegen ein Interface** und **Dependency Injection**: Das ``Netzwerk`` bekommt seinen ``IPinger`` über den Konstruktor
- **Wiederholung:** Properties, Referenzen (zwei Datenstrukturen zeigen auf **dieselben** Objekte), Guard Clauses

Welche ``Denkweise`` üben wir hier?
- Wann **Liste** (Reihenfolge, Position), wann **Dictionary** (nachschlagen über einen Schlüssel)?
- Was ist ein guter **Key**? Etwas Eindeutiges, das sich **nie** ändert.
- Was ist **gleich**? Zwei ``Geraet``-Objekte mit derselben MAC-Adresse sind **dasselbe Gerät** – auch wenn ihr Ping verschieden ist.

Hilfe: [Folien Liste oder Dictionary?](../Skripten/L03.1_ListVsDictionary.html) – vor allem die Tabs *Dictionary* und *Was darf ein Key sein?* · [Folien Interfaces](../Skripten/L03.2_Interfaces.html) – Tabs *IComparable* und *IComparer* · [Folien DI und IoC](../Skripten/L03.3_DependencyInjection.html) (für Teil 6)

## Die Geschichte
Ein Rechner, der ein Gerät im Schulnetz erreichen will, braucht dessen **MAC-Adresse**. Er schlägt sie in seiner **ARP-Tabelle** nach – das ist genau ein Dictionary. (Schau dir deine eigene an: ``arp -a`` in der Konsole.)

Unser ``Netzwerk`` verwaltet seine Geräte in **zwei** Datenstrukturen:

| Struktur | Typ | wofür |
|---|---|---|
| Warteschlange | ``List<Geraet>`` | Reihenfolge, in der die Geräte angepingt werden. Wichtige Geräte (Router) dürfen nach vorne. |
| ARP-Tabelle | ``Dictionary<string, Geraet>`` | MAC → Gerät, schnell nachschlagen, ohne alle Geräte durchzugehen |

Beide speichern **Referenzen** auf dieselben ``Geraet``-Objekte.

## So arbeitest du
* Kopiere die ``.cs``-Dateien aus ``Vorlage`` in ein neues Projekt ``Schulnetzwerk``. Dort liegen nur ``Geraet`` (Properties, Konstruktor, ``ToString``) und ``Program.cs``.
* **Alles andere schreibst du selbst:** die Klasse ``Netzwerk`` mit ihrer ``List`` und ihrem ``Dictionary``, die Vergleicher, das Interface ``IPinger`` und seine Klassen. Halte dich an die Namen im **Klassendiagramm** – ``Program.cs`` ruft genau diese auf.
* Jede Klasse kommt in ein **eigenes File**.
* In ``Program.cs`` steht jeder Teil in einem Kommentarblock ``/* … */``. Hast du einen Teil fertig, entferne ``/*`` und ``*/`` um diesen Teil und starte. Vergleiche mit dem **erwarteten Output**.
* Im erwarteten Output steht hinter ``←``, **welcher Aufruf** die Zeile erzeugt. Das steht nicht in deiner Konsole.

### Klassendiagramm
```plantuml {align="center"}
@startuml
!theme crt-amber
skinparam backgroundColor transparent

interface "IComparable<Geraet>" as IC
interface "IComparer<Geraet>" as ICR

interface IPinger {
  + Name : string {get}
  + Messen(geraet : Geraet) : int
}
class LanPinger
class WlanPinger {
  - _ms : int
  + WlanPinger(ms : int = 40)
}

class Geraet {
  + Mac : string {get}
  + Name : string {get}
  + Raum : string {get}
  + PingMs : int {get; set}
  --
  + Geraet(mac, name, raum, pingMs)
  + CompareTo(other : Geraet?) : int
  + Equals(obj : object?) : bool
  + GetHashCode() : int
  + ToString() : string
}

class Netzwerk {
  - _warteschlange : List<Geraet>
  - _arp : Dictionary<string, Geraet>
  + Warteschlange : IReadOnlyList<Geraet>
  + Arp : IReadOnlyDictionary<string, Geraet>
  - _pinger : IPinger
  + Messart : string {get}
  --
  + Netzwerk(pinger : IPinger)
  + Anmelden(geraet : Geraet) : bool
  + Finde(mac : string) : Geraet?
  + NaechstesAnpingen() : Geraet
  + Sortiert(vergleicher : IComparer<Geraet>? = null) : List<Geraet>
  + ProRaum() : Dictionary<string, List<Geraet>>
  + PingMessen(mac : string, pingMs : int) : bool
  + Vordraengen(mac : string) : bool
  + Abmelden(mac : string) : bool
  + AllePingen() : int
}

class NachName
class NachRaum

IC <|.. Geraet
ICR <|.. NachName
ICR <|.. NachRaum
Netzwerk --> "*" Geraet
Netzwerk --> "1" IPinger
IPinger <|.. LanPinger
IPinger <|.. WlanPinger
@enduml
```

---

### Teil 1 - level: 🙂 - ``Geraet``: vergleichen und gleich sein - ~15 min
1. **``IComparable<Geraet>``**: Schreibe hinter ``class Geraet`` das Interface dazu und lege ``public int CompareTo(Geraet? other)`` an.
2. **``CompareTo``**: das **schnellste** Gerät zuerst (kleinerer ``PingMs``). Bei gleichem Ping entscheidet der ``Name``. Ist ``other`` ``null``, liefere ``1``.
   >Ergebnis < 0: ich komme vorher · 0: gleich · > 0: ich komme nachher. ``int`` und ``string`` haben selbst schon ``CompareTo``.
3. **``Equals``** (``public override bool Equals(object? obj)``): zwei Geräte sind gleich, wenn sie dieselbe ``Mac`` haben – **nur** die MAC zählt.
4. **``GetHashCode``**: muss zu ``Equals`` passen → ``return Mac.GetHashCode();``
   >Gleiche Objekte (laut ``Equals``) **müssen** den gleichen Hash haben, sonst landen sie in einem Dictionary in verschiedenen Fächern. Vergleicht ``Equals`` **mehrere** Properties, kombiniert man sie mit ``HashCode.Combine(a, b)``.

Erwarteter Output:
```
--- Teil 1: Geraet ---
Laptop   B2:02 E12      95 ms   ← laptop.ToString()
True                            ← laptop.CompareTo(drucker) < 0
True                            ← drucker.CompareTo(laptop) > 0
True                            ← laptop.Equals(kopie)
True                            ← laptop.GetHashCode() == kopie.GetHashCode()
False                           ← laptop.Equals(drucker)
```

### Teil 2 - level: 🙂 - Warteschlange (List CRUD) - ~25 min
Lege die Klasse ``Netzwerk`` an:
* zwei **private** Felder: ``_warteschlange`` als ``List<Geraet>`` und ``_arp`` als ``Dictionary<string, Geraet>`` (Key = MAC). Erzeuge beide gleich bei der Deklaration mit ``new``.
* zwei Properties, die von außen **nur lesen** lassen: ``IReadOnlyList<Geraet> Warteschlange`` und ``IReadOnlyDictionary<string, Geraet> Arp``. Sie liefern einfach das Feld zurück.
* die Methoden aus dem Klassendiagramm – zuerst die von Teil 2:

1. **``Anmelden``**: Ist die MAC schon in der ARP-Tabelle → ``false``. Sonst in die ARP-Tabelle **und** hinten in die Warteschlange eintragen → ``true``.
   >``_arp.TryAdd(key, value)`` liefert ``false``, wenn der Key schon da ist – Prüfen und Einfügen in einem Schritt.
2. **``NaechstesAnpingen``** (Round Robin): Ist die Warteschlange leer → ``InvalidOperationException``. Sonst das **erste** Gerät vorne entfernen, **hinten** wieder anhängen und zurückgeben.
3. **``Vordraengen``**: Gerät über die MAC finden (verwende ``Finde`` aus Teil 3 – oder schreibe es gleich jetzt), aus der Warteschlange entfernen und mit ``Insert(0, …)`` vorne einfügen. Unbekannte MAC → ``false``.

Erwarteter Output (``Vordraengen`` erst, wenn ``Finde`` fertig ist):
```
--- Teil 2: Warteschlange ---
True                              ← netz.Anmelden(drucker)
True                              ← netz.Anmelden(laptop)
True                              ← netz.Anmelden(Beamer)
True                              ← netz.Anmelden(Router)
True                              ← netz.Anmelden(Switch)
False                             ← netz.Anmelden(kopie)   gleiche MAC
5 Geräte                          ← netz.Warteschlange.Count
angepingt: Drucker                ← netz.NaechstesAnpingen()
angepingt: Laptop                 ← netz.NaechstesAnpingen()
True                              ← netz.Vordraengen("00:01")
False                             ← netz.Vordraengen("FF:99")
  Router   00:01 Keller  110 ms       ← foreach über netz.Warteschlange
  Beamer   C3:33 E14     140 ms
  Switch   D4:08 E14      95 ms
  Drucker  A1:17 E12     120 ms
  Laptop   B2:02 E12      95 ms
```

### Teil 3 - level: 🤔 - ARP-Tabelle (Dictionary CRUD) - ~25 min
Ergänze in ``Netzwerk``:
1. **``Finde``**: über ``TryGetValue`` nachschlagen. Unbekannte MAC → ``null``.
2. **``PingMessen``**: Gerät finden und ``PingMs`` setzen → ``true``. Unbekannt → ``false``.
3. **``Abmelden``**: aus der ARP-Tabelle **und** aus der Warteschlange entfernen. Unbekannt → ``false``.
   >``_arp.Remove(mac, out Geraet? geraet)`` entfernt und liefert gleichzeitig das entfernte Objekt.

Erwarteter Output:
```
--- Teil 3: ARP-Tabelle ---
Beamer   C3:33 E14     140 ms      ← netz.Finde("C3:33")
True                               ← netz.Finde("FF:99") == null
True                               ← netz.PingMessen("C3:33", 80)
False                              ← netz.PingMessen("FF:99", 10)
Beamer   C3:33 E14      80 ms      ← netz.Warteschlange[1]
True                               ← netz.Abmelden("A1:17")
False                              ← netz.Abmelden("A1:17")
4 in ARP, 4 in der Warteschlange   ← netz.Arp.Count, netz.Warteschlange.Count
```

### Teil 4 - level: 🤔 - Sortieren mit IComparable und IComparer - ~20 min
1. **``Sortiert``**: Erzeuge eine **Kopie** der Warteschlange (``new List<Geraet>(_warteschlange)``), sortiere sie mit ``Sort(vergleicher)`` und liefere sie zurück. Ist ``vergleicher`` ``null``, verwendet ``Sort`` automatisch ``CompareTo`` aus Teil 1.
2. **``NachName``**: Lege eine **eigene Klasse** an, die ``IComparer<Geraet>`` umsetzt (``public int Compare(Geraet? a, Geraet? b)``): nach ``Name``.
3. **``NachRaum``**: ebenso eine eigene Klasse – zuerst nach ``Raum``, im selben Raum nach ``Name``.

Erwarteter Output:
```
--- Teil 4: Sortieren ---
nach Ping:                             ← netz.Sortiert()
  Beamer   C3:33 E14      80 ms
  Laptop   B2:02 E12      95 ms
  Switch   D4:08 E14      95 ms
  Router   00:01 Keller  110 ms
nach Name:                             ← netz.Sortiert(new NachName())
  Beamer   C3:33 E14      80 ms
  Laptop   B2:02 E12      95 ms
  Router   00:01 Keller  110 ms
  Switch   D4:08 E14      95 ms
nach Raum:                             ← netz.Sortiert(new NachRaum())
  Laptop   B2:02 E12      95 ms
  Beamer   C3:33 E14      80 ms
  Switch   D4:08 E14      95 ms
  Router   00:01 Keller  110 ms
erstes in der Warteschlange: Router   ← netz.Warteschlange[0].Name
```

### Teil 5 - level: 💀 - Ein Dictionary mit Listen - ~15 min
**``ProRaum``** liefert für jeden Raum die Liste seiner Geräte: ``Dictionary<string, List<Geraet>>``.
- Gehe die Warteschlange durch.
- Gibt es für den Raum noch **keine** Liste (``TryGetValue`` liefert ``false``), lege eine neue an und trage sie ein.
- Füge das Gerät der Liste hinzu.

Erwarteter Output:
```
--- Teil 5: pro Raum ---
Keller: Router             ← foreach über netz.ProRaum()
E14: Beamer Switch
E12: Laptop
```

### Teil 6 - level: 🤔 - Pingen mit Dependency Injection - ~20 min
Hilfe: [Folien Gegen ein Interface, DI und IoC](../Skripten/L03.3_DependencyInjection.html)

Im Schulhaus gibt es Geräte am **Kabel** (LAN) und im **WLAN**. Das ``Netzwerk`` soll alle Geräte neu anpingen – aber **nicht** selbst wissen, wie. Diesmal baust du die Dependency Injection **selbst**:
1. **Interface ``IPinger``**: eine Property ``string Name { get; }`` und eine Methode ``int Messen(Geraet geraet)``.
2. **``LanPinger : IPinger``**: ``Name`` ist ``"LAN"``, ``Messen`` liefert immer ``2``.
3. **``WlanPinger : IPinger``**: ``Name`` ist ``"WLAN"``. Konstruktor ``WlanPinger(int ms = 40)`` speichert ``ms`` in einem Feld. ``Messen``: im Raum „Keller“ ``ms * 2``, sonst ``ms``.
4. **``Netzwerk``**:
   - privates Feld ``_pinger`` vom Typ ``IPinger``
   - **Konstruktor** ``Netzwerk(IPinger pinger)`` speichert den Pinger – das ist die Dependency Injection
   - Property ``string Messart`` liefert ``_pinger.Name``
   - ``int AllePingen()``: jedes Gerät der Warteschlange mit ``_pinger.Messen(geraet)`` messen, ``PingMs`` setzen, Anzahl der Geräte liefern
5. **``Program.cs``** (Composition Root):
   - Jetzt kompiliert ``new Netzwerk()`` in Teil 2 nicht mehr. Ändere die Zeile auf ``new Netzwerk(new LanPinger())``.
   - Schreibe Teil 6 selbst: Rufe für ``netz`` ``AllePingen`` auf und gib die Warteschlange aus. Lege ein zweites Netzwerk ``funk`` mit einem ``WlanPinger`` an (ohne Zahl – der Default gilt), melde ein Tablet (``E5:55``, E12) und einen Access Point (``00:02``, Keller) an, pinge alle und gib ``funk.Sortiert()`` aus.

Erwarteter Output:
```
--- Teil 6: Pingen mit DI ---
4 Geräte gepingt über LAN          ← netz.AllePingen(), netz.Messart
  Router   00:01 Keller    2 ms
  Beamer   C3:33 E14       2 ms
  Switch   D4:08 E14       2 ms
  Laptop   B2:02 E12       2 ms
2 Geräte gepingt über WLAN         ← funk = new Netzwerk(new WlanPinger())
  Tablet   E5:55 E12      40 ms     ← funk.Sortiert()
  AccessP  00:02 Keller   80 ms     ← Keller: doppelt so lang
```
