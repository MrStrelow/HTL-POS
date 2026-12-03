<style>
html body { font-size: 13px !important; line-height: 1.4 !important; }
html body pre, html body pre code { font-size: 11px !important; line-height: 1.3 !important; padding: .5em .8em !important; }
html body p, html body ol, html body pre { margin-top: 3px !important; margin-bottom: 6px !important; }
/* Code-Snippet nie zerschneiden, Text bleibt beim folgenden Code */
html body pre { break-inside: avoid !important; page-break-inside: avoid !important; }
html body p { break-after: avoid !important; page-break-after: avoid !important; }
/* Stück A und B nebeneinander */
.nebeneinander { display: flex; gap: 10px; align-items: flex-start; }
.nebeneinander > div { flex: 1; min-width: 0; }
.nebeneinander pre, .nebeneinander pre code { font-size: 9px !important; }
</style>

**Zettelübung: Liste oder Dictionary? 🍽️** (ca. 10 min)
**Name:** _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** _ _ _ _ _ _ _ _ _ _ _ _ 

In der Mensa gibt es eine **Warteschlange** (``List<string>``) und ein **Guthaben** pro Schüler:in (``Dictionary<string, int>``, Name → Euro). Ergänze die Lücken.

```csharp
List<string> schlange = new List<string>();
schlange.________("Ali");
schlange.________("Bea");
schlange.________(0, "Cem");                  // Cem drängelt ganz nach vorne
schlange.________("Ali");                     // Ali geht
Console.WriteLine($"{schlange[0]} {schlange.________}");

Dictionary<________, ________> guthaben = new Dictionary<string, int>();
guthaben.Add("Bea", 5);
guthaben________ = 3;                         // Cem bekommt 3 Euro
guthaben["Bea"] = guthaben["Bea"] - 4;
Console.WriteLine(guthaben.________("Cem", 10));
if (guthaben.________("Dan", ________ int geld))
{
    Console.WriteLine(geld);
}
else
{
    Console.WriteLine("Dan unbekannt");
}
guthaben.________("Cem");
Console.WriteLine($"{guthaben["Bea"]} {guthaben.Count}");
```

1. Gib die Ausgabe des Programms an.
$\$
$\$
$\$

2. **Entscheide** jeweils: Liste oder Dictionary? Begründe in einem Satz.
   * a) die Bestellungen in der Reihenfolge, in der sie hereinkommen
   * b) zu einem Gericht („Schnitzel“) schnell den Preis finden
   * c) zu einer Schülerausweis-Nummer die Schülerin finden
$\$
$\$
$\$

3. **Beurteile**, ob der **Name** ein guter Key für das Guthaben ist. Nenne einen besseren Key.
$\$
$\$
