**Zettelübung: Data Hiding und Eigenschaften 🔒** (10 Minuten)

**Name:** 
Musterlösung 
**Datum:** 
_ _ _ _ _ _ _ _ _ _ _ _ 

## Übung 1: Ergänze die Eigenschaft

```csharp
    private int _ladestand;
    // ...
    public string Name { get; private set; }
    public int Ladestand
    {
        get { return _ladestand; }
        set
        {
            if (value < 0 || value > 100) { return; }
            _ladestand = value;
        }
    }
    // ...
    public Akku(string name)
    {
        Name = name;
        _ladestand = 0;
    }
    public void Laden(int prozent)
    {
        Ladestand = Begrenzen(_ladestand + prozent);
    }
    private int Begrenzen(int wert)
    {
        if (wert > 100) { return 100; }
        return wert;
    }
```

| Lücke | Lösung | warum |
| :--- | :--- | :--- |
| vor ``int _ladestand`` | ``private`` | das ``Feld`` ist versteckt (Data Hiding) |
| Zeile ``Name`` | ``public string Name { get; private set; }`` | Auto-Eigenschaft: lesen darf jeder (``public get``), ändern nur die ``Klasse`` selbst (``private set``) |
| im ``get`` | ``return`` | ``get`` liefert den Wert des versteckten ``Feldes`` |
| im ``set`` (3×) | ``value`` | der neue Wert heißt im ``set`` immer ``value`` |
| im ``Konstruktor`` | ``Name`` | das ``private set`` darf die ``Klasse`` selbst verwenden |
| in ``Laden`` | ``Ladestand`` | über die Eigenschaft läuft der Guard im ``set`` (``_ladestand`` würde ihn umgehen, z. B. bei ``Laden(-50)``) |
| vor ``int Begrenzen`` | ``private`` | Hilfsmethode nur für die ``Klasse`` selbst |
| in ``Begrenzen`` | ``return`` und ``wert`` | über 100 → 100 zurückgeben, sonst den Wert unverändert |

## Übung 2: Finde die Fehler

| Zeile | | Begründung |
| :--- | :--- | :--- |
| 2 ``akku._ladestand = 150;`` | ❌ | ``_ladestand`` ist ``private`` – von außen nicht sichtbar (CS0122) |
| 3 ``akku.Name = "Laptop";`` | ❌ | das ``set`` von ``Name`` ist ``private`` – nur lesen erlaubt (CS0272) |
| 4 ``akku.Ladestand = 150;`` | ✅ | ``Ladestand`` ist ``public`` mit ``public set`` |
| 5 ``akku.Laden(80);`` | ✅ | ``Laden`` ist ``public`` |
| 6 ``akku.Begrenzen(30);`` | ❌ | ``Begrenzen`` ist eine ``private`` Hilfsmethode (CS0122) |

## Übung 3: Kurz gefragt

#### 1. - Ausgabe
```
Handy: 80 %
```
Zeile 4 wird ignoriert (Guard) → Ladestand bleibt 0. ``Laden(80)``: 0 + 80 = 80.

#### 2. - Zeile 4
``akku.Ladestand = 150`` ruft das ``set`` auf. Dort prüft die Guard-Clause: ``value > 100`` → ``return``. Der Wert wird **nicht** übernommen, ``_ladestand`` bleibt 0. Die ``Klasse`` schützt ihren ``Zustand`` selbst.

#### 3. - Klassendiagramm
``- _ladestand``  ``+ Name``  ``+ Ladestand``  ``+ Laden()``  ``- Begrenzen()``

>Tipp: Bei ``Name`` steht **+**, obwohl das ``set`` ``private`` ist. Im Klassendiagramm schreiben wir dazu, was erlaubt ist: ``+ Name : string { get; private set; }``.
