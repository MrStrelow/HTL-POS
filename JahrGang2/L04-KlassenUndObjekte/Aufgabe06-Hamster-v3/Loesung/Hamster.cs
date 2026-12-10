// Ein Hamster läuft über das Spielfeld und sammelt Seedlings in seinem Mund.
class Hamster
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public (int x, int y) Position { get; private set; }
    public string Representation { get; }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    // 1 Hamster hat viele Seedlings im Mund -> Liste
    public List<Seedling> Mouth { get; }

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Hamster((int x, int y) position)
    {
        Representation = "🐹";
        Mouth = new List<Seedling>();   // am Anfang leer
        Position = position;
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Move(string direction)
    {
        (int x, int y) ziel = Position;

        if (direction == "oben")
        {
            ziel.y--;
        }
        if (direction == "unten")
        {
            ziel.y++;
        }
        if (direction == "links")
        {
            ziel.x--;
        }
        if (direction == "rechts")
        {
            ziel.x++;
        }

        Position = ziel;
    }

    public void Eat(Seedling seedling)
    {
        Mouth.Add(seedling);
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
