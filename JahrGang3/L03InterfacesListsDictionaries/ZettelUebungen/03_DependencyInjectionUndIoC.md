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

**Zettelübung: Zwei Bestellungen – DI und IoC 🛒** (ca. 10 min)
**Name:** _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ _ 
**Datum:** _ _ _ _ _ _ _ _ _ _ _ _ 

Ein Webshop schickt nach jeder Bestellung eine Bestätigung. Hier sind **zwei Versionen** derselben Klasse.

<div class="nebeneinander">
<div>

**Stück A**
```csharp
public class EmailVersand
{
    public void Senden(string text)
    {
        Console.WriteLine($"E-Mail: {text}");
    }
}

public class Bestellung
{
    private EmailVersand _versand = new EmailVersand();

    public void Abschliessen(string kunde)
    {
        _versand.Senden($"Danke {kunde}!");
    }
}

Bestellung b = new Bestellung();
b.Abschliessen("Max");
```

</div>
<div>

**Stück B**
```csharp
public interface INachrichtenVersand
{
    void Senden(string text);
}
public class EmailVersand : INachrichtenVersand
{
    public void Senden(string text)
    {
        Console.WriteLine($"E-Mail: {text}");
    }
}
public class SmsVersand : INachrichtenVersand
{
    public void Senden(string text)
    {
        Console.WriteLine($"SMS: {text}");
    }
}

public class Bestellung
{
    private INachrichtenVersand _versand;
    public Bestellung(INachrichtenVersand versand)
    {
        _versand = versand;
    }
    public void Abschliessen(string kunde)
    {
        _versand.Senden($"Danke {kunde}!");
    }
}

Bestellung b1 = new Bestellung(new EmailVersand());
Bestellung b2 = new Bestellung(new SmsVersand());
b1.Abschliessen("Max");
b2.Abschliessen("Mia");
```

</div>
</div>

1. **Vergleiche** die beiden Stücke: In welchem Stück wird **Dependency Injection** verwendet? Markiere die Stelle im Code und beschreibe, woran du es erkennst.
$\$
$\$

2. **Erkläre** für beide Stücke: **Wer** entscheidet, wie die Bestätigung verschickt wird – die Klasse ``Bestellung`` oder das Hauptprogramm? Wo ist die Kontrolle **umgedreht** (Inversion of Control)?
$\$
$\$

3. Der Shop möchte zusätzlich **Push-Nachrichten** verschicken. **Beschreibe** für beide Stücke, was du dafür ändern musst. Nenne das Stück, das **gegen ein Interface** programmiert ist.
$\$
$\$

4. In Stück B ruft ``Bestellung`` selbst ``_versand.Senden(…)`` auf. Bei ``liste.Sort()`` ruft dagegen ``Sort`` **unser** ``CompareTo`` auf. **Erkläre**, was jeweils umgedreht ist: *wer erzeugt* oder *wer ruft wann*?
$\$
$\$

5. **Bewerte:** Welches Stück ist besser? Begründe mit mindestens zwei Argumenten.
$\$
$\$
