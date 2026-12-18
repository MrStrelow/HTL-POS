# Mitschrift: IDisposable und Exceptions

Projekt: ``LC3_IDisposable/Kassabon`` (Kassabon, der in eine Datei schreibt)

## 1. Das Problem: Ressourcen
* Manche Objekte halten etwas **außerhalb** des Programms fest: eine Datei, eine Netzwerkverbindung, eine Datenbank.
* Das nennen wir eine **Ressource**.
* Den Speicher räumt der Garbage Collector auf. Eine offene Datei schließt er **nicht rechtzeitig**.
* Solange die Datei offen ist, darf sie kein anderer öffnen. Und was im Puffer steht, ist noch nicht auf der Platte.

## 2. Das Interface IDisposable
```csharp
public interface IDisposable
{
    void Dispose();
}
```
* Ein einfacher Vertrag: „Ich habe etwas zum Aufräumen. Ruf ``Dispose()`` auf, wenn du fertig bist.“
* ``Kassabon : IDisposable`` → ``Dispose()`` schließt den ``StreamWriter``.

## 3. Variante 1: ohne Aufräumen – die Exception springt vorbei
```csharp
Kassabon bon = new Kassabon("bon1.txt");
bon.Buchen("Semmel", 0.60);
bon.Buchen("Milch", -1.29);      // wirft PreisUngueltigException
bon.Abschliessen();              // übersprungen
bon.Dispose();                   // übersprungen -> Datei bleibt offen!
```
Ausgabe:
```
  [bon1.txt geöffnet]
Fehler: Preis -1,29 für Milch ist ungültig
bon1.txt ist noch gesperrt – niemand hat sie geschlossen
```
* Eine Exception springt **sofort** zum ``catch``. Alles dazwischen wird übersprungen – auch ``Dispose()``.
* **Merke:** ``Dispose()`` am Ende hinschreiben reicht nicht.

**Herzeigen:** Das Programm wartet nach Variante 1 auf Enter. In dieser Pause:
* Den angezeigten Ordner im **Explorer** öffnen (bei ``dotnet run`` der Projektordner, in Visual Studio ``bin/Debug/net10.0``).
* ``bon1.txt`` **löschen** oder **umbenennen** → Windows meldet: *„Die Aktion kann nicht abgeschlossen werden, da die Datei in … geöffnet ist.“*
* ``bon1.txt`` im **Editor** öffnen → die Datei ist **leer**. „Semmel“ steckt noch im Puffer des ``StreamWriter``, weil nie geschlossen wurde.
* Nach Enter läuft das Programm weiter. Erst wenn das Programm **endet**, gibt Windows die Datei frei.

## 4. Variante 2: try / finally
```csharp
Kassabon bon = new Kassabon("bon2.txt");
try
{
    bon.Buchen("Semmel", 0.60);
    bon.Buchen("Milch", -1.29);
    bon.Abschliessen();
}
finally
{
    bon.Dispose();               // läuft IMMER – mit und ohne Exception
}
```
Ausgabe:
```
  [bon2.txt geöffnet]
  [Datei geschlossen]
Fehler: Preis -1,29 für Milch ist ungültig
bon2.txt: Semmel       0,60
```
* Reihenfolge beachten: **zuerst** ``finally`` (Datei geschlossen), **dann** das äußere ``catch``.
* Die Semmel steht in der Datei – der Puffer wurde beim Schließen geschrieben.

## 5. Variante 3: using – dasselbe, kürzer
```csharp
using (Kassabon bon = new Kassabon("bon3.txt"))
{
    bon.Buchen("Semmel", 0.60);
    bon.Buchen("Milch", -1.29);
    bon.Abschliessen();
}                                // hier ruft C# bon.Dispose() auf
```
* ``using`` ist **nur eine Abkürzung** für ``try`` / ``finally`` mit ``Dispose()``. Der Compiler macht daraus Variante 2.
* ``using`` geht nur mit Typen, die ``IDisposable`` umsetzen. Sonst: Compilerfehler.
* ``using`` **fängt die Exception nicht**! Sie fliegt nach dem Aufräumen weiter → ``catch`` außen herum.

## 6. Wer macht was?
| | Aufgabe |
|---|---|
| ``IDisposable`` / ``Dispose()`` | **aufräumen** (Datei schließen) |
| ``using`` / ``finally`` | dafür sorgen, dass aufgeräumt wird – **immer** |
| ``catch`` | auf den Fehler **reagieren** (Meldung ausgeben) |
| eigene Exception (``PreisUngueltigException``) | sagen, **was** schiefging (``e.Artikel``) |

## 7. Wo kam das schon vor?
* **Aufgabe02 Kabelnetz, Teil 6:** ``Protokoll : IDisposable`` öffnet ``kabelnetz.txt`` und schließt sie in ``Dispose()``. ``netz.Exportieren(protokoll)`` läuft in einem ``using``-Block.
* ``StreamWriter`` und ``StreamReader`` selbst sind ``IDisposable`` – darum ruft ``Kassabon.Dispose()`` einfach ``_writer.Dispose()`` auf.
