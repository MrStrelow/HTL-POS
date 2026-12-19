// Ein Bus hat (vielleicht) einen Fahrer und viele Fahrgäste.
class Bus
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    private int _anzahl;

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public string Linie { get; private set; }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    public Fahrer Fahrer { get; set; }      // 0: darf fehlen (null)
    private Fahrgast[] _fahrgaeste;         // 0:n: beliebig viele, bis der Bus voll ist

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Bus(string linie, int plaetze = 4)
    {
        Linie = linie;
        Fahrer = null;
        _fahrgaeste = new Fahrgast[plaetze];
        _anzahl = 0;
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Einsteigen(Fahrgast fahrgast)
    {
        // Guard ❌: ohne Fahrer fährt der Bus nicht
        if (Fahrer == null)
        {
            Console.WriteLine($"❌ {fahrgast.Name} wartet: Linie {Linie} hat keinen Fahrer.");
            return;
        }

        // Guard ❌: alle Plätze sind besetzt
        if (_anzahl == _fahrgaeste.Length)
        {
            Console.WriteLine($"❌ {fahrgast.Name} wartet: Linie {Linie} ist voll.");
            return;
        }

        // gewünschter Zustand ✅
        _fahrgaeste[_anzahl] = fahrgast;
        _anzahl++;
    }

    public void Anzeigen()
    {
        Console.WriteLine($"🚌 Linie {Linie}, Fahrer: {Fahrer.Name}");

        // for: nur die ersten _anzahl Plätze sind besetzt
        for (int i = 0; i < _anzahl; i++)
        {
            Fahrgast fahrgast = _fahrgaeste[i];
            Console.WriteLine($"   {i + 1}. {fahrgast.Name} -> {fahrgast.Ziel}");
        }
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
