// Ein Hamster trägt immer einen Seedling herum und kennt sein Spielfeld.
class Hamster
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public string Representation { get; }      // Variante 5: nur lesen
    public (int x, int y) Position { get; private set; } // Variante 4: ändern nur die Klasse

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    private Seedling _carriedSeedling;
    public Plane Plane { get; set; }                     // Variante 3: der Hamster kennt sein Spielfeld

    public Seedling CarriedSeedling                     // Variante 6: nur get, eigenes Feld _carriedSeedling
    {
        get
        {
            return _carriedSeedling;
        }
    }

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Hamster((int x, int y) position, Seedling carriedSeedling)
    {
        Representation = "🐹";
        Position = position;
        _carriedSeedling = carriedSeedling;
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Move()
    {
        // 1. der Seedling, den er herumträgt, kommt auf das Feld, auf dem der Hamster gerade steht
        _carriedSeedling.Position = Position;

        // 2. ganz oben angekommen? -> unter das Spielfeld setzen ...
        int y = Position.y;
        if (y == 0)
        {
            y = Plane.Size;
        }

        // 3. ... und einen Schritt nach Norden gehen
        y--;
        Position = (Position.x, y);

        // 4. liegt hier ein Seedling? -> tauschen: ab jetzt trägt er diesen herum
        foreach (Seedling seedling in Plane.Seedlings)
        {
            if (seedling.Position == Position)
            {
                _carriedSeedling = seedling;
                Console.WriteLine($"{Representation} {GetHashCode()} trägt jetzt {seedling.Representation} {seedling.GetHashCode()} herum");
            }
        }
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
