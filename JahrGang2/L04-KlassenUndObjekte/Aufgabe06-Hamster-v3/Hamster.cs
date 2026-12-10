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
        // TODO Schritt 1: Position setzen
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Move(string direction)
    {
        // TODO Schritt 3:
        //   ziel = Position; je nach direction ("oben", "unten", "links", "rechts") ziel.y bzw. ziel.x ändern
        //   Position = ziel;
    }

    public void Eat(Seedling seedling)
    {
        // TODO Schritt 4: den seedling in die Liste Mouth hinzufügen
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
