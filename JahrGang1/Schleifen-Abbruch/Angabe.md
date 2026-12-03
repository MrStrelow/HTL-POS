# Übungen: Schleifen mit Stoppwert und vorzeitigem Abbruch

Erstelle zu jeder Aufgabenstellung einen **Pseudocode** oder ein **C#-Programm**.

**Wichtig:**
* Verwende **kein `break` und kein `continue`**.
* Eine Schleife endet **nur über ihre Bedingung**. Brauchst du einen vorzeitigen Abbruch, verwende eine `bool`-Variable (z. B. `gefunden`, `fertig`).
* Nach der Schleife musst du oft prüfen, **warum** sie beendet wurde.

Skript dazu: [Abbruch-Mechanismen](Skripten/Schleifen-Abbruch.html)

---

## Teil A – Programme

### Aufgabe 1 – Wetterstation (Stoppwert)
Eine Wetterstation misst über den Tag Temperaturen. Der Benutzer gibt beliebig viele Temperaturen ein. Die Eingabe endet mit dem Wert **999**. Dieser Wert ist keine Messung.

Bestimme und gib aus:
* Anzahl der Messungen
* höchste und tiefste Temperatur
* Durchschnittstemperatur
* Anzahl der Messungen unter 0 Grad
* Wurde gar nichts gemessen, gib „Keine Messwerte.“ aus.

### Aufgabe 2 – Einkauf mit Budget (zwei Abbruchgründe)
Du hast **50 Euro**. Der Benutzer gibt Preise von Artikeln ein. Die Eingabe endet,
* wenn der Benutzer **0** eingibt (er geht zur Kassa), **oder**
* sobald ein Artikel das Budget **überschreiten** würde. Dieser Artikel wird **nicht** gekauft.

Bestimme und gib aus:
* Anzahl der gekauften Artikel, Summe und Restgeld
* Wurde wegen des Budgets abgebrochen, gib zusätzlich aus: „Budget überschritten! Artikel um … Euro bleibt im Regal.“

### Aufgabe 3 – Bankomat-PIN (Zähler und Flag)
Die richtige PIN ist **4711**. Der Benutzer hat **höchstens 3 Versuche**. Gibt er die richtige PIN ein, wird **sofort** nicht mehr gefragt.

Gib aus:
* nach jedem falschen Versuch: „Falsch, noch … Versuche.“
* am Ende entweder „Zugang nach … Versuch(en).“ oder „Karte gesperrt.“

### Aufgabe 4 – Kleinster Teiler (Suche mit Abbruch)
Der Benutzer gibt eine natürliche Zahl `n` ein. Suche den **kleinsten Teiler** größer als 1. Höre auf zu suchen, **sobald** du einen gefunden hast.
*Tipp:* Du musst nur Teiler prüfen, für die `teiler * teiler <= n` gilt.

Gib aus: „… ist eine Primzahl.“ oder „… ist keine Primzahl, kleinster Teiler: …“

### Aufgabe 5 – Zahlenreihe (Anzahl vorgegeben, vorzeitiger Abbruch)
Der Benutzer gibt zuerst ein, wie viele Zahlen er eingeben will. Ist diese Anzahl größer als 2, werden die Zahlen eingelesen – sonst wird „ungültige Anzahl“ ausgegeben.
Gibt der Benutzer **0** ein, wird die Eingabe **vorzeitig** beendet. Die 0 zählt nicht.

Bestimme und gib aus:
* Wurde vorzeitig abgebrochen: „Abbruch nach … von … Zahlen.“
* An welcher Position stand die **erste** negative Zahl? (oder „Keine negative Zahl.“)
* Waren die Zahlen **aufsteigend** sortiert? (`True` / `False`)

### Aufgabe 6 – Glückszahl 7 (Ziffern zerlegen)
Der Benutzer gibt eine positive ganze Zahl ein. Prüfe Ziffer für Ziffer (mit `% 10` und `/ 10`), ob eine **7** vorkommt. Höre auf, sobald du eine 7 gefunden hast.

Gib aus: „7 gefunden an Stelle … (von rechts).“ oder „Keine 7 in ….“

### Aufgabe 7 – Würfelspiel 21 (Zusatz für „Fortgeschrittene“)
Der Benutzer gibt seine Würfelwürfe ein (1–6). Das Spiel endet,
* sobald die Summe **21 oder mehr** beträgt, **oder**
* wenn der Benutzer **0** eingibt (er hört auf).

Ungültige Würfe (z. B. 9) werden mit „ungültiger Wurf“ abgelehnt und nicht gezählt.

Gib aus: Summe und Anzahl der Würfe, danach „Verloren!“ (über 21), „Genau 21 - gewonnen!“ oder „Aufgehört mit …“.

---

## Teil B – Fragen

**B1.** Nenne die zwei Stellen, an denen bei einer Schleife mit Stoppwert eingelesen wird. (1 Punkt)

**B2.** Erkläre, warum man nach einer Schleife mit zwei Abbruchgründen nochmal prüfen muss, warum sie beendet wurde. (1 Punkt)

**B3.** Was wird ausgegeben? (2 Punkte)
```csharp
int i, summe;
bool fertig;

i = 1;
summe = 0;
fertig = false;
while (i <= 10 && !fertig)
{
    summe = summe + i;
    if (summe > 12)
    {
        fertig = true;
    }
    i = i + 1;
}
Console.WriteLine($"i = {i}, summe = {summe}");
```
→ AUSGABE: ______________________

**B4.** Was wird ausgegeben? (2 Punkte)
```csharp
int z, schritte;

z = 50;
schritte = 0;
while (z != 1 && schritte < 4)
{
    if (z % 2 == 0)
    {
        z = z / 2;
    }
    else
    {
        z = 3 * z + 1;
    }
    schritte = schritte + 1;
}
Console.WriteLine($"z = {z}, schritte = {schritte}");
```
→ AUSGABE: ______________________

**B5.** Was wird ausgegeben? Achtung, Falle! (2 Punkte)
```csharp
int t;
bool gefunden;

gefunden = false;
for (t = 2; t < 30 && !gefunden; t = t + 1)
{
    if (91 % t == 0)
    {
        gefunden = true;
    }
}
Console.WriteLine($"t = {t}, gefunden = {gefunden}");
```
→ AUSGABE: ______________________

**B6.** Was wird ausgegeben? (2 Punkte)
```csharp
int k, anz;

k = 10;
anz = 0;
do
{
    anz = anz + 1;
    k = k - 4;
} while (k > 0 && anz < 5);
Console.WriteLine($"k = {k}, anz = {anz}");
```
→ AUSGABE: ______________________

**B7.** Formuliere in C# folgende Schleifenbedingungen: (je 1 Punkt)
* „Weiter, solange die Eingabe nicht negativ ist und noch keine 10 Zahlen eingegeben wurden.“
* „Weiter, solange noch nichts gefunden wurde und `i` kleiner als die Länge ist.“
* „Weiter, solange die Summe unter 100 liegt oder die Eingabe gerade ist.“

**B8.** Finde den Fehler und begründe: Das Programm soll Zahlen summieren, bis eine negative Zahl kommt. Bei der Eingabe `7, 12, -1` gibt es aber `anzahl = 3, summe = 18` aus. (2 Punkte)
```csharp
int zahl, anzahl, summe;

zahl = 0;
anzahl = 0;
summe = 0;
while (zahl >= 0)
{
    zahl = int.Parse(Console.ReadLine());
    anzahl = anzahl + 1;
    summe = summe + zahl;
}
Console.WriteLine($"anzahl = {anzahl}, summe = {summe}");
```
