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

**Zettelübung: Verschiedene Fahrzeuge vergleichen 🚗🏍️** (ca. 10 min)
**Name:** _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** _ _ _ _ _ _ _ _ _ _ _ _ 

In einem Fuhrpark stehen **Autos und Motorräder gemischt** in **einer** Liste. ``Sort()`` soll sie nach ihrer Leistung (``Ps``) aufsteigend sortieren – egal, ob Auto oder Motorrad. Ergänze die Lücken.

```csharp
List<__________> fuhrpark = new List<IFahrzeug>();
fuhrpark.Add(new Auto("Kombi", 150));
fuhrpark.Add(new Motorrad("Roller", 15));
fuhrpark.Add(new Auto("Sportwagen", 420));
fuhrpark.Add(new Motorrad("Tourer", 110));
fuhrpark.________();
foreach (IFahrzeug f in fuhrpark) { Console.Write($"{f.Name} {f.Ps} | "); }

public interface IFahrzeug : ______________<______________>
{
    string Name { get; }
    int Ps { get; }
}

public class Auto : ______________
{
    public string Name { get; }
    public int Ps { get; }
    public Auto(string name, int ps) { Name = name; Ps = ps; }

    public int ______________(______________? other)
    {
        if (other == null) { return ____; }
        return Ps.______________(other.______);
    }
}

public class Motorrad : IFahrzeug
{
    // Name, Ps, Konstruktor und CompareTo – genau wie bei Auto
}
```

1. Gib die Ausgabe des Programms an.
$\\$

2. Gib an, was ``new Motorrad("Roller", 15).CompareTo(new Auto("Kombi", 150))`` liefert. Erkläre, was die Zahl für ``Sort`` bedeutet.
$\\$
$\\$

3. Jemand schreibt ``IComparable<IFahrzeug>`` nur bei ``Auto`` und ``Motorrad`` hin, aber **nicht** bei ``IFahrzeug``. Begründe, was dann bei ``fuhrpark.Sort()`` passiert.
$\\$
$\\$
