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

**Zettelübung: Unit Tests für die Kasse 🧪** (ca. 10 min)
**Name:** _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** _ _ _ _ _ _ _ _ _ _ _ _ 

Die Mensa-Kasse gibt **ab 100 €** einen Rabatt von **10 %**. Darunter gibt es keinen Rabatt.

```csharp
public class Kasse
{
    public double Rabatt(double betrag, double grenze = 100)
    {
        if (betrag > grenze)
        {
            return betrag * 0.1;
        }
        return 0;
    }
}
```

Ergänze den Test.

```csharp
public class KasseTests
{
    [________]
    public void Rabatt_Ueber100_LiefertZehnProzent()
    {
        // ________: vorbereiten
        Kasse kasse = new Kasse();

        // ________: genau EIN Aufruf
        double rabatt = kasse.Rabatt(150);

        // ________: prüfen
        Assert.________(______, rabatt);
    }
}
```

1. Ein zweiter Test ``Rabatt_Genau100_LiefertZehn`` prüft ``kasse.Rabatt(100)`` und ist **rot**:
   ```
   Assert.Equal() Failure: Values differ
   Expected: 10
   Actual:   0
   ```
   **Finde den Fehler:** Ist der Test falsch oder die Klasse? Begründe mit dem Text oben und gib die Korrektur an.
$\$
$\$
$\$

2. ``Rabatt`` hat einen **Default-Parameter**. **Schreibe** einen dritten Test, der die Grenze 50 verwendet.
$\$
$\$
$\$
$\$

3. **Begründe**, warum gerade der Betrag **100** getestet werden muss.
$\$
