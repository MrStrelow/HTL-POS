// Ein Seedling (Keimling) liegt auf dem Spielfeld.
class Seedling
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    private int _planeSize;

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public string Representation { get; private set; }  // Variante 3: ändern nur die Klasse

    public (int x, int y) Position                      // Variante 1: get und set ausprogrammiert, mit field
    {
        get
        {
            return field;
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
            field = value;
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
