namespace Hamster;

public class Seedling
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public (int x, int y) Position { get; private set; }
    public static string Representation { get { return "🌱"; } }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    public Plane Plane { get; set; }

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Seedling(Plane plane)
    {
        Plane = plane;

        // position and manage Seedlingling
        var random = new Random();
        bool done;
        int x, y;

        do
        {
            x = random.Next(Plane.Size);
            y = random.Next(Plane.Size);

            done = Plane.AssignInitialPosition(this, (x, y));
        } while (!done);

        Position = (x, y);
    }
}
