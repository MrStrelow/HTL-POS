# Musterlösung: Schleifen mit Stoppwert und vorzeitigem Abbruch

Alle Programme wurden kompiliert und mit den angegebenen Eingaben getestet.

## Aufgabe 1 – Wetterstation (Stoppwert)

```csharp
public class Wetterstation
{
    static void Main(string[] args)
    {
        // Deklarationen
        int anzahlmessungen, anzahlunternull;
        double temperatur, summetemperatur, maxtemperatur, mintemperatur, durchschnitt;

        // Initialisierungen
        anzahlmessungen = 0;
        anzahlunternull = 0;
        summetemperatur = 0;
        maxtemperatur = int.MinValue;
        mintemperatur = int.MaxValue;

        // Lies
        Console.Write("Bitte geben Sie die Temperatur ein (999 = Ende): ");
        temperatur = double.Parse(Console.ReadLine());

        // Wiederhole, bis 999 eingegeben wird
        while (temperatur != 999)
        {
            anzahlmessungen = anzahlmessungen + 1;
            summetemperatur = summetemperatur + temperatur;
            if (temperatur > maxtemperatur)
            {
                maxtemperatur = temperatur;
            }
            if (temperatur < mintemperatur)
            {
                mintemperatur = temperatur;
            }
            if (temperatur < 0)
            {
                anzahlunternull = anzahlunternull + 1;
            }
            Console.Write("Bitte geben Sie die Temperatur ein (999 = Ende): ");
            temperatur = double.Parse(Console.ReadLine());
        }

        if (anzahlmessungen > 0)
        {
            durchschnitt = summetemperatur / anzahlmessungen;
            Console.WriteLine($"Messungen: {anzahlmessungen}");
            Console.WriteLine($"Maximum: {maxtemperatur}, Minimum: {mintemperatur}");
            Console.WriteLine($"Durchschnitt: {durchschnitt}");
            Console.WriteLine($"Unter 0: {anzahlunternull}");
        }
        else
        {
            Console.WriteLine("Keine Messwerte.");
        }
    }
}
```

## Aufgabe 2 – Einkauf mit Budget (zwei Abbruchgründe)

```csharp
public class Einkauf
{
    static void Main(string[] args)
    {
        // Deklarationen
        int anzahlartikel;
        double budget, preis, summeeinkauf;
        bool ueberschritten;

        // Initialisierungen
        budget = 50;
        anzahlartikel = 0;
        summeeinkauf = 0;
        ueberschritten = false;

        // Lies
        Console.Write("Bitte geben Sie den Preis ein (0 = Kassa): ");
        preis = double.Parse(Console.ReadLine());

        // Wiederhole, bis 0 eingegeben wird oder das Budget überschritten würde
        while (preis != 0 && !ueberschritten)
        {
            if (summeeinkauf + preis > budget)
            {
                ueberschritten = true;
            }
            else
            {
                summeeinkauf = summeeinkauf + preis;
                anzahlartikel = anzahlartikel + 1;
                Console.Write("Bitte geben Sie den Preis ein (0 = Kassa): ");
                preis = double.Parse(Console.ReadLine());
            }
        }

        if (ueberschritten)
        {
            Console.WriteLine($"Budget überschritten! Artikel um {preis} Euro bleibt im Regal.");
        }
        Console.WriteLine($"{anzahlartikel} Artikel, Summe {summeeinkauf} Euro, Rest {budget - summeeinkauf} Euro");
    }
}
```

## Aufgabe 3 – Bankomat-PIN (Zähler und Flag)

```csharp
public class Bankomat
{
    static void Main(string[] args)
    {
        // Deklarationen
        int richtigepin, eingabe, versuche;
        bool richtig;

        // Initialisierungen
        richtigepin = 4711;
        versuche = 0;
        richtig = false;

        // Wiederhole, bis die PIN richtig ist oder 3 Versuche verbraucht sind
        while (versuche < 3 && !richtig)
        {
            Console.Write("Bitte geben Sie die PIN ein: ");
            eingabe = int.Parse(Console.ReadLine());
            versuche = versuche + 1;
            if (eingabe == richtigepin)
            {
                richtig = true;
            }
            else
            {
                Console.WriteLine($"Falsch, noch {3 - versuche} Versuche.");
            }
        }

        if (richtig)
        {
            Console.WriteLine($"Zugang nach {versuche} Versuch(en).");
        }
        else
        {
            Console.WriteLine("Karte gesperrt.");
        }
    }
}
```

## Aufgabe 4 – Kleinster Teiler (Suche mit Abbruch)

```csharp
public class Teiler
{
    static void Main(string[] args)
    {
        // Deklarationen
        int zahl, teiler;
        bool gefunden;

        // Initialisierungen
        teiler = 2;
        gefunden = false;

        // Lies
        Console.Write("Bitte geben Sie eine Zahl ein: ");
        zahl = int.Parse(Console.ReadLine());

        // Wiederhole, bis ein Teiler gefunden ist oder es keinen mehr geben kann
        while (teiler * teiler <= zahl && !gefunden)
        {
            if (zahl % teiler == 0)
            {
                gefunden = true;
            }
            else
            {
                teiler = teiler + 1;
            }
        }

        if (zahl < 2)
        {
            Console.WriteLine($"{zahl} ist keine Primzahl.");
        }
        else if (gefunden)
        {
            Console.WriteLine($"{zahl} ist keine Primzahl, kleinster Teiler: {teiler}");
        }
        else
        {
            Console.WriteLine($"{zahl} ist eine Primzahl.");
        }
    }
}
```

## Aufgabe 5 – Zahlenreihe (Anzahl vorgegeben, vorzeitiger Abbruch)

```csharp
public class Zahlenreihe
{
    static void Main(string[] args)
    {
        // Deklarationen
        int anzahl, gelesen, zahl, vorherigezahl, positionnegativ;
        bool abbruch, aufsteigend;

        // Initialisierungen
        gelesen = 0;
        vorherigezahl = 0;
        positionnegativ = 0;
        abbruch = false;
        aufsteigend = true;

        // Lies die Anzahl
        Console.Write("Wie viele Zahlen wollen Sie eingeben? ");
        anzahl = int.Parse(Console.ReadLine());

        if (anzahl > 2)
        {
            // Wiederhole, bis alle Zahlen gelesen sind oder 0 eingegeben wird
            while (gelesen < anzahl && !abbruch)
            {
                Console.Write("Bitte geben Sie eine Zahl ein: ");
                zahl = int.Parse(Console.ReadLine());
                if (zahl == 0)
                {
                    abbruch = true;
                }
                else
                {
                    gelesen = gelesen + 1;
                    if (zahl < 0 && positionnegativ == 0)
                    {
                        positionnegativ = gelesen;
                    }
                    if (gelesen > 1 && zahl < vorherigezahl)
                    {
                        aufsteigend = false;
                    }
                    vorherigezahl = zahl;
                }
            }

            if (abbruch)
            {
                Console.WriteLine($"Abbruch nach {gelesen} von {anzahl} Zahlen.");
            }
            if (positionnegativ > 0)
            {
                Console.WriteLine($"Erste negative Zahl an Position {positionnegativ}");
            }
            else
            {
                Console.WriteLine("Keine negative Zahl.");
            }
            Console.WriteLine($"Aufsteigend: {aufsteigend}");
        }
        else
        {
            Console.WriteLine("ungültige Anzahl");
        }
    }
}
```

## Aufgabe 6 – Glückszahl 7 (Ziffern zerlegen)

```csharp
public class Glueckszahl
{
    static void Main(string[] args)
    {
        // Deklarationen
        int zahl, rest, stelle;
        bool gefunden;

        // Initialisierungen
        stelle = 0;
        gefunden = false;

        // Lies
        Console.Write("Bitte geben Sie eine Zahl ein: ");
        zahl = int.Parse(Console.ReadLine());
        rest = zahl;

        // Wiederhole, bis alle Ziffern geprüft sind oder eine 7 gefunden ist
        while (rest > 0 && !gefunden)
        {
            stelle = stelle + 1;
            if (rest % 10 == 7)
            {
                gefunden = true;
            }
            else
            {
                rest = rest / 10;
            }
        }

        if (gefunden)
        {
            Console.WriteLine($"7 gefunden an Stelle {stelle} (von rechts).");
        }
        else
        {
            Console.WriteLine($"Keine 7 in {zahl}.");
        }
    }
}
```

## Aufgabe 7 – Würfelspiel 21 (Zusatz für „Fortgeschrittene“)

```csharp
public class Wuerfelspiel
{
    static void Main(string[] args)
    {
        // Deklarationen
        int wurf, summewuerfe, anzahlwuerfe;
        bool aufgehoert;

        // Initialisierungen
        summewuerfe = 0;
        anzahlwuerfe = 0;
        aufgehoert = false;

        // Wiederhole, bis die Summe 21 erreicht oder der Spieler aufhört
        while (summewuerfe < 21 && !aufgehoert)
        {
            Console.Write("Bitte geben Sie den Wurf ein (1-6, 0 = aufhören): ");
            wurf = int.Parse(Console.ReadLine());
            if (wurf == 0)
            {
                aufgehoert = true;
            }
            else if (wurf >= 1 && wurf <= 6)
            {
                summewuerfe = summewuerfe + wurf;
                anzahlwuerfe = anzahlwuerfe + 1;
            }
            else
            {
                Console.WriteLine("ungültiger Wurf");
            }
        }

        Console.WriteLine($"Summe {summewuerfe} nach {anzahlwuerfe} Würfen.");
        if (summewuerfe > 21)
        {
            Console.WriteLine("Verloren!");
        }
        else if (summewuerfe == 21)
        {
            Console.WriteLine("Genau 21 - gewonnen!");
        }
        else
        {
            Console.WriteLine($"Aufgehört mit {summewuerfe}.");
        }
    }
}
```

**Testläufe**

| Aufgabe | Eingabe | Ausgabe |
|---|---|---|
| 1 | `12 -3 8 0 999` | 4 Messungen, Max 12, Min -3, Schnitt 4,25, unter 0: 1 |
| 1 | `999` | Keine Messwerte. |
| 2 | `12 20 15 9` | Budget überschritten! Artikel um 9 Euro … · 3 Artikel, Summe 47, Rest 3 |
| 2 | `10 5 0` | 2 Artikel, Summe 15, Rest 35 |
| 3 | `1234 4711` | Falsch, noch 2 Versuche. · Zugang nach 2 Versuch(en). |
| 3 | `1 2 3` | … · Karte gesperrt. |
| 4 | `91` / `97` | kleinster Teiler: 7 / ist eine Primzahl |
| 5 | `5 · 3 -4 8 0` | Abbruch nach 3 von 5 · Position 2 · Aufsteigend: False |
| 5 | `4 · 1 2 5 9` | Keine negative Zahl · Aufsteigend: True |
| 6 | `3172` / `1234` | 7 an Stelle 2 / Keine 7 in 1234. |
| 7 | `6 5 9 6 6` | ungültiger Wurf · Summe 23 nach 4 Würfen · Verloren! |
| 7 | `4 4 0` | Summe 8 nach 2 Würfen · Aufgehört mit 8. |

## Teil B

**B1.** Einmal **vor** der Schleife (erster Wert, damit die Bedingung etwas prüfen kann) und einmal als **letzte Anweisung im Schleifenkörper** (nächster Wert für die nächste Prüfung).

**B2.** Die Schleife endet, sobald **eine** der Bedingungen falsch ist. Danach weiß man nicht, welche es war (z. B. richtige PIN oder 3 Versuche verbraucht). Darum prüft man das Flag (`if (richtig)`) und gibt die passende Meldung aus.

**B3.** `i = 6, summe = 15` – Summen 1, 3, 6, 10, 15. Bei 15 wird `fertig = true`, aber `i = i + 1` läuft noch.

**B4.** `z = 19, schritte = 4` – 50 → 25 → 76 → 38 → 19, dann ist `schritte < 4` falsch.

**B5.** `t = 8, gefunden = True` – bei `t = 7` wird `gefunden = true`. Danach läuft noch der Update-Teil `t = t + 1`, erst dann wird die Bedingung geprüft.

**B6.** `k = -2, anz = 3` – k: 10 → 6 → 2 → -2.

**B7.**
* `eingabe >= 0 && anzahl < 10`
* `!gefunden && i < laenge`
* `summe < 100 || eingabe % 2 == 0`

**B8.** Es wird erst **in** der Schleife gelesen und der Wert sofort gezählt. Die Bedingung prüft den Wert erst **danach**. Darum wird die -1 noch mitgezählt (anzahl 3, summe 7 + 12 - 1 = 18). Lösung: einmal vor der Schleife lesen (`// Lies`) und am Ende des Körpers erneut lesen.
