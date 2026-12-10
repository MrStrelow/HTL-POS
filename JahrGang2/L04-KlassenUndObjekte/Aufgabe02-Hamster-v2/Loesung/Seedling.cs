// Ein Seedling (Keimling) liegt auf dem Spielfeld.
class Seedling
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    private (int x, int y) _position;
    private int _planeSize;

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public string Representation { get; }      // Variante 5: nur lesen

    public (int x, int y) Position                      // Variante 2: get und set ausprogrammiert
    {
        get
        {
            return _position;
        }
        set
        {
            // Guard: außerhalb des Spielfelds ❌
            if (value.x < 0 || value.y < 0 ||
                value.x >= _planeSize || value.y >= _planeSize)
            {
                return;
            }

            // gewünschter Zustand ✅
            _position = value;
        }
    }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    // (keine)

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Seedling((int x, int y) position, int planeSize = 10)
    {
        _planeSize = planeSize;      // zuerst: das set braucht die Größe
        Representation = "🌱";
        Position = position;   // auch hier passt das set auf
    }

    // Verhalten -> umgesetzt mit Methoden
    // (keine)

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
