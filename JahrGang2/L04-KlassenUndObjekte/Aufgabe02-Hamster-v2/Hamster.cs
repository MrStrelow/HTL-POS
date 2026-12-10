// Ein Hamster trägt immer einen Seedling herum und kennt sein Spielfeld.
class Hamster
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    public string _representation;
    public (int x, int y) _position;

    // hat-Beziehung -> umgesetzt mit Feldern, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    public Seedling _carriedSeedling;
    public Plane _plane;

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Hamster((int x, int y) position, Seedling carriedSeedling)
    {
        _representation = "🐹";
        _position = position;
        _carriedSeedling = carriedSeedling;
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Move()
    {
        // 1. der Seedling, den er herumträgt, kommt auf das Feld, auf dem der Hamster gerade steht
        _carriedSeedling._position = _position;

        // 2. ganz oben angekommen? -> unter das Spielfeld setzen ...
        if (_position.y == 0)
        {
            _position.y = _plane._planeSize;
        }

        // 3. ... und einen Schritt nach Norden gehen
        _position.y--;

        // 4. liegt hier ein Seedling? -> tauschen: ab jetzt trägt er diesen herum
        foreach (Seedling seedling in _plane._seedlings)
        {
            if (seedling._position == _position)
            {
                _carriedSeedling = seedling;
                Console.WriteLine($"{_representation} {GetHashCode()} trägt jetzt {seedling._representation} {seedling.GetHashCode()} herum");
            }
        }
    }
}
