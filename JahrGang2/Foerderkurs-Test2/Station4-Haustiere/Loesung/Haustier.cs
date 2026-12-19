// Ein Haustier hat Hunger und kann gefüttert werden und spielen.
class Haustier
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    private string _name;
    private string _emoji;
    private int _hunger;

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    // (keine)

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    // (keine)

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Haustier(string name, string emoji)
    {
        _name = name;
        _emoji = emoji;
        _hunger = 5;
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Zeige()
    {
        Console.WriteLine($"{_emoji} {_name}: Hunger {_hunger}/10 (Hash-ID {GetHashCode()})");
    }

    public void Fuettern()
    {
        _hunger -= 2;

        // Guard ❌: weniger als 0 Hunger gibt es nicht
        if (_hunger < 0)
        {
            _hunger = 0;
        }
    }

    public void Spielen()
    {
        // Guard ❌: zu hungrig zum Spielen
        if (_hunger >= 8)
        {
            Console.WriteLine($"{_emoji} {_name} ist zu hungrig zum Spielen!");
            return;
        }

        // gewünschter Zustand ✅
        _hunger += 3;
        Console.WriteLine($"{_emoji} {_name} spielt.");
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
