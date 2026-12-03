# Aufgabe: Das Kabelnetz testen 🧪 – Unit Testing mit xUnit
Programmierübung am PC · Arbeitszeit ca. 50 Minuten · Lösung im Ordner ``Loesung``

Welche ``Konzepte`` üben wir hier?
- **Unit Testing** (L03.4): Testprojekt mit xUnit, ``[Fact]`` und ``[Theory]``, **Arrange – Act – Assert**, Testnamen ``Methode_Situation_Erwartung``
- **Testbar durch DI** (L03.3): Ein **Fake** über ``IDistanz`` liefert genau die Länge, die wir brauchen.
- **Exceptions testen** (L02): Mit ``try`` / ``catch`` im Test prüfen, ob die **richtige** Exception mit den **richtigen** Daten fliegt.
- **Generics testen**: Dieselbe generische Methode einmal mit ``T = Switch``, einmal mit ``T = Laptop``.

Welche ``Denkweise`` üben wir hier?
- Was ist **ein** Fall, den ich prüfe? Ein Test prüft genau **eine** Sache.
- Welches Ergebnis **muss** herauskommen? Ich rechne es **vorher** aus – nicht mit dem Programm.
- Welche Grenzfälle gibt es? Leere Liste, gleiche Distanz, unbekannter Name.

Hilfe: [Folien Unit Testing](../Skripten/L03.4_UnitTesting.html) · [LiveCoding 4: Die Heizung testen](../LiveCoding/LC4_UnitTesting.md)

## Die Geschichte
In [Aufgabe02](../Aufgabe02-Kabelnetz/Angabe.md) hast du das ``Kabelnetz`` programmiert. Bis jetzt hast du die Ausgabe von ``Program`` **mit den Augen** verglichen. Jetzt schreiben wir Tests, die das **automatisch** machen – bei jeder Änderung, in einer Sekunde.

## So arbeitest du
1. Öffne **deine** Solution aus Aufgabe02. Lege ein Testprojekt an und verbinde es mit deinem Kabelnetz:
   ```
   dotnet new xunit -o KabelnetzTests
   dotnet sln add KabelnetzTests
   dotnet add KabelnetzTests reference Kabelnetz
   ```
2. Kopiere die ``.cs``-Dateien aus ``Vorlage`` in das Testprojekt. Lösche die ``UnitTest1.cs``.
3. Starte nach jedem Teil ``dotnet test``. Rot heißt nicht immer: Der Test ist falsch. Es kann auch ein **Fehler in deinem Kabelnetz** sein. Lies die Meldung ``Expected`` / ``Actual``.

Jeder Test hat **Arrange – Act – Assert** (als Kommentar oder mit Leerzeilen getrennt).

---

### Teil 1 - level: 🙂 - Distanzen und der Fake - ~10 min
1. **``FakeDistanz.Berechnen``**: einfach ``Wert`` liefern.
2. ``DistanzTests``: Der Test für ``Luftlinie`` ist als Beispiel fertig. Schreibe ``Kabelkanal_Berechnen`` als ``[Theory]`` mit drei ``[InlineData]``:

| von | nach | erwartet |
|---|---|---|
| (0\|0) | (3\|4) | 7 |
| (30\|0) | (0\|40) | 70 |
| (5\|5) | (5\|5) | 0 |

### Teil 2 - level: 🙂 - Das Kabelnetz (Dictionary) - ~10 min
Schreibe in ``KabelnetzTests``:

| Testname | Arrange | Assert |
|---|---|---|
| ``Hinzufuegen_GleicherName_LiefertFalse`` | „Server“ bei (0\|0) hinzufügen | ein zweiter „Server“ bei (9\|9) → ``false`` |
| ``An_NeuePositionMitGleichenWerten_FindetSwitch`` | „Labor“ bei (30\|0) | ``An(new Position(30, 0))`` ist nicht ``null`` |
| ``GesamtKabel_ZweiKabel_ZaehltJedesKabelEinmal`` | A–B–C, ``FakeDistanz`` mit ``Wert = 10`` | ``20`` |
| ``Entfernen_Unbekannt_LiefertFalse`` | leeres Netz | ``Entfernen("Ost")`` → ``false`` |

### Teil 3 - level: 🤔 - Routen und Exceptions - ~15 min
Lege in ``RouteTests`` eine Hilfsmethode ``Kabelnetz Aufbauen(double meter = 10)`` an: A–B–C mit einer ``FakeDistanz``. Jeder Test ruft sie auf (Arrange).

| Testname | Act | Assert |
|---|---|---|
| ``Routenlaenge_DreiSwitches_SummiertZweiKabel`` | Route A, B, C | ``20`` |
| ``Routenlaenge_UnbekannterSwitch_WirftExceptionMitName`` | Route A, Keller | ``SwitchNichtGefundenException`` mit ``Name == "Keller"`` |
| ``Routenlaenge_NichtVerbunden_WirftKeinKabelException`` | Route A, C | ``KeinKabelException`` mit ``Von == "A"`` und ``Nach == "C"`` |

So testest du eine Exception – **ohne** Lambda:
```csharp
string? fehlt = null;          // Arrange: noch nichts gefangen
try
{
    netz.Routenlaenge(new List<string> { "A", "Keller" });   // Act
}
catch (SwitchNichtGefundenException ex)
{
    fehlt = ex.Name;
}
Assert.Equal("Keller", fehlt); // Assert
```

### Teil 4 - level: 🤔 - Die generische Methode - ~10 min
Schreibe in ``GenerischTests``:

| Testname | Arrange | Assert |
|---|---|---|
| ``NaechstesVon_ZielInDerListe_UeberspringtZiel`` | Switches A (0\|0) und B (5\|0), Ziel ist A | ``B`` |
| ``NaechstesVon_GleicheDistanz_EntscheidetName`` | Laptops „Zoe“ (3\|4) und „Anna“ (4\|3), Ziel (0\|0), ``Luftlinie`` | ``"Anna"`` |
| ``NaechstesVon_LeereListe_LiefertNull`` | ``new List<Laptop>()`` | ``Assert.Null`` |

Erwarteter Output von ``dotnet test``:
```
Passed!  - Failed:     0, Passed:    14, Skipped:     0, Total:    14
```
