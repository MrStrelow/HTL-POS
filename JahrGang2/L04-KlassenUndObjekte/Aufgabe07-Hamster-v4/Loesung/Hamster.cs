namespace Hamster;

public class Hamster
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    private static string _hungryRepresentation = "😡";
    private static string _fedRepresentation = "🐹";

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public (int x, int y) Position { get; private set; }
    public string Representation { get; private set; }
    public bool IsHungry { get; private set; }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    private Plane plane;

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Hamster(Plane plane)
    {
        IsHungry = false;
        Representation = _fedRepresentation;
        this.plane = plane;

        PositionAndManageHamster();
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    private void PositionAndManageHamster()
    {
        var random = new Random();
        bool done;
        int x, y;

        do
        {
            x = random.Next(plane.Size);
            y = random.Next(plane.Size);

            done = plane.AssignInitialPosition(this, (x, y));
        } while (!done);

        Position = (x, y);
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Move()
    {
        var random = new Random();
        int index = random.Next(Enum.GetValues<Direction>().Length);
        var direction = Enum.GetValues<Direction>()[index];

        Position = plane.Position(this, direction);
    }

    public override string ToString()
    {
        return Representation;
    }
}