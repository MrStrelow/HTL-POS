// Ein Seedling (Keimling) liegt auf dem Spielfeld.
class Seedling
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    public string _representation;
    public (int x, int y) _position;

    // hat-Beziehung -> umgesetzt mit Feldern, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    // (keine)

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Seedling((int x, int y) position)
    {
        _representation = "🌱";
        _position = position;
    }

    // Verhalten -> umgesetzt mit Methoden
    // (keine)
}
