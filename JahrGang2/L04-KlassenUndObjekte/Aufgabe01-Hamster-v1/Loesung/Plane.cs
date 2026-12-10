// Das Spielfeld kennt alle Hamster und alle Seedlings.
class Plane
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    public int _planeSize;

    // hat-Beziehung -> umgesetzt mit Feldern, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    public Hamster[] _hamsters;
    public Seedling[] _seedlings;

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Plane(Hamster[] hamsters, Seedling[] seedlings, int planeSize = 10)
    {
        _planeSize = planeSize;
        _hamsters = hamsters;
        _seedlings = seedlings;
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Simulate()
    {
        foreach (Hamster hamster in _hamsters)
        {
            hamster.Move();
        }
        Print();
    }

    public void Print()
    {
        foreach (Hamster hamster in _hamsters)
        {
            Seedling seedling = hamster._carriedSeedling;
            Console.WriteLine($"{hamster._representation} {hamster.GetHashCode()} auf {hamster._position} trägt {seedling._representation} {seedling.GetHashCode()} herum");
        }
        Console.WriteLine();
    }
}
