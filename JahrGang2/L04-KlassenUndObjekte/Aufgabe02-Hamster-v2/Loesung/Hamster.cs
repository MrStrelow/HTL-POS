// Ein Hamster trägt immer einen Seedling herum und kennt sein Spielfeld.
class Hamster
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public string Representation { get; private set; }  // Variante 3: ändern nur die Klasse
    public (int x, int y) Position { get; private set; } // Variante 3: ändern nur die Klasse

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    public Plane Plane { get; set; }                     // Variante 2: der Hamster kennt sein Spielfeld
    public Seedling CarriedSeedling { get; private set; } // Variante 3: tauschen darf nur der Hamster

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Hamster((int x, int y) position, Seedling carriedSeedling)
    {
        Representation = "🐹";
        Position = position;
        CarriedSeedling = carriedSeedling;
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Move()
    {
        // 1. der Seedling, den er herumträgt, kommt auf das Feld, auf dem der Hamster gerade steht
        CarriedSeedling.Position = Position;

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
                CarriedSeedling = seedling;
                Console.WriteLine($"{Representation} {GetHashCode()} trägt jetzt {seedling.Representation} {seedling.GetHashCode()} herum");
            }
        }
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
