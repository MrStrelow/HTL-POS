// Ein Seedling (Keimling). Er hat nur Felder und Properties – keinen Konstruktor.
class Seedling
{
    // Felder: der Zustand
    private (int x, int y) _position;
    private int _planeSize = 10;

    // Properties: Zustand und Verhalten
    public string Representation { get; } = "🌱";      // Variante 5: nur lesen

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

    // Konstruktor: der Startzustand
    // (keiner – die Position wird im Hauptprogramm gesetzt)

    // Methoden: das Verhalten
    // (keine)
}
