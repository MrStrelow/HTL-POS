// Ein Seedling (Keimling) liegt auf dem Spielfeld, bis ihn ein Hamster frisst.
class Seedling
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public (int x, int y) Position { get; private set; }
    public string Representation { get; }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    // (keine)

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Seedling((int x, int y) position)
    {
        Representation = "🌱";
        // TODO Schritt 1: Position setzen
    }

    // Verhalten -> umgesetzt mit Methoden
    // (keine)

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
