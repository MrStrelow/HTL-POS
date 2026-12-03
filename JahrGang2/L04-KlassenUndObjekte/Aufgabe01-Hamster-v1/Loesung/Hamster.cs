// Ein Hamster trägt immer einen Seedling herum (hat-Beziehung).
class Hamster
{
    // Felder: der Zustand
    public string _representation;
    public (int x, int y) _position;
    public Seedling _mouth;           // hat-Beziehung
    public Plane _plane;              // hat-Beziehung: der Hamster kennt sein Spielfeld

    // Konstruktor: der Startzustand
    public Hamster((int x, int y) position, Seedling mouth)
    {
        _representation = "🐹";
        _position = position;
        _mouth = mouth;
    }

    // Methoden: das Verhalten
    public void Move()
    {
        // der Seedling, den er herumträgt, kommt mit (bleibt dort liegen, falls er gleich getauscht wird)
        _mouth._position = _position;

        // ganz oben angekommen? -> unten wieder hinein
        if (_position.y == 0)
        {
            _position.y = _plane._planeSize;
        }

        _position.y--;
    }
}
