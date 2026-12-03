// Ein Hamster trägt immer einen Seedling herum (hat-Beziehung).
class Hamster
{
    // Felder: der Zustand
    private Seedling _mouth;          // hat-Beziehung

    // Properties: Zustand und Verhalten
    public string Representation { get; } = "🐹";      // Variante 5: nur lesen
    public (int x, int y) Position { get; private set; } // Variante 4: ändern nur die Klasse
    public Plane Plane { get; set; }                     // Variante 3: der Hamster kennt sein Spielfeld (hat-Beziehung)

    public Seedling Mouth                               // Variante 6: nur get, eigenes Feld _mouth
    {
        get
        {
            return _mouth;
        }
    }

    // Konstruktor: der Startzustand
    public Hamster((int x, int y) position, Seedling mouth)
    {
        Position = position;
        _mouth = mouth;
    }

    // Methoden: das Verhalten
    public void Move()
    {
        // der Seedling, den er herumträgt, kommt mit
        _mouth.Position = Position;

        // ganz oben angekommen? -> unten wieder hinein
        int y = Position.y;
        if (y == 0)
        {
            y = Plane.Size;
        }

        y--;
        Position = (Position.x, y);
    }

    public void Take(Seedling seedling)
    {
        _mouth = seedling;
        Console.WriteLine($"{Representation} {GetHashCode()} trägt jetzt {seedling.Representation} {seedling.GetHashCode()} herum");
    }
}
