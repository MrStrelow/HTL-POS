<style>
html body { font-size: 13px !important; line-height: 1.4 !important; }
html body pre, html body pre code { font-size: 11px !important; line-height: 1.3 !important; padding: .5em .8em !important; }
html body p, html body ol, html body pre { margin-top: 3px !important; margin-bottom: 6px !important; }
/* Code-Snippet nie zerschneiden, Text bleibt beim folgenden Code */
html body pre { break-inside: avoid !important; page-break-inside: avoid !important; }
html body p { break-after: avoid !important; page-break-after: avoid !important; }
</style>

**Zettelübung: Die Türklingel 🔔** (ca. 10 min)
**Name:** _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** _ _ _ _ _ _ _ _ _ _ _ _ 

```csharp
public class Klingel
{
    public event Action<string>? Gelaeutet;

    public void Druecken(string name)
    {
        Console.WriteLine($"Ding-Dong ({name})");
        Gelaeutet?.Invoke(name);
    }
}

static void Hund(string name)
{
    Console.WriteLine("Hund bellt");
}

Klingel k = new Klingel();
k.Druecken("Post");
k.Gelaeutet += Hund;
k.Gelaeutet += name => Console.WriteLine($"Tür öffnen für {name}");
k.Druecken("Oma");
k.Gelaeutet -= Hund;
k.Druecken("Max");
```

1. **Berechne** die Ausgabe des Programms.
$\$
$\$

2. **Markiere** im Code und beschrifte: das **Event**, die zwei **Handler**, die Stelle, an der das Event **ausgelöst** wird.

3. **Erkläre**, warum beim ersten ``Druecken("Post")`` kein Fehler passiert, obwohl noch niemand abonniert hat.
$\$
$\$

4. Im Hauptprogramm steht zusätzlich ``k.Gelaeutet = Hund;``. **Erkläre**, warum der Compiler das ablehnt und wovor ``event`` damit schützt.
$\$
$\$

5. **Vergleiche** Callback und Event: Die Klingel soll statt eines Events einen **Callback** bekommen. **Ergänze** die Signatur und **nenne** einen Unterschied.
```csharp
public void Druecken(string name, _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ )
```
$\$
$\$

